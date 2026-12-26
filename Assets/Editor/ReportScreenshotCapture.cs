#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using ChaseGame.Infrastructure;
using ChaseGame.Match;
using ChaseGame.Menu;

namespace ChaseGame.Editor
{
    /// <summary>
    /// Captures clean 1920x1080 screenshots of the new HIDE AND CHICK UI and Game scene (with Day Skybox)
    /// directly into docs/screenshots/raw/ for updating the thesis report.
    /// Does not modify or save any scene.
    /// </summary>
    public static class ReportScreenshotCapture
    {
        private const int Width = 1920;
        private const int Height = 1080;
        private const string OutputDir = "docs/screenshots/raw";

        [MenuItem("Tools/ChaseGame/Capture New UI Screenshots (For Report)")]
        public static void CaptureAll()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("[ReportScreenshotCapture] Exit Play mode first.");
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            string prevScenePath = EditorSceneManager.GetActiveScene().path;
            Directory.CreateDirectory(OutputDir);

            try
            {
                CaptureLoadingScene();
                CaptureMenuScene();
                CaptureGameScene();
            }
            finally
            {
                if (!string.IsNullOrEmpty(prevScenePath) && File.Exists(prevScenePath))
                {
                    EditorSceneManager.OpenScene(prevScenePath, OpenSceneMode.Single);
                }
            }

            Debug.Log("[ReportScreenshotCapture] Captured all 8 screenshots to " + Path.GetFullPath(OutputDir));
        }

        [MenuItem("Tools/ChaseGame/Capture Full Map (No NavMesh)")]
        public static void CaptureFullMap()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("[ReportScreenshotCapture] Exit Play mode first.");
                return;
            }

            string prevScenePath = EditorSceneManager.GetActiveScene().path;
            string outPath = "docs/screenshots/full_map_no_navmesh.png";
            Directory.CreateDirectory(Path.GetDirectoryName(outPath));

            try
            {
                EditorSceneManager.OpenScene("Assets/Scenes/Game.unity", OpenSceneMode.Single);

                // Compute arena center from Map_Final-6 fence bounds (-31.05..29.21, -25.24..25.36)
                Vector3 center = new Vector3(-0.92f, 0f, 0.06f);

                // Temporarily hide all UI canvases so only the clean 3D map is rendered
                var canvases = Object.FindObjectsByType<Canvas>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
                var disabledCanvases = new List<Canvas>();
                foreach (var c in canvases)
                {
                    if (c.enabled)
                    {
                        c.enabled = false;
                        disabledCanvases.Add(c);
                    }
                }

                var tempCamGo = new GameObject("__TempFullMapCam");
                var cam = tempCamGo.AddComponent<Camera>();
                cam.clearFlags = CameraClearFlags.Skybox;
                cam.nearClipPlane = 0.3f;
                cam.farClipPlane = 300f;
                cam.fieldOfView = 45f;
                cam.cullingMask = -1;

                // Elevated angled overview matching the arena layout (barn at bottom, exit at top, windmill right)
                cam.transform.position = center + new Vector3(0f, 48f, -34f);
                cam.transform.LookAt(center + new Vector3(0f, 0f, 1.5f));

                int w = 2560;
                int h = 1440;
                var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32);
                rt.antiAliasing = 1;
                rt.Create();

                try
                {
                    cam.targetTexture = rt;
                    cam.Render();

                    var prevActive = RenderTexture.active;
                    RenderTexture.active = rt;
                    var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
                    tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
                    tex.Apply();
                    RenderTexture.active = prevActive;

                    File.WriteAllBytes(outPath, tex.EncodeToPNG());
                    Object.DestroyImmediate(tex);
                    Debug.Log("[ReportScreenshotCapture] Captured full map to " + Path.GetFullPath(outPath));
                }
                finally
                {
                    cam.targetTexture = null;
                    rt.Release();
                    Object.DestroyImmediate(rt);
                    Object.DestroyImmediate(tempCamGo);

                    foreach (var c in disabledCanvases)
                    {
                        if (c != null) c.enabled = true;
                    }
                }
            }
            finally
            {
                if (!string.IsNullOrEmpty(prevScenePath) && File.Exists(prevScenePath))
                {
                    EditorSceneManager.OpenScene(prevScenePath, OpenSceneMode.Single);
                }
            }
        }

        private static void CaptureLoadingScene()
        {
            EditorSceneManager.OpenScene("Assets/Scenes/Loading.unity", OpenSceneMode.Single);

            var loader = Object.FindFirstObjectByType<LoadingBar>(FindObjectsInactive.Include);
            if (loader != null)
            {
                var so = new SerializedObject(loader);
                var barRoot = so.FindProperty("loadingBarRoot")?.objectReferenceValue as GameObject;
                var startBtn = so.FindProperty("startButton")?.objectReferenceValue as Button;
                if (barRoot != null) barRoot.SetActive(false);
                if (startBtn != null) startBtn.gameObject.SetActive(true);
            }

            RenderCurrentSceneToPng(Path.Combine(OutputDir, "01_loading.png"));
        }

        private static void CaptureMenuScene()
        {
            EditorSceneManager.OpenScene("Assets/Scenes/Menu.unity", OpenSceneMode.Single);

            var menu = Object.FindFirstObjectByType<MainMenuView>(FindObjectsInactive.Include);
            if (menu == null) return;

            var so = new SerializedObject(menu);
            var homePanel = so.FindProperty("homePanel")?.objectReferenceValue as GameObject;
            var matchSetup = so.FindProperty("matchSetupView")?.objectReferenceValue as MatchSetupView;
            var settingsPanel = so.FindProperty("settingsPanel")?.objectReferenceValue as SettingsPanelView;

            // 02: Home
            if (homePanel != null) homePanel.SetActive(true);
            if (matchSetup != null) matchSetup.gameObject.SetActive(false);
            if (settingsPanel != null) settingsPanel.gameObject.SetActive(false);
            RenderCurrentSceneToPng(Path.Combine(OutputDir, "02_home.png"));

            // 03: Match Setup (Chicken tab + How to Play + 4v4 + MED)
            if (homePanel != null) homePanel.SetActive(false);
            if (matchSetup != null)
            {
                matchSetup.gameObject.SetActive(true);
                // Populate dynamic text in EditMode via OnEnable/Refresh if needed
                var refresh = typeof(MatchSetupView).GetMethod("RefreshAll",
                    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                refresh?.Invoke(matchSetup, null);
            }
            if (settingsPanel != null) settingsPanel.gameObject.SetActive(false);
            RenderCurrentSceneToPng(Path.Combine(OutputDir, "03_match_setup.png"));

            // 04: Settings
            if (homePanel != null) homePanel.SetActive(false);
            if (matchSetup != null) matchSetup.gameObject.SetActive(false);
            if (settingsPanel != null)
            {
                settingsPanel.gameObject.SetActive(true);
                settingsPanel.Refresh();
            }
            RenderCurrentSceneToPng(Path.Combine(OutputDir, "04_settings.png"));
        }

        private static void CaptureGameScene()
        {
            EditorSceneManager.OpenScene("Assets/Scenes/Game.unity", OpenSceneMode.Single);

            // Position Main Camera nicely overlooking the farm arena and Day Skybox
            var cam = Camera.main;
            var scope = Object.FindFirstObjectByType<GameLifetimeScope>(FindObjectsInactive.Include);
            var spawnedPreviews = new List<GameObject>();

            if (scope != null)
            {
                var scopeSo = new SerializedObject(scope);
                var spawnSettingsProp = scopeSo.FindProperty("spawnSettings");
                if (spawnSettingsProp != null)
                {
                    var chaserPrefab = spawnSettingsProp.FindPropertyRelative("chaserPrefab")?.objectReferenceValue as Component;
                    var runnerPrefab = spawnSettingsProp.FindPropertyRelative("runnerPrefab")?.objectReferenceValue as Component;
                    var chaserPoints = spawnSettingsProp.FindPropertyRelative("chaserSpawnPoints");
                    var runnerPoints = spawnSettingsProp.FindPropertyRelative("runnerSpawnPoints");

                    // Spawn visual preview characters at spawn points (never saved to scene)
                    SpawnPreviewArray(chaserPrefab, chaserPoints, spawnedPreviews);
                    SpawnPreviewArray(runnerPrefab, runnerPoints, spawnedPreviews);

                    // Frame camera from a scenic vantage showing map + characters + sunny Day Skybox
                    if (cam != null && runnerPoints != null && runnerPoints.arraySize > 0)
                    {
                        var p0 = runnerPoints.GetArrayElementAtIndex(0).objectReferenceValue as Transform;
                        if (p0 != null)
                        {
                            cam.transform.position = p0.position + new Vector3(0f, 3.2f, -4.5f);
                            Vector3 lookTarget = new Vector3(0f, 2.2f, 2f);
                            cam.transform.LookAt(lookTarget);
                        }
                    }
                }
            }

            var hud = Object.FindFirstObjectByType<MatchHudView>(FindObjectsInactive.Include);
            var endView = Object.FindFirstObjectByType<MatchEndView>(FindObjectsInactive.Include);

            if (hud != null)
            {
                var hudSo = new SerializedObject(hud);
                var chaserGroup = hudSo.FindProperty("chaserActionGroup")?.objectReferenceValue as GameObject;
                var runnerGroup = hudSo.FindProperty("runnerActionGroup")?.objectReferenceValue as GameObject;
                var headStartBanner = hudSo.FindProperty("headStartBanner")?.objectReferenceValue as GameObject;
                var centerCountdown = hudSo.FindProperty("centerCountdownText")?.objectReferenceValue as Component;
                var pausePanel = hudSo.FindProperty("pausePanel")?.objectReferenceValue as GameObject;

                // 05: Live Gameplay HUD (Chaser perspective)
                if (chaserGroup != null) chaserGroup.SetActive(true);
                if (runnerGroup != null) runnerGroup.SetActive(false);
                if (headStartBanner != null) headStartBanner.SetActive(false);
                if (centerCountdown != null) centerCountdown.gameObject.SetActive(false);
                if (pausePanel != null) pausePanel.SetActive(false);
                hud.Render(74f, 3, 4);
                RenderCurrentSceneToPng(Path.Combine(OutputDir, "05_gameplay_hud.png"));

                // 06: Head-Start 10s + 3-2-1 Countdown (Runner perspective)
                if (chaserGroup != null) chaserGroup.SetActive(false);
                if (runnerGroup != null) runnerGroup.SetActive(true);
                hud.Render(90f, 4, 4);
                hud.RenderHeadStart(true, 3f, Characters.Team.Runner);
                hud.RenderCenterCountdown("3");
                if (centerCountdown != null) centerCountdown.transform.localScale = Vector3.one;
                RenderCurrentSceneToPng(Path.Combine(OutputDir, "06_gameplay_headstart.png"));

                // Reset overlays before EndView captures
                hud.RenderHeadStart(false, 0f, Characters.Team.Runner);
                hud.RenderCenterCountdown(string.Empty);
                if (chaserGroup != null) chaserGroup.SetActive(true);
                if (runnerGroup != null) runnerGroup.SetActive(false);
            }

            if (endView != null)
            {
                var endSo = new SerializedObject(endView);
                var endPanel = endSo.FindProperty("panel")?.objectReferenceValue as GameObject;
                var roundOverGroup = endSo.FindProperty("roundOverGroup")?.objectReferenceValue as GameObject;
                var resultCard = endSo.FindProperty("resultCard")?.objectReferenceValue as GameObject;

                // 07: Round Over Banner
                if (endPanel != null) endPanel.SetActive(true);
                if (roundOverGroup != null) roundOverGroup.SetActive(true);
                if (resultCard != null) resultCard.SetActive(false);
                RenderCurrentSceneToPng(Path.Combine(OutputDir, "07_roundover_banner.png"));

                // 08: Match End Result Card
                if (roundOverGroup != null) roundOverGroup.SetActive(false);
                if (resultCard != null) resultCard.SetActive(true);
                RenderCurrentSceneToPng(Path.Combine(OutputDir, "08_match_end_result.png"));
            }

            foreach (var go in spawnedPreviews)
            {
                if (go != null) Object.DestroyImmediate(go);
            }
        }

        private static void SpawnPreviewArray(Component prefab, SerializedProperty pointsProp, List<GameObject> spawned)
        {
            if (prefab == null || pointsProp == null) return;
            for (int i = 0; i < pointsProp.arraySize; i++)
            {
                var pt = pointsProp.GetArrayElementAtIndex(i).objectReferenceValue as Transform;
                if (pt == null) continue;
                var inst = Object.Instantiate(prefab.gameObject, pt.position, pt.rotation);
                spawned.Add(inst);
            }
        }

        /// <summary>
        /// Renders the current scene's Main Camera + all active Canvases into a crisp 1920x1080 PNG.
        /// Uses a single URP camera and antiAliasing = 1 (required for ReadPixels on macOS Metal/URP).
        /// </summary>
        private static void RenderCurrentSceneToPng(string filePath)
        {
            var rt = new RenderTexture(Width, Height, 24, RenderTextureFormat.ARGB32);
            rt.antiAliasing = 1;
            rt.Create();

            var mainCam = Camera.main;
            GameObject tempCamGo = null;
            if (mainCam == null)
            {
                tempCamGo = new GameObject("__TempCaptureCam");
                mainCam = tempCamGo.AddComponent<Camera>();
                mainCam.clearFlags = CameraClearFlags.SolidColor;
                mainCam.backgroundColor = Color.black;
            }

            var prevTarget = mainCam.targetTexture;
            int prevMask = mainCam.cullingMask;

            var canvases = Object.FindObjectsByType<Canvas>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)
                .Where(c => c.isRootCanvas)
                .ToList();

            var savedModes = new List<(Canvas canvas, RenderMode mode, Camera worldCam, float planeDist)>();
            float uiPlaneDist = Mathf.Max(0.15f, mainCam.nearClipPlane + 0.05f);

            foreach (var c in canvases)
            {
                savedModes.Add((c, c.renderMode, c.worldCamera, c.planeDistance));
                c.renderMode = RenderMode.ScreenSpaceCamera;
                c.worldCamera = mainCam;
                c.planeDistance = uiPlaneDist;
            }

            try
            {
                mainCam.cullingMask = -1; // include both 3D world and UI layers
                mainCam.targetTexture = rt;
                Canvas.ForceUpdateCanvases();
                mainCam.Render();

                var prevActive = RenderTexture.active;
                RenderTexture.active = rt;
                var tex = new Texture2D(Width, Height, TextureFormat.RGB24, false);
                tex.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
                tex.Apply();
                RenderTexture.active = prevActive;

                File.WriteAllBytes(filePath, tex.EncodeToPNG());
                Object.DestroyImmediate(tex);
            }
            finally
            {
                foreach (var s in savedModes)
                {
                    if (s.canvas != null)
                    {
                        s.canvas.renderMode = s.mode;
                        s.canvas.worldCamera = s.worldCam;
                        s.canvas.planeDistance = s.planeDist;
                    }
                }

                if (mainCam != null)
                {
                    mainCam.targetTexture = prevTarget;
                    mainCam.cullingMask = prevMask;
                }

                if (tempCamGo != null)
                {
                    Object.DestroyImmediate(tempCamGo);
                }

                rt.Release();
                Object.DestroyImmediate(rt);
            }
        }
    }
}
#endif
