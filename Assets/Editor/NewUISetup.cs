#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using ChaseGame.Match;
using ChaseGame.Menu;

namespace ChaseGame.Editor
{
    /// <summary>
    /// One-click, re-runnable builder that applies the new HIDE AND CHICK UI asset pack
    /// (Assets/_Assets/UI) across Loading.unity, Menu.unity, and Game.unity using TextMeshPro.
    /// </summary>
    public static class NewUISetup
    {
        private const string LoadingScenePath = "Assets/Scenes/Loading.unity";
        private const string MenuScenePath = "Assets/Scenes/Menu.unity";
        private const string GameScenePath = "Assets/Scenes/Game.unity";
        private const string UiRootFolder = "Assets/_Assets/UI";
        private const string MaterialsFolder = "Assets/_Assets/UI/Materials";
        private const string DarkOutlineMatPath = MaterialsFolder + "/TMP_Outline_Dark.mat";
        private const string GoldOutlineMatPath = MaterialsFolder + "/TMP_Outline_Gold.mat";

        // Palette matching the new UI pack
        private static readonly Color ScreenTealBg = new Color(0.24f, 0.72f, 0.80f, 1f);
        private static readonly Color DarkSlate = new Color(0.16f, 0.21f, 0.26f, 1f);
        private static readonly Color GoldOutline = new Color(0.55f, 0.36f, 0.04f, 1f);
        private static readonly Color CardCyanHeader = new Color(0.36f, 0.85f, 0.96f, 1f);
        private static readonly Color ScrimDark = new Color(0.05f, 0.08f, 0.12f, 0.62f);
        private static readonly Color TextDark = new Color(0.13f, 0.18f, 0.24f, 1f);
        private static readonly Color TextMuted = new Color(0.25f, 0.34f, 0.40f, 1f);

        private static TMP_FontAsset cachedFont;
        private static Material cachedDarkOutlineMat;
        private static Material cachedGoldOutlineMat;
        private static List<string> cachedUiAssetPaths;

        [MenuItem("Tools/ChaseGame/Setup New UI (All Scenes)")]
        public static void Run()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("[NewUISetup] Exit Play mode first.");
                return;
            }

            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                Debug.LogWarning("[NewUISetup] Cancelled.");
                return;
            }

            RunBatch();
        }

        /// <summary>
        /// Entry point safe for both Editor MenuItem and Unity -batchmode -executeMethod.
        /// </summary>
        public static void RunBatch()
        {
            EnsureTmpEssentialResources();
            EnsureRunnerIconsImportedAsSprites();
            cachedUiAssetPaths = null;
            cachedFont = ResolveTmpFont();
            EnsureOutlineMaterials();

            BuildLoadingScene();
            BuildMenuScene();
            UpdateGameScene();
            SetBuildSettings();

            AssetDatabase.SaveAssets();
            Debug.Log("[NewUISetup] Successfully updated Loading, Menu, and Game scenes with the new UI.");
        }

        private static void EnsureTmpEssentialResources()
        {
            if (ResolveTmpFont() != null)
            {
                return;
            }

            string cacheDir = Path.Combine(Directory.GetCurrentDirectory(), "Library", "PackageCache");
            if (!Directory.Exists(cacheDir))
            {
                return;
            }

            string[] pkgs = Directory.GetFiles(cacheDir, "TMP Essential Resources.unitypackage", SearchOption.AllDirectories);
            if (pkgs.Length > 0)
            {
                Debug.Log("[NewUISetup] Importing TMP Essential Resources...");
                AssetDatabase.ImportPackage(pkgs[0], interactive: false);
                AssetDatabase.Refresh();
            }
            else
            {
                Debug.LogWarning("[NewUISetup] TMP Essential Resources not found. Import via Window > TextMeshPro > Import TMP Essential Resources.");
            }
        }

        // ---------- Asset Discovery ----------

        private static void EnsureRunnerIconsImportedAsSprites()
        {
            AssetDatabase.Refresh();
            string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { UiRootFolder });
            bool anyChanged = false;
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer != null && importer.textureType != TextureImporterType.Sprite)
                {
                    importer.textureType = TextureImporterType.Sprite;
                    importer.spriteImportMode = SpriteImportMode.Single;
                    importer.alphaIsTransparency = true;
                    importer.SaveAndReimport();
                    anyChanged = true;
                }
            }

            if (anyChanged)
            {
                AssetDatabase.Refresh();
            }
        }

        private static Sprite FindUiSprite(string folderHint, string fileNameWithoutExt)
        {
            if (cachedUiAssetPaths == null)
            {
                cachedUiAssetPaths = AssetDatabase
                    .FindAssets("t:Sprite", new[] { UiRootFolder })
                    .Select(AssetDatabase.GUIDToAssetPath)
                    .ToList();
            }

            string targetName = fileNameWithoutExt.Normalize(System.Text.NormalizationForm.FormC).ToLowerInvariant();
            string targetFolder = (folderHint ?? string.Empty).Normalize(System.Text.NormalizationForm.FormC).ToLowerInvariant();

            string match = cachedUiAssetPaths.FirstOrDefault(p =>
            {
                string normPath = p.Normalize(System.Text.NormalizationForm.FormC).ToLowerInvariant();
                string normFile = Path.GetFileNameWithoutExtension(normPath);
                return normFile == targetName && (string.IsNullOrEmpty(targetFolder) || normPath.Contains(targetFolder));
            });

            if (match == null)
            {
                // Fallback: match by filename alone
                match = cachedUiAssetPaths.FirstOrDefault(p =>
                    Path.GetFileNameWithoutExtension(p).Normalize(System.Text.NormalizationForm.FormC).ToLowerInvariant() == targetName);
            }

            if (match == null)
            {
                Debug.LogWarning($"[NewUISetup] Sprite not found: folder='{folderHint}', file='{fileNameWithoutExt}'");
                return null;
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(match);
        }

        private static Sprite LoadSpriteAt(string assetPath)
            => AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);

        private static TMP_FontAsset ResolveTmpFont()
        {
            if (TMP_Settings.defaultFontAsset != null)
            {
                return TMP_Settings.defaultFontAsset;
            }

            string[] guids = AssetDatabase.FindAssets("t:TMP_FontAsset");
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
                if (font != null)
                {
                    return font;
                }
            }

            return null;
        }

        // ---------- 1. LOADING SCENE ----------

        private static void BuildLoadingScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCameraAndEventSystem(Color.black);

            var canvas = CreateCanvas("LoadingCanvas");
            var root = canvas.transform;

            // Background
            var bg = CreateImage("Background", root, FindUiSprite("loading", "bg_image"), Color.white);
            Stretch(bg.rectTransform);

            // Logo (pulsing continuously)
            var logo = CreateImage("Logo", root, FindUiSprite("loading", "typo"), Color.white);
            logo.preserveAspect = true;
            Place(logo.rectTransform, new Vector2(0.5f, 0.72f), new Vector2(580f, 410f));

            // Loading bar (keeps existing 2D bar sprites, hides on complete)
            var loadingBarRoot = new GameObject("LoadingBarRoot", typeof(RectTransform));
            loadingBarRoot.transform.SetParent(root, false);
            Place(loadingBarRoot.GetComponent<RectTransform>(), new Vector2(0.5f, 0.14f), new Vector2(720f, 46f));

            var barBg = CreateImage("LoadingBg", loadingBarRoot.transform, LoadSpriteAt("Assets/2D/loading_grey.png"), Color.white);
            Stretch(barBg.rectTransform);

            var barFill = CreateImage("LoadingFill", loadingBarRoot.transform, LoadSpriteAt("Assets/2D/loading_green.png"), Color.white);
            Stretch(barFill.rectTransform);
            barFill.type = Image.Type.Filled;
            barFill.fillMethod = Image.FillMethod.Horizontal;
            barFill.fillOrigin = (int)Image.OriginHorizontal.Left;
            barFill.fillAmount = 0f;

            var loadingLabel = CreateTmp("LoadingLabel", loadingBarRoot.transform, "LOADING...", 28, Color.white, FontStyles.Bold);
            Stretch(loadingLabel.rectTransform);
            AddOutline(loadingLabel, DarkSlate, 0.2f);

            // START! prompt button (shown + pulsing once loading finishes)
            var startBtnGo = new GameObject("StartButton", typeof(RectTransform));
            startBtnGo.transform.SetParent(root, false);
            Place(startBtnGo.GetComponent<RectTransform>(), new Vector2(0.5f, 0.14f), new Vector2(460f, 110f));
            var startHitImg = startBtnGo.AddComponent<Image>();
            startHitImg.color = new Color(1f, 1f, 1f, 0f); // invisible tap area
            var startBtn = startBtnGo.AddComponent<Button>();
            startBtn.targetGraphic = startHitImg;

            var startText = CreateTmp("StartText", startBtnGo.transform, "START!", 74, Color.white, FontStyles.Bold);
            Stretch(startText.rectTransform);
            AddOutline(startText, DarkSlate, 0.25f);
            startBtnGo.SetActive(false);

            // Settings button (top-right)
            var settingsBtn = CreateIconButton("SettingsButton", root, FindUiSprite("home", "setting"), new Vector2(96f, 96f));
            AnchorTopRight(settingsBtn.GetComponent<RectTransform>(), new Vector2(-78f, -78f));

            // Reusable Settings overlay (hidden initially)
            var settingsView = BuildSettingsPanel(root);
            settingsView.gameObject.SetActive(false);

            // Wire LoadingBar component
            var loader = canvas.gameObject.AddComponent<LoadingBar>();
            var so = new SerializedObject(loader);
            so.FindProperty("loadingBarRoot").objectReferenceValue = loadingBarRoot;
            so.FindProperty("loadingFill").objectReferenceValue = barFill;
            so.FindProperty("loadingTime").floatValue = 3f;
            so.FindProperty("logoTransform").objectReferenceValue = logo.rectTransform;
            so.FindProperty("startButton").objectReferenceValue = startBtn;
            so.FindProperty("startPromptTransform").objectReferenceValue = startText.rectTransform;
            so.FindProperty("settingsButton").objectReferenceValue = settingsBtn;
            so.FindProperty("settingsPanel").objectReferenceValue = settingsView;
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene, LoadingScenePath);
            Debug.Log("[NewUISetup] Saved " + LoadingScenePath);
        }

        // ---------- 2. MENU SCENE (HOME + MATCH SETUP + SETTINGS) ----------

        private static void BuildMenuScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCameraAndEventSystem(ScreenTealBg);

            var canvas = CreateCanvas("MenuCanvas");
            var root = canvas.transform;

            // ---- HOME PANEL ----
            var homePanel = new GameObject("HomePanel", typeof(RectTransform));
            homePanel.transform.SetParent(root, false);
            Stretch(homePanel.GetComponent<RectTransform>());

            var homeBg = CreateImage("Background", homePanel.transform, FindUiSprite("home", "bg_music"), Color.white);
            Stretch(homeBg.rectTransform);

            // Logo top-left to balance the screen
            var homeLogo = CreateImage("Logo", homePanel.transform, FindUiSprite("loading", "typo"), Color.white);
            homeLogo.preserveAspect = true;
            AnchorTopLeft(homeLogo.rectTransform, new Vector2(240f, -155f), new Vector2(360f, 255f));

            // Inactive placeholder for future Profile / Level UI
            var profilePlaceholder = CreateImage("ProfilePlaceholder", homePanel.transform, FindUiSprite("home", "khung_avt"), Color.white);
            AnchorTopLeft(profilePlaceholder.rectTransform, new Vector2(260f, -95f), new Vector2(434f, 139f));
            profilePlaceholder.gameObject.SetActive(false);

            // Settings button top-right
            var settingsBtn = CreateIconButton("SettingsButton", homePanel.transform, FindUiSprite("home", "setting"), new Vector2(96f, 96f));
            AnchorTopRight(settingsBtn.GetComponent<RectTransform>(), new Vector2(-78f, -78f));

            // PLAY button bottom-right
            var playBtn = CreateStyledButton(
                "PlayButton",
                homePanel.transform,
                FindUiSprite("home", "bg_button"),
                "PLAY",
                64,
                Color.white,
                new Vector2(430f, 134f));
            AnchorBottomRight(playBtn.GetComponent<RectTransform>(), new Vector2(-265f, 115f));

            // ---- MATCH SETUP PANEL ----
            var matchSetupView = BuildMatchSetupPanel(root);
            matchSetupView.gameObject.SetActive(false);

            // ---- SETTINGS PANEL ----
            var settingsView = BuildSettingsPanel(root);
            settingsView.gameObject.SetActive(false);

            // Wire MainMenuView
            var menuView = canvas.gameObject.AddComponent<MainMenuView>();
            var so = new SerializedObject(menuView);
            so.FindProperty("homePanel").objectReferenceValue = homePanel;
            so.FindProperty("logoTransform").objectReferenceValue = homeLogo.rectTransform;
            so.FindProperty("playButton").objectReferenceValue = playBtn;
            so.FindProperty("settingsButton").objectReferenceValue = settingsBtn;
            so.FindProperty("matchSetupView").objectReferenceValue = matchSetupView;
            so.FindProperty("settingsPanel").objectReferenceValue = settingsView;
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene, MenuScenePath);
            Debug.Log("[NewUISetup] Saved " + MenuScenePath);
        }

        private static MatchSetupView BuildMatchSetupPanel(Transform parent)
        {
            var panelGo = new GameObject("MatchSetupPanel", typeof(RectTransform));
            panelGo.transform.SetParent(parent, false);
            Stretch(panelGo.GetComponent<RectTransform>());

            var bg = panelGo.AddComponent<Image>();
            bg.color = ScreenTealBg;

            // Top-left BACK button
            var backBtn = CreateStyledButton(
                "BackButton",
                panelGo.transform,
                FindUiSprite("cài đặt", "yellow panel 1"),
                "BACK",
                48,
                Color.white,
                new Vector2(270f, 118f));
            AnchorTopLeft(backBtn.GetComponent<RectTransform>(), new Vector2(135f, -78f));

            // ---- LEFT COLUMN: ROLE TABS + HOW TO PLAY CARD ----
            var tabRow = new GameObject("RoleTabRow", typeof(RectTransform));
            tabRow.transform.SetParent(panelGo.transform, false);
            Place(tabRow.GetComponent<RectTransform>(), new Vector2(0.31f, 0.855f), new Vector2(560f, 84f));

            var chickenTab = CreateStyledButton(
                "ChickenTabButton",
                tabRow.transform,
                FindUiSprite("bot", "Rectangle 152"),
                "CHICKEN",
                32,
                Color.white,
                new Vector2(245f, 76f));
            Place(chickenTab.GetComponent<RectTransform>(), new Vector2(0.25f, 0.5f), new Vector2(245f, 76f));
            var chickenGroup = chickenTab.gameObject.AddComponent<CanvasGroup>();

            var humanTab = CreateStyledButton(
                "HumanTabButton",
                tabRow.transform,
                FindUiSprite("bot", "Rectangle 152-1"),
                "HUMAN",
                32,
                Color.white,
                new Vector2(245f, 76f));
            Place(humanTab.GetComponent<RectTransform>(), new Vector2(0.75f, 0.5f), new Vector2(245f, 76f));
            var humanGroup = humanTab.gameObject.AddComponent<CanvasGroup>();

            // Left Card (Rectangle 153)
            var leftCard = CreateImage("HowToPlayCard", panelGo.transform, FindUiSprite("bot", "Rectangle 153"), Color.white);
            Place(leftCard.rectTransform, new Vector2(0.31f, 0.45f), new Vector2(1020f, 640f));

            var htpBadge = CreateTmp("HowToPlayBadge", leftCard.transform, "HOW TO PLAY", 28, TextMuted, FontStyles.Bold);
            Place(htpBadge.rectTransform, new Vector2(0.5f, 0.92f), new Vector2(920f, 44f));
            htpBadge.alignment = TextAlignmentOptions.Left;

            var roleHeader = CreateTmp("RoleHeaderText", leftCard.transform, "CHICKEN  •  PHE ĐI SĂN", 44, TextDark, FontStyles.Bold);
            Place(roleHeader.rectTransform, new Vector2(0.5f, 0.82f), new Vector2(920f, 60f));
            roleHeader.alignment = TextAlignmentOptions.Left;

            var roleGoal = CreateTmp("RoleGoalText", leftCard.transform, "Mục tiêu...", 28, TextDark, FontStyles.Normal);
            Place(roleGoal.rectTransform, new Vector2(0.5f, 0.70f), new Vector2(920f, 80f));
            roleGoal.alignment = TextAlignmentOptions.TopLeft;
            roleGoal.textWrappingMode = TextWrappingModes.Normal;

            // Skill 1 Row
            Sprite chaserShoot = FindUiSprite("gameplay", "button_ban_trung");
            Sprite chaserSprint = FindUiSprite("gameplay", "button_chay");
            Sprite runnerSprint = FindUiSprite("gameplay", "button_runner_chay");
            Sprite runnerDecoy = FindUiSprite("gameplay", "button_runner_phan_than");

            CreateSkillInfoRow(leftCard.transform, "Skill1Row", 0.50f, chaserShoot, out var skill1Icon, out var skill1Title, out var skill1Desc);
            CreateSkillInfoRow(leftCard.transform, "Skill2Row", 0.30f, chaserSprint, out var skill2Icon, out var skill2Title, out var skill2Desc);

            var rulesFooter = CreateTmp("RulesFooterText", leftCard.transform, "• 10 giây đầu...", 24, TextMuted, FontStyles.Normal);
            Place(rulesFooter.rectTransform, new Vector2(0.5f, 0.11f), new Vector2(920f, 96f));
            rulesFooter.alignment = TextAlignmentOptions.TopLeft;
            rulesFooter.textWrappingMode = TextWrappingModes.Normal;

            // ---- RIGHT COLUMN: MATCH SETTING + NEXT ----
            var settingHeader = CreateTmp("MatchSettingHeader", panelGo.transform, "MATCH SETTING", 44, Color.white, FontStyles.Bold);
            Place(settingHeader.rectTransform, new Vector2(0.79f, 0.72f), new Vector2(640f, 64f));
            AddOutline(settingHeader, DarkSlate, 0.18f);

            Sprite cardBg = FindUiSprite("bot", "Rectangle 154");
            Sprite prevArrow = FindUiSprite("bot", "back_next_btn 1");
            Sprite nextArrow = FindUiSprite("bot", "back_next_btn 2");

            CreateMatchSettingCard(
                panelGo.transform,
                "TeamSizeCard",
                new Vector2(0.70f, 0.46f),
                "Team Size",
                "4v4",
                "1 Bạn + 7 Bot",
                cardBg,
                prevArrow,
                nextArrow,
                out var teamSizePrev,
                out var teamSizeNext,
                out var teamSizeVal,
                out var teamSizeSub);

            CreateMatchSettingCard(
                panelGo.transform,
                "DifficultyCard",
                new Vector2(0.88f, 0.46f),
                "Difficult",
                "MED",
                "Static BT",
                cardBg,
                prevArrow,
                nextArrow,
                out var diffPrev,
                out var diffNext,
                out var diffVal,
                out var diffSub);

            // NEXT button bottom-right
            var nextBtn = CreateStyledButton(
                "NextButton",
                panelGo.transform,
                FindUiSprite("bot", "btn_blue 1"),
                "NEXT",
                60,
                Color.white,
                new Vector2(430f, 134f));
            AnchorBottomRight(nextBtn.GetComponent<RectTransform>(), new Vector2(-265f, 115f));

            // Wire MatchSetupView
            var view = panelGo.AddComponent<MatchSetupView>();
            var so = new SerializedObject(view);
            so.FindProperty("backButton").objectReferenceValue = backBtn;
            so.FindProperty("nextButton").objectReferenceValue = nextBtn;
            so.FindProperty("chickenTabButton").objectReferenceValue = chickenTab;
            so.FindProperty("chickenTabGroup").objectReferenceValue = chickenGroup;
            so.FindProperty("humanTabButton").objectReferenceValue = humanTab;
            so.FindProperty("humanTabGroup").objectReferenceValue = humanGroup;
            so.FindProperty("roleHeaderText").objectReferenceValue = roleHeader;
            so.FindProperty("roleGoalText").objectReferenceValue = roleGoal;
            so.FindProperty("skill1Icon").objectReferenceValue = skill1Icon;
            so.FindProperty("skill1TitleText").objectReferenceValue = skill1Title;
            so.FindProperty("skill1DescText").objectReferenceValue = skill1Desc;
            so.FindProperty("skill2Icon").objectReferenceValue = skill2Icon;
            so.FindProperty("skill2TitleText").objectReferenceValue = skill2Title;
            so.FindProperty("skill2DescText").objectReferenceValue = skill2Desc;
            so.FindProperty("rulesFooterText").objectReferenceValue = rulesFooter;
            so.FindProperty("chaserShootSprite").objectReferenceValue = chaserShoot;
            so.FindProperty("chaserSprintSprite").objectReferenceValue = chaserSprint;
            so.FindProperty("runnerSprintSprite").objectReferenceValue = runnerSprint;
            so.FindProperty("runnerDecoySprite").objectReferenceValue = runnerDecoy;
            so.FindProperty("teamSizePrevButton").objectReferenceValue = teamSizePrev;
            so.FindProperty("teamSizeNextButton").objectReferenceValue = teamSizeNext;
            so.FindProperty("teamSizeValueText").objectReferenceValue = teamSizeVal;
            so.FindProperty("teamSizeSubText").objectReferenceValue = teamSizeSub;
            so.FindProperty("difficultyPrevButton").objectReferenceValue = diffPrev;
            so.FindProperty("difficultyNextButton").objectReferenceValue = diffNext;
            so.FindProperty("difficultyValueText").objectReferenceValue = diffVal;
            so.FindProperty("difficultySubText").objectReferenceValue = diffSub;
            so.ApplyModifiedPropertiesWithoutUndo();

            return view;
        }

        private static void CreateSkillInfoRow(
            Transform parent,
            string name,
            float anchorY,
            Sprite defaultIcon,
            out Image iconImg,
            out TMP_Text titleTxt,
            out TMP_Text descTxt)
        {
            var row = new GameObject(name, typeof(RectTransform));
            row.transform.SetParent(parent, false);
            Place(row.GetComponent<RectTransform>(), new Vector2(0.5f, anchorY), new Vector2(920f, 112f));

            var rowBg = row.AddComponent<Image>();
            rowBg.color = new Color(1f, 1f, 1f, 0.35f);

            iconImg = CreateImage("Icon", row.transform, defaultIcon, Color.white);
            iconImg.preserveAspect = true;
            Place(iconImg.rectTransform, new Vector2(0.08f, 0.5f), new Vector2(92f, 92f));

            titleTxt = CreateTmp("Title", row.transform, "Skill", 30, TextDark, FontStyles.Bold);
            Place(titleTxt.rectTransform, new Vector2(0.56f, 0.68f), new Vector2(760f, 40f));
            titleTxt.alignment = TextAlignmentOptions.Left;

            descTxt = CreateTmp("Desc", row.transform, "Description", 24, TextMuted, FontStyles.Normal);
            Place(descTxt.rectTransform, new Vector2(0.56f, 0.30f), new Vector2(760f, 52f));
            descTxt.alignment = TextAlignmentOptions.TopLeft;
            descTxt.textWrappingMode = TextWrappingModes.Normal;
        }

        private static void CreateMatchSettingCard(
            Transform parent,
            string name,
            Vector2 anchor,
            string headerLabel,
            string defaultValue,
            string defaultSub,
            Sprite cardBgSprite,
            Sprite prevSprite,
            Sprite nextSprite,
            out Button prevBtn,
            out Button nextBtn,
            out TMP_Text valText,
            out TMP_Text subText)
        {
            var card = CreateImage(name, parent, cardBgSprite, new Color(0.14f, 0.30f, 0.40f, 0.88f));
            Place(card.rectTransform, anchor, new Vector2(240f, 320f));

            // Top cyan header strip
            var headerStrip = CreateImage("HeaderStrip", card.transform, null, CardCyanHeader);
            headerStrip.rectTransform.anchorMin = new Vector2(0f, 0.78f);
            headerStrip.rectTransform.anchorMax = new Vector2(1f, 1f);
            headerStrip.rectTransform.offsetMin = Vector2.zero;
            headerStrip.rectTransform.offsetMax = Vector2.zero;

            var headerText = CreateTmp("HeaderLabel", headerStrip.transform, headerLabel, 30, Color.white, FontStyles.Bold);
            Stretch(headerText.rectTransform);
            AddOutline(headerText, DarkSlate, 0.2f);

            // Big center value
            valText = CreateTmp("ValueText", card.transform, defaultValue, 62, Color.white, FontStyles.Bold);
            Place(valText.rectTransform, new Vector2(0.5f, 0.46f), new Vector2(210f, 90f));
            AddOutline(valText, DarkSlate, 0.2f);

            // Sub-label underneath
            subText = CreateTmp("SubText", card.transform, defaultSub, 24, new Color(0.85f, 0.96f, 1f, 1f), FontStyles.Bold);
            Place(subText.rectTransform, new Vector2(0.5f, 0.16f), new Vector2(220f, 44f));
            AddOutline(subText, DarkSlate, 0.18f);

            // Left / Right triangle arrows on outer edges
            prevBtn = CreateIconButton("PrevButton", card.transform, prevSprite, new Vector2(56f, 64f));
            Place(prevBtn.GetComponent<RectTransform>(), new Vector2(0f, 0.46f), new Vector2(56f, 64f));

            nextBtn = CreateIconButton("NextButton", card.transform, nextSprite, new Vector2(56f, 64f));
            Place(nextBtn.GetComponent<RectTransform>(), new Vector2(1f, 0.46f), new Vector2(56f, 64f));
        }

        // ---------- REUSABLE SETTINGS PANEL ----------

        private static SettingsPanelView BuildSettingsPanel(Transform parent)
        {
            var panelGo = new GameObject("SettingsPanel", typeof(RectTransform));
            panelGo.transform.SetParent(parent, false);
            Stretch(panelGo.GetComponent<RectTransform>());

            var bg = panelGo.AddComponent<Image>();
            bg.color = ScreenTealBg;

            // Top-left BACK button
            var backBtn = CreateStyledButton(
                "BackButton",
                panelGo.transform,
                FindUiSprite("cài đặt", "yellow panel 1"),
                "BACK",
                48,
                Color.white,
                new Vector2(270f, 118f));
            AnchorTopLeft(backBtn.GetComponent<RectTransform>(), new Vector2(135f, -78f));

            // Decorative Gears on left
            var gearLarge = CreateImage("GearLarge", panelGo.transform, FindUiSprite("cài đặt", "image 5"), Color.white);
            gearLarge.preserveAspect = true;
            Place(gearLarge.rectTransform, new Vector2(0.21f, 0.54f), new Vector2(430f, 430f));

            var gearSmall = CreateImage("GearSmall", panelGo.transform, FindUiSprite("cài đặt", "image 6"), Color.white);
            gearSmall.preserveAspect = true;
            Place(gearSmall.rectTransform, new Vector2(0.34f, 0.28f), new Vector2(240f, 240f));

            // Right cyan box (Rectangle 156) with white outline frame
            var frameOuter = CreateImage("SettingsFrameOuter", panelGo.transform, null, Color.white);
            Place(frameOuter.rectTransform, new Vector2(0.75f, 0.51f), new Vector2(806f, 810f));

            var box = CreateImage("SettingsBox", frameOuter.transform, FindUiSprite("cài đặt", "Rectangle 156"), Color.white);
            Stretch(box.rectTransform, 6f);

            Sprite headerBar = FindUiSprite("cài đặt", "Rectangle 175");
            Sprite leftArrow = FindUiSprite("cài đặt", "Rectangle 177");
            Sprite rightArrow = FindUiSprite("cài đặt", "Rectangle 178");

            // SFX Section Header
            CreateSettingsSectionHeader(box.transform, "SfxHeader", "SFX", 0.90f, headerBar);
            CreateSettingsRow(box.transform, "MusicRow", "Music", "ON", 0.79f, leftArrow, rightArrow,
                out var musicPrev, out var musicNext, out var musicVal);
            CreateSettingsRow(box.transform, "SoundRow", "Sound", "ON", 0.69f, leftArrow, rightArrow,
                out var soundPrev, out var soundNext, out var soundVal);

            // VFX Section Header (Language + FPS Limit; Graphic omitted as requested)
            CreateSettingsSectionHeader(box.transform, "VfxHeader", "VFX", 0.56f, headerBar);
            CreateSettingsRow(box.transform, "LanguageRow", "Language", "English", 0.45f, leftArrow, rightArrow,
                out var langPrev, out var langNext, out var langVal);
            CreateSettingsRow(box.transform, "FpsRow", "FPS Limit", "60", 0.35f, leftArrow, rightArrow,
                out var fpsPrev, out var fpsNext, out var fpsVal);

            var view = panelGo.AddComponent<SettingsPanelView>();
            var so = new SerializedObject(view);
            so.FindProperty("backButton").objectReferenceValue = backBtn;
            so.FindProperty("gearLarge").objectReferenceValue = gearLarge.rectTransform;
            so.FindProperty("gearSmall").objectReferenceValue = gearSmall.rectTransform;
            so.FindProperty("musicPrevButton").objectReferenceValue = musicPrev;
            so.FindProperty("musicNextButton").objectReferenceValue = musicNext;
            so.FindProperty("musicValueText").objectReferenceValue = musicVal;
            so.FindProperty("soundPrevButton").objectReferenceValue = soundPrev;
            so.FindProperty("soundNextButton").objectReferenceValue = soundNext;
            so.FindProperty("soundValueText").objectReferenceValue = soundVal;
            so.FindProperty("languagePrevButton").objectReferenceValue = langPrev;
            so.FindProperty("languageNextButton").objectReferenceValue = langNext;
            so.FindProperty("languageValueText").objectReferenceValue = langVal;
            so.FindProperty("fpsPrevButton").objectReferenceValue = fpsPrev;
            so.FindProperty("fpsNextButton").objectReferenceValue = fpsNext;
            so.FindProperty("fpsValueText").objectReferenceValue = fpsVal;
            so.ApplyModifiedPropertiesWithoutUndo();

            return view;
        }

        private static void CreateSettingsSectionHeader(Transform parent, string name, string title, float anchorY, Sprite barSprite)
        {
            var bar = CreateImage(name, parent, barSprite, Color.white);
            Place(bar.rectTransform, new Vector2(0.5f, anchorY), new Vector2(730f, 62f));

            var txt = CreateTmp("Label", bar.transform, title, 36, Color.white, FontStyles.Bold);
            txt.alignment = TextAlignmentOptions.Left;
            txt.rectTransform.anchorMin = new Vector2(0.04f, 0f);
            txt.rectTransform.anchorMax = new Vector2(0.96f, 1f);
            txt.rectTransform.offsetMin = Vector2.zero;
            txt.rectTransform.offsetMax = Vector2.zero;
            AddOutline(txt, DarkSlate, 0.18f);
        }

        private static void CreateSettingsRow(
            Transform parent,
            string name,
            string label,
            string defaultVal,
            float anchorY,
            Sprite leftArrow,
            Sprite rightArrow,
            out Button prevBtn,
            out Button nextBtn,
            out TMP_Text valueText)
        {
            var row = new GameObject(name, typeof(RectTransform));
            row.transform.SetParent(parent, false);
            Place(row.GetComponent<RectTransform>(), new Vector2(0.5f, anchorY), new Vector2(710f, 64f));

            var labelTxt = CreateTmp("Label", row.transform, label, 34, Color.white, FontStyles.Bold);
            labelTxt.alignment = TextAlignmentOptions.Left;
            Place(labelTxt.rectTransform, new Vector2(0.24f, 0.5f), new Vector2(320f, 56f));
            AddOutline(labelTxt, DarkSlate, 0.16f);

            prevBtn = CreateIconButton("PrevButton", row.transform, leftArrow, new Vector2(44f, 52f));
            Place(prevBtn.GetComponent<RectTransform>(), new Vector2(0.66f, 0.5f), new Vector2(44f, 52f));

            valueText = CreateTmp("ValueText", row.transform, defaultVal, 34, Color.white, FontStyles.Bold);
            Place(valueText.rectTransform, new Vector2(0.81f, 0.5f), new Vector2(180f, 56f));
            AddOutline(valueText, DarkSlate, 0.16f);

            nextBtn = CreateIconButton("NextButton", row.transform, rightArrow, new Vector2(44f, 52f));
            Place(nextBtn.GetComponent<RectTransform>(), new Vector2(0.96f, 0.5f), new Vector2(44f, 52f));
        }

        // ---------- 3. GAME SCENE (HUD + PAUSE + ROUND OVER + JOYSTICK) ----------

        private static void UpdateGameScene()
        {
            var scene = EditorSceneManager.OpenScene(GameScenePath, OpenSceneMode.Single);

            // 1. Disable Role Reveal on MatchController
            var matchController = UnityEngine.Object.FindFirstObjectByType<MatchController>(FindObjectsInactive.Include);
            if (matchController != null)
            {
                var mcSo = new SerializedObject(matchController);
                mcSo.FindProperty("roleRevealDurationSeconds").floatValue = 0f;
                mcSo.ApplyModifiedPropertiesWithoutUndo();
            }

            // 2. Update Ultimate Joystick sprites
            var joystick = UnityEngine.Object.FindFirstObjectByType<UltimateJoystick>(FindObjectsInactive.Include);
            if (joystick != null)
            {
                Sprite joyBaseSprite = FindUiSprite("gameplay", "joystick_1 1");
                Sprite joyKnobSprite = FindUiSprite("gameplay", "joystick_2 1");
                var joySo = new SerializedObject(joystick);
                var baseRt = joySo.FindProperty("joystickBase")?.objectReferenceValue as RectTransform;
                var knobRt = joySo.FindProperty("joystick")?.objectReferenceValue as RectTransform;

                if (baseRt != null && joyBaseSprite != null)
                {
                    var img = baseRt.GetComponent<Image>();
                    if (img != null) { img.sprite = joyBaseSprite; img.color = Color.white; }
                }

                if (knobRt != null && joyKnobSprite != null)
                {
                    var img = knobRt.GetComponent<Image>();
                    if (img != null) { img.sprite = joyKnobSprite; img.color = Color.white; }
                }
            }

            // 3. Locate UICanvas / HUD / EndView
            var hud = UnityEngine.Object.FindFirstObjectByType<MatchHudView>(FindObjectsInactive.Include);
            var endView = UnityEngine.Object.FindFirstObjectByType<MatchEndView>(FindObjectsInactive.Include);
            if (hud == null || endView == null)
            {
                Debug.LogError("[NewUISetup] Missing MatchHudView or MatchEndView in Game.unity.");
                return;
            }

            var canvas = hud.GetComponentInParent<Canvas>(true);
            if (canvas != null)
            {
                var scaler = canvas.GetComponent<CanvasScaler>();
                if (scaler != null)
                {
                    scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                    scaler.referenceResolution = new Vector2(1920f, 1080f);
                    scaler.matchWidthOrHeight = 0.5f;
                }
            }

            // Clean old children inside HUD and EndView while preserving their GameObjects & components
            ClearChildren(hud.transform);
            ClearChildren(endView.transform);
            // Also remove any stray RoleRevealCard sitting directly under canvas
            if (canvas != null)
            {
                foreach (var oldCard in canvas.GetComponentsInChildren<Transform>(true)
                             .Where(t => t != null && t.name == "RoleRevealCard").ToArray())
                {
                    UnityEngine.Object.DestroyImmediate(oldCard.gameObject);
                }
            }

            Stretch(hud.GetComponent<RectTransform>());
            Stretch(endView.GetComponent<RectTransform>());

            BuildGameHud(hud);
            BuildGameEndView(endView);

            // Ensure EndView renders on top of HUD
            endView.transform.SetAsLastSibling();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[NewUISetup] Saved " + GameScenePath);
        }

        private static void BuildGameHud(MatchHudView hud)
        {
            Transform root = hud.transform;

            // Top-center Timer (panel_time 1)
            var timerPanel = CreateImage("TimerPanel", root, FindUiSprite("gameplay", "panel_time 1"), Color.white);
            AnchorTopCenter(timerPanel.rectTransform, new Vector2(0f, -68f), new Vector2(204f, 110f));

            var clockText = CreateTmp("ClockText", timerPanel.transform, "1:30", 50, Color.white, FontStyles.Bold);
            Stretch(clockText.rectTransform);
            clockText.rectTransform.anchoredPosition = new Vector2(0f, 4f);
            AddOutline(clockText, new Color(0.55f, 0.38f, 0.05f, 1f), 0.22f);

            // Top-right Pause button (pause.png)
            var pauseBtn = CreateIconButton("Btn_Pause", root, FindUiSprite("gameplay", "pause"), new Vector2(54f, 74f));
            AnchorTopRight(pauseBtn.GetComponent<RectTransform>(), new Vector2(-56f, -66f));

            // Top-right Survival Left panel (panel_player 1)
            var survivalPanel = CreateImage("SurvivalPanel", root, FindUiSprite("gameplay", "panel_player 1"), Color.white);
            AnchorTopRight(survivalPanel.rectTransform, new Vector2(-142f, -180f), new Vector2(284f, 118f));

            var survivalLabel = CreateTmp("SurvivalLabel", survivalPanel.transform, "Survival left", 24, new Color(0.88f, 0.94f, 0.98f, 1f), FontStyles.Bold);
            Place(survivalLabel.rectTransform, new Vector2(0.54f, 0.74f), new Vector2(240f, 34f));
            AddOutline(survivalLabel, DarkSlate, 0.18f);

            var runnersText = CreateTmp("RunnersText", survivalPanel.transform, "4", 48, Color.white, FontStyles.Bold);
            Place(runnersText.rectTransform, new Vector2(0.54f, 0.36f), new Vector2(240f, 56f));
            AddOutline(runnersText, DarkSlate, 0.22f);

            // Head-Start Banner (top-center below timer)
            var headStartBanner = CreateImage("HeadStartBanner", root, null, new Color(0.10f, 0.16f, 0.22f, 0.86f));
            headStartBanner.raycastTarget = false;
            AnchorTopCenter(headStartBanner.rectTransform, new Vector2(0f, -195f), new Vector2(780f, 108f));

            var hsTitle = CreateTmp("HeadStartTitleText", headStartBanner.transform, "BẠN LÀ RUNNER — HÃY CHẠY TRƯỚC!", 30, Color.white, FontStyles.Bold);
            hsTitle.raycastTarget = false;
            Place(hsTitle.rectTransform, new Vector2(0.5f, 0.68f), new Vector2(740f, 42f));
            AddOutline(hsTitle, DarkSlate, 0.18f);

            var hsTimer = CreateTmp("HeadStartTimerText", headStartBanner.transform, "Hãy tìm chỗ trốn! Chaser xuất phát sau: 10s", 24, Color.white, FontStyles.Normal);
            hsTimer.raycastTarget = false;
            Place(hsTimer.rectTransform, new Vector2(0.5f, 0.28f), new Vector2(740f, 36f));
            AddOutline(hsTimer, DarkSlate, 0.16f);
            headStartBanner.gameObject.SetActive(false);

            // Big Center Countdown (3 - 2 - 1 - READY!)
            var centerCountdown = CreateTmp("CenterCountdownText", root, "3", 150, Color.white, FontStyles.Bold);
            centerCountdown.raycastTarget = false;
            Place(centerCountdown.rectTransform, new Vector2(0.5f, 0.54f), new Vector2(700f, 220f));
            AddOutline(centerCountdown, DarkSlate, 0.26f);
            centerCountdown.gameObject.SetActive(false);

            // Spectating Banner (when player runner is jailed)
            var spectatingBanner = CreateImage("SpectatingBanner", root, null, new Color(0.10f, 0.14f, 0.20f, 0.85f));
            spectatingBanner.raycastTarget = false;
            AnchorBottomCenter(spectatingBanner.rectTransform, new Vector2(0f, 80f), new Vector2(680f, 64f));
            var specText = CreateTmp("SpectatingText", spectatingBanner.transform, "Bạn đã bị bắt — đang quan sát đồng đội...", 26, Color.white, FontStyles.Bold);
            specText.raycastTarget = false;
            Stretch(specText.rectTransform);
            AddOutline(specText, DarkSlate, 0.18f);
            spectatingBanner.gameObject.SetActive(false);

            // ---- SKILL BUTTONS (Bottom-Right) ----
            var chaserGroup = new GameObject("ChaserActionGroup", typeof(RectTransform));
            chaserGroup.transform.SetParent(root, false);
            Stretch(chaserGroup.GetComponent<RectTransform>());

            var shootBtn = CreateAbilityButton(
                "Btn_Shoot",
                chaserGroup.transform,
                FindUiSprite("gameplay", "button_ban_trung"),
                new Vector2(-145f, 345f),
                new Vector2(158f, 158f),
                abilityIndex: 0,
                AbilityButtonView.RoleVisibility.ChaserOnly);

            var chaserSprintBtn = CreateAbilityButton(
                "Btn_ChaserSpeedBoost",
                chaserGroup.transform,
                FindUiSprite("gameplay", "button_chay"),
                new Vector2(-175f, 150f),
                new Vector2(192f, 192f),
                abilityIndex: 1,
                AbilityButtonView.RoleVisibility.ChaserOnly);

            var runnerGroup = new GameObject("RunnerActionGroup", typeof(RectTransform));
            runnerGroup.transform.SetParent(root, false);
            Stretch(runnerGroup.GetComponent<RectTransform>());

            var runnerDecoyBtn = CreateAbilityButton(
                "Btn_Decoy",
                runnerGroup.transform,
                FindUiSprite("gameplay", "button_runner_phan_than"),
                new Vector2(-145f, 345f),
                new Vector2(158f, 158f),
                abilityIndex: 1,
                AbilityButtonView.RoleVisibility.RunnerOnly);

            var runnerSprintBtn = CreateAbilityButton(
                "Btn_SpeedBoost",
                runnerGroup.transform,
                FindUiSprite("gameplay", "button_runner_chay"),
                new Vector2(-175f, 150f),
                new Vector2(192f, 192f),
                abilityIndex: 0,
                AbilityButtonView.RoleVisibility.RunnerOnly);

            // ---- PAUSE PANEL (Restyled to match new UI) ----
            var pausePanel = CreateImage("PausePanel", root, null, ScrimDark);
            Stretch(pausePanel.rectTransform);

            var pauseFrame = CreateImage("PauseFrameOuter", pausePanel.transform, null, Color.white);
            Place(pauseFrame.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(600f, 560f));

            var pauseBox = CreateImage("PauseBox", pauseFrame.transform, FindUiSprite("cài đặt", "Rectangle 156"), Color.white);
            Stretch(pauseBox.rectTransform, 6f);

            var pauseHeader = CreateImage("PauseHeader", pauseBox.transform, FindUiSprite("cài đặt", "Rectangle 175"), Color.white);
            Place(pauseHeader.rectTransform, new Vector2(0.5f, 0.86f), new Vector2(520f, 68f));
            var pauseTitle = CreateTmp("PauseTitle", pauseHeader.transform, "TẠM DỪNG", 38, Color.white, FontStyles.Bold);
            Stretch(pauseTitle.rectTransform);
            AddOutline(pauseTitle, DarkSlate, 0.2f);

            var resumeBtn = CreateStyledButton("Btn_Resume", pauseBox.transform, FindUiSprite("bot", "btn_blue 1"), "TIẾP TỤC", 40, Color.white, new Vector2(390f, 102f));
            Place(resumeBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 0.62f), new Vector2(390f, 102f));

            var replayBtn = CreateStyledButton("Btn_PauseReplay", pauseBox.transform, FindUiSprite("home", "bg_button"), "CHƠI LẠI", 40, Color.white, new Vector2(390f, 102f));
            Place(replayBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 0.39f), new Vector2(390f, 102f));

            var menuBtn = CreateStyledButton("Btn_PauseQuit", pauseBox.transform, FindUiSprite("cài đặt", "Rectangle 175"), "VỀ MENU", 36, Color.white, new Vector2(360f, 82f));
            Place(menuBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 0.17f), new Vector2(360f, 82f));

            pausePanel.gameObject.SetActive(false);

            // Wire MatchHudView
            var so = new SerializedObject(hud);
            so.FindProperty("clockText").objectReferenceValue = clockText;
            so.FindProperty("runnersText").objectReferenceValue = runnersText;
            so.FindProperty("roleText").objectReferenceValue = null;
            so.FindProperty("spectatingBanner").objectReferenceValue = spectatingBanner.gameObject;
            so.FindProperty("headStartBanner").objectReferenceValue = headStartBanner.gameObject;
            so.FindProperty("headStartBannerBg").objectReferenceValue = headStartBanner;
            so.FindProperty("headStartTitleText").objectReferenceValue = hsTitle;
            so.FindProperty("headStartTimerText").objectReferenceValue = hsTimer;
            so.FindProperty("centerCountdownText").objectReferenceValue = centerCountdown;
            so.FindProperty("roleRevealPanel").objectReferenceValue = null;
            so.FindProperty("roleRevealBg").objectReferenceValue = null;
            so.FindProperty("roleRevealTitleText").objectReferenceValue = null;
            so.FindProperty("roleRevealSubtitleText").objectReferenceValue = null;
            so.FindProperty("chaserActionGroup").objectReferenceValue = chaserGroup;
            so.FindProperty("runnerActionGroup").objectReferenceValue = runnerGroup;

            var abilityProp = so.FindProperty("abilityButtons");
            abilityProp.arraySize = 4;
            abilityProp.GetArrayElementAtIndex(0).objectReferenceValue = shootBtn;
            abilityProp.GetArrayElementAtIndex(1).objectReferenceValue = chaserSprintBtn;
            abilityProp.GetArrayElementAtIndex(2).objectReferenceValue = runnerSprintBtn;
            abilityProp.GetArrayElementAtIndex(3).objectReferenceValue = runnerDecoyBtn;

            so.FindProperty("pauseButton").objectReferenceValue = pauseBtn;
            so.FindProperty("pausePanel").objectReferenceValue = pausePanel.gameObject;
            so.FindProperty("resumeButton").objectReferenceValue = resumeBtn;
            so.FindProperty("pauseReplayButton").objectReferenceValue = replayBtn;
            so.FindProperty("pauseQuitButton").objectReferenceValue = menuBtn;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static AbilityButtonView CreateAbilityButton(
            string name,
            Transform parent,
            Sprite iconSprite,
            Vector2 bottomRightOffset,
            Vector2 size,
            int abilityIndex,
            AbilityButtonView.RoleVisibility visibility)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            AnchorBottomRight(rt, bottomRightOffset, size);

            var img = go.AddComponent<Image>();
            img.sprite = iconSprite;
            img.preserveAspect = true;
            img.color = Color.white;

            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;

            // Radial cooldown overlay
            var cdImg = CreateImage("CooldownOverlay", go.transform, iconSprite, new Color(0.05f, 0.08f, 0.12f, 0.65f));
            cdImg.preserveAspect = true;
            cdImg.raycastTarget = false;
            Stretch(cdImg.rectTransform);
            cdImg.type = Image.Type.Filled;
            cdImg.fillMethod = Image.FillMethod.Radial360;
            cdImg.fillOrigin = (int)Image.Origin360.Top;
            cdImg.fillClockwise = false;
            cdImg.fillAmount = 0f;
            cdImg.enabled = false;

            var cdText = CreateTmp("CooldownText", go.transform, string.Empty, 44, Color.white, FontStyles.Bold);
            cdText.raycastTarget = false;
            Stretch(cdText.rectTransform);
            AddOutline(cdText, DarkSlate, 0.24f);

            var view = go.AddComponent<AbilityButtonView>();
            var so = new SerializedObject(view);
            so.FindProperty("abilityIndex").intValue = abilityIndex;
            so.FindProperty("roleVisibility").enumValueIndex = (int)visibility;
            so.FindProperty("button").objectReferenceValue = btn;
            so.FindProperty("cooldownFillImage").objectReferenceValue = cdImg;
            so.FindProperty("cooldownText").objectReferenceValue = cdText;
            so.ApplyModifiedPropertiesWithoutUndo();

            return view;
        }

        private static void BuildGameEndView(MatchEndView endView)
        {
            Transform root = endView.transform;

            var endPanel = new GameObject("EndPanel", typeof(RectTransform));
            endPanel.transform.SetParent(root, false);
            Stretch(endPanel.GetComponent<RectTransform>());

            var scrim = endPanel.AddComponent<Image>();
            scrim.color = ScrimDark;

            // ---- STAGE 1: ROUND OVER BANNER ----
            var roundOverGroup = new GameObject("RoundOverGroup", typeof(RectTransform));
            roundOverGroup.transform.SetParent(endPanel.transform, false);
            Stretch(roundOverGroup.GetComponent<RectTransform>());

            var bannerStrip = CreateImage("BannerStrip", roundOverGroup.transform, FindUiSprite("roundover", "Group 11"), Color.white);
            bannerStrip.preserveAspect = true;
            Place(bannerStrip.rectTransform, new Vector2(0.5f, 0.49f), new Vector2(1920f, 503f));

            var leftBars = CreateImage("LeftBars", roundOverGroup.transform, FindUiSprite("roundover", "Group 9"), Color.white);
            leftBars.preserveAspect = true;
            Place(leftBars.rectTransform, new Vector2(0.09f, 0.49f), new Vector2(392f, 232f));

            var rightBars = CreateImage("RightBars", roundOverGroup.transform, FindUiSprite("roundover", "Group 10"), Color.white);
            rightBars.preserveAspect = true;
            Place(rightBars.rectTransform, new Vector2(0.92f, 0.49f), new Vector2(331f, 220f));

            var roundOverTitle = CreateImage("RoundOverTitle", roundOverGroup.transform, FindUiSprite("roundover", "Group 8"), Color.white);
            roundOverTitle.preserveAspect = true;
            Place(roundOverTitle.rectTransform, new Vector2(0.52f, 0.50f), new Vector2(955f, 526f));

            // ---- STAGE 2: RESULT CARD ----
            var resultFrame = CreateImage("ResultCard", endPanel.transform, null, Color.white);
            Place(resultFrame.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(720f, 520f));

            var resultBox = CreateImage("ResultBox", resultFrame.transform, FindUiSprite("cài đặt", "Rectangle 156"), Color.white);
            Stretch(resultBox.rectTransform, 6f);

            var resultHeader = CreateImage("ResultHeader", resultBox.transform, FindUiSprite("cài đặt", "Rectangle 175"), Color.white);
            Place(resultHeader.rectTransform, new Vector2(0.5f, 0.85f), new Vector2(640f, 70f));
            var headerLabel = CreateTmp("HeaderText", resultHeader.transform, "KẾT QUẢ TRẬN ĐẤU", 34, Color.white, FontStyles.Bold);
            Stretch(headerLabel.rectTransform);
            AddOutline(headerLabel, DarkSlate, 0.2f);

            var resultText = CreateTmp("ResultText", resultBox.transform, "BẠN THẮNG!", 78, Color.white, FontStyles.Bold);
            Place(resultText.rectTransform, new Vector2(0.5f, 0.60f), new Vector2(640f, 110f));
            AddOutline(resultText, DarkSlate, 0.22f);

            var resultSubText = CreateTmp("ResultSubText", resultBox.transform, "Sẵn sàng cho trận tiếp theo?", 28, Color.white, FontStyles.Normal);
            Place(resultSubText.rectTransform, new Vector2(0.5f, 0.43f), new Vector2(620f, 52f));
            AddOutline(resultSubText, DarkSlate, 0.16f);

            var replayBtn = CreateStyledButton("ReplayButton", resultBox.transform, FindUiSprite("bot", "btn_blue 1"), "CHƠI LẠI", 38, Color.white, new Vector2(290f, 102f));
            Place(replayBtn.GetComponent<RectTransform>(), new Vector2(0.28f, 0.20f), new Vector2(290f, 102f));

            var menuBtn = CreateStyledButton("QuitButton", resultBox.transform, FindUiSprite("home", "bg_button"), "VỀ MENU", 38, Color.white, new Vector2(290f, 102f));
            Place(menuBtn.GetComponent<RectTransform>(), new Vector2(0.72f, 0.20f), new Vector2(290f, 102f));

            resultFrame.gameObject.SetActive(false);
            roundOverGroup.SetActive(false);
            endPanel.SetActive(false);

            // Wire MatchEndView
            var so = new SerializedObject(endView);
            so.FindProperty("panel").objectReferenceValue = endPanel;
            so.FindProperty("backdropScrim").objectReferenceValue = scrim;
            so.FindProperty("roundOverGroup").objectReferenceValue = roundOverGroup;
            so.FindProperty("bannerStrip").objectReferenceValue = bannerStrip.rectTransform;
            so.FindProperty("leftBars").objectReferenceValue = leftBars.rectTransform;
            so.FindProperty("rightBars").objectReferenceValue = rightBars.rectTransform;
            so.FindProperty("roundOverTitle").objectReferenceValue = roundOverTitle.rectTransform;
            so.FindProperty("roundOverHoldSeconds").floatValue = 1.75f;
            so.FindProperty("resultCard").objectReferenceValue = resultFrame.gameObject;
            so.FindProperty("resultText").objectReferenceValue = resultText;
            so.FindProperty("resultSubText").objectReferenceValue = resultSubText;
            so.FindProperty("replayButton").objectReferenceValue = replayBtn;
            so.FindProperty("quitButton").objectReferenceValue = menuBtn;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // ---------- BUILD SETTINGS ----------

        private static void SetBuildSettings()
        {
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(LoadingScenePath, true),
                new EditorBuildSettingsScene(MenuScenePath, true),
                new EditorBuildSettingsScene(GameScenePath, true),
            };
        }

        // ---------- UI PRIMITIVES ----------

        private static void CreateCameraAndEventSystem(Color bgColor)
        {
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = bgColor;
            camGo.AddComponent<AudioListener>();

            var esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            esGo.AddComponent<InputSystemUIInputModule>();
        }

        private static Canvas CreateCanvas(string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            go.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        private static Image CreateImage(string name, Transform parent, Sprite sprite, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            return img;
        }

        private static TextMeshProUGUI CreateTmp(string name, Transform parent, string text, float size, Color color, FontStyles style)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var tmp = go.AddComponent<TextMeshProUGUI>();
            if (cachedFont != null)
            {
                tmp.font = cachedFont;
            }
            tmp.text = text;
            tmp.fontSize = size;
            tmp.fontStyle = style;
            tmp.color = color;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.textWrappingMode = TextWrappingModes.NoWrap;
            return tmp;
        }

        private static void EnsureOutlineMaterials()
        {
            cachedDarkOutlineMat = null;
            cachedGoldOutlineMat = null;

            if (cachedFont == null || cachedFont.material == null)
            {
                Debug.LogWarning("[NewUISetup] Cannot create TMP outline materials: default TMP font or material missing.");
                return;
            }

            if (!AssetDatabase.IsValidFolder(MaterialsFolder))
            {
                AssetDatabase.CreateFolder(UiRootFolder, "Materials");
            }

            cachedDarkOutlineMat = CreateOrUpdateOutlineMaterial(DarkOutlineMatPath, DarkSlate, 0.22f, 0.08f);
            cachedGoldOutlineMat = CreateOrUpdateOutlineMaterial(GoldOutlineMatPath, GoldOutline, 0.22f, 0.08f);
        }

        private static Material CreateOrUpdateOutlineMaterial(string assetPath, Color outlineColor, float outlineWidth, float faceDilate)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(assetPath);
            if (mat == null)
            {
                mat = new Material(cachedFont.material);
                AssetDatabase.CreateAsset(mat, assetPath);
            }
            else
            {
                mat.shader = cachedFont.material.shader;
                mat.CopyPropertiesFromMaterial(cachedFont.material);
            }

            mat.EnableKeyword("OUTLINE_ON");
            mat.SetColor(ShaderUtilities.ID_OutlineColor, outlineColor);
            mat.SetFloat(ShaderUtilities.ID_OutlineWidth, outlineWidth);
            mat.SetFloat(ShaderUtilities.ID_FaceDilate, faceDilate);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static void AddOutline(TMP_Text tmp, Color color, float width)
        {
            if (tmp == null) return;
            bool isGold = color.r > 0.4f && color.b < 0.2f;
            Material targetMat = isGold ? cachedGoldOutlineMat : cachedDarkOutlineMat;
            if (targetMat != null)
            {
                tmp.fontSharedMaterial = targetMat;
            }
        }

        private static Button CreateStyledButton(
            string name,
            Transform parent,
            Sprite sprite,
            string label,
            float fontSize,
            Color textColor,
            Vector2 size)
        {
            var img = CreateImage(name, parent, sprite, Color.white);
            img.rectTransform.sizeDelta = size;
            var btn = img.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;

            var txt = CreateTmp("Label", img.transform, label, fontSize, textColor, FontStyles.Bold);
            txt.raycastTarget = false;
            Stretch(txt.rectTransform);
            AddOutline(txt, DarkSlate, 0.2f);

            return btn;
        }

        private static Button CreateIconButton(string name, Transform parent, Sprite sprite, Vector2 size)
        {
            var img = CreateImage(name, parent, sprite, Color.white);
            img.preserveAspect = true;
            img.rectTransform.sizeDelta = size;
            var btn = img.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            return btn;
        }

        private static void ClearChildren(Transform parent)
        {
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                UnityEngine.Object.DestroyImmediate(parent.GetChild(i).gameObject);
            }
        }

        private static void Place(RectTransform rect, Vector2 anchor, Vector2 size)
        {
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = size;
        }

        private static void Stretch(RectTransform rect, float padding = 0f)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(padding, padding);
            rect.offsetMax = new Vector2(-padding, -padding);
        }

        private static void AnchorTopLeft(RectTransform rect, Vector2 pos, Vector2? size = null)
        {
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = pos;
            if (size.HasValue) rect.sizeDelta = size.Value;
        }

        private static void AnchorTopCenter(RectTransform rect, Vector2 pos, Vector2? size = null)
        {
            rect.anchorMin = new Vector2(0.5f, 1f);
            rect.anchorMax = new Vector2(0.5f, 1f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = pos;
            if (size.HasValue) rect.sizeDelta = size.Value;
        }

        private static void AnchorTopRight(RectTransform rect, Vector2 pos, Vector2? size = null)
        {
            rect.anchorMin = new Vector2(1f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = pos;
            if (size.HasValue) rect.sizeDelta = size.Value;
        }

        private static void AnchorBottomCenter(RectTransform rect, Vector2 pos, Vector2? size = null)
        {
            rect.anchorMin = new Vector2(0.5f, 0f);
            rect.anchorMax = new Vector2(0.5f, 0f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = pos;
            if (size.HasValue) rect.sizeDelta = size.Value;
        }

        private static void AnchorBottomRight(RectTransform rect, Vector2 pos, Vector2? size = null)
        {
            rect.anchorMin = new Vector2(1f, 0f);
            rect.anchorMax = new Vector2(1f, 0f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = pos;
            if (size.HasValue) rect.sizeDelta = size.Value;
        }
    }
}
#endif
