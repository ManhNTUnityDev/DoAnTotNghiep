using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using DG.Tweening;
using ChaseGame.Characters;
using ChaseGame.Infrastructure;

namespace ChaseGame.Menu
{
    /// <summary>
    /// Pre-match setup screen:
    /// Left: Role selection tabs (CHICKEN / HUMAN) + dynamic HOW TO PLAY for the chosen role.
    /// Right: MATCH SETTING (Team Size 1v1..4v4 + Bot Difficulty Easy/Med/Hard) + NEXT button.
    /// </summary>
    public sealed class MatchSetupView : MonoBehaviour
    {
        private const int MinTeamSize = 1;
        private const int MaxTeamSize = 4;

        [Header("Navigation")]
        [SerializeField] private Button backButton;
        [SerializeField] private Button nextButton;

        [Header("Role Tabs")]
        [SerializeField] private Button chickenTabButton;
        [SerializeField] private CanvasGroup chickenTabGroup;
        [SerializeField] private Button humanTabButton;
        [SerializeField] private CanvasGroup humanTabGroup;

        [Header("How To Play Content")]
        [SerializeField] private TMP_Text roleHeaderText;
        [SerializeField] private TMP_Text roleGoalText;
        [SerializeField] private Image skill1Icon;
        [SerializeField] private TMP_Text skill1TitleText;
        [SerializeField] private TMP_Text skill1DescText;
        [SerializeField] private Image skill2Icon;
        [SerializeField] private TMP_Text skill2TitleText;
        [SerializeField] private TMP_Text skill2DescText;
        [SerializeField] private TMP_Text rulesFooterText;

        [Header("Skill Icon Sprites")]
        [SerializeField] private Sprite chaserShootSprite;
        [SerializeField] private Sprite chaserSprintSprite;
        [SerializeField] private Sprite runnerSprintSprite;
        [SerializeField] private Sprite runnerDecoySprite;

        [Header("Team Size Selector (1v1 - 4v4)")]
        [SerializeField] private Button teamSizePrevButton;
        [SerializeField] private Button teamSizeNextButton;
        [SerializeField] private TMP_Text teamSizeValueText;
        [SerializeField] private TMP_Text teamSizeSubText;

        [Header("Difficulty Selector")]
        [SerializeField] private Button difficultyPrevButton;
        [SerializeField] private Button difficultyNextButton;
        [SerializeField] private TMP_Text difficultyValueText;
        [SerializeField] private TMP_Text difficultySubText;

        public event Action BackClicked;

        private Team selectedTeam = Team.Chaser;
        private int teamSize = 4;
        private BotDifficulty difficulty = BotDifficulty.Medium;

        private void Awake()
        {
            if (backButton != null) backButton.onClick.AddListener(() => BackClicked?.Invoke());
            if (nextButton != null) nextButton.onClick.AddListener(StartMatch);

            if (chickenTabButton != null) chickenTabButton.onClick.AddListener(() => SelectTeam(Team.Chaser));
            if (humanTabButton != null) humanTabButton.onClick.AddListener(() => SelectTeam(Team.Runner));

            if (teamSizePrevButton != null) teamSizePrevButton.onClick.AddListener(() => StepTeamSize(-1));
            if (teamSizeNextButton != null) teamSizeNextButton.onClick.AddListener(() => StepTeamSize(1));

            if (difficultyPrevButton != null) difficultyPrevButton.onClick.AddListener(() => StepDifficulty(-1));
            if (difficultyNextButton != null) difficultyNextButton.onClick.AddListener(() => StepDifficulty(1));
        }

        private void OnEnable()
        {
            RefreshAll();
        }

        private void OnDestroy()
        {
            if (chickenTabButton != null) chickenTabButton.transform.DOKill();
            if (humanTabButton != null) humanTabButton.transform.DOKill();
        }

        public void Open()
        {
            gameObject.SetActive(true);
            RefreshAll();
        }

        public void Close()
        {
            gameObject.SetActive(false);
        }

        private void SelectTeam(Team team)
        {
            selectedTeam = team;
            RefreshRoleSection();
        }

        private void StepTeamSize(int delta)
        {
            int range = MaxTeamSize - MinTeamSize + 1;
            int offset = ((teamSize - MinTeamSize + delta) % range + range) % range;
            teamSize = MinTeamSize + offset;
            RefreshTeamSizeSection();
        }

        private void StepDifficulty(int delta)
        {
            int count = 3;
            int next = (((int)difficulty + delta) % count + count) % count;
            difficulty = (BotDifficulty)next;
            RefreshDifficultySection();
        }

        private void RefreshAll()
        {
            RefreshRoleSection();
            RefreshTeamSizeSection();
            RefreshDifficultySection();
        }

        private void RefreshRoleSection()
        {
            bool isChicken = selectedTeam == Team.Chaser;

            UpdateTabVisual(chickenTabButton, chickenTabGroup, isChicken);
            UpdateTabVisual(humanTabButton, humanTabGroup, !isChicken);

            if (isChicken)
            {
                if (roleHeaderText != null) roleHeaderText.text = "CHICKEN  •  PHE ĐI SĂN";
                if (roleGoalText != null)
                    roleGoalText.text = "Mục tiêu: Bắn trúng trứng để nhốt toàn bộ phe Người vào lồng trước khi hết giờ!";

                if (skill1Icon != null && chaserShootSprite != null) skill1Icon.sprite = chaserShootSprite;
                if (skill1TitleText != null) skill1TitleText.text = "Bắn Trứng";
                if (skill1DescText != null) skill1DescText.text = "Bắn trứng theo hướng nhìn để bắt giữ Người vào lồng.";

                if (skill2Icon != null && chaserSprintSprite != null) skill2Icon.sprite = chaserSprintSprite;
                if (skill2TitleText != null) skill2TitleText.text = "Tăng Tốc";
                if (skill2DescText != null) skill2DescText.text = "Bứt tốc trong thời gian ngắn để áp sát mục tiêu.";

                if (rulesFooterText != null)
                    rulesFooterText.text = "• 10 giây đầu: Gà đứng tại chỗ quan sát hướng chạy của Người.\n• Điều khiển: Joystick trái để di chuyển, vuốt bên phải để xoay góc nhìn.";
            }
            else
            {
                if (roleHeaderText != null) roleHeaderText.text = "HUMAN  •  PHE CHẠY TRỐN";
                if (roleGoalText != null)
                    roleGoalText.text = "Mục tiêu: Ẩn nấp và chạy trốn khỏi đàn Gà cho đến khi hết thời gian!";

                if (skill1Icon != null && runnerSprintSprite != null) skill1Icon.sprite = runnerSprintSprite;
                if (skill1TitleText != null) skill1TitleText.text = "Tăng Tốc";
                if (skill1DescText != null) skill1DescText.text = "Chạy nhanh tức thì để cắt đuôi Gà khi bị phát hiện.";

                if (skill2Icon != null && runnerDecoySprite != null) skill2Icon.sprite = runnerDecoySprite;
                if (skill2TitleText != null) skill2TitleText.text = "Phân Thân";
                if (skill2DescText != null) skill2DescText.text = "Tạo bản sao đánh lạc hướng Gà về hướng khác.";

                if (rulesFooterText != null)
                    rulesFooterText.text = "• 10 giây đầu: Tranh thủ chạy trước tìm chỗ trốn trước khi Gà xuất phát.\n• Điều khiển: Joystick trái để di chuyển, vuốt bên phải để xoay góc nhìn.";
            }
        }

        private static void UpdateTabVisual(Button button, CanvasGroup group, bool active)
        {
            if (group != null)
            {
                group.alpha = active ? 1f : 0.55f;
            }

            if (button != null)
            {
                button.transform.DOKill();
                button.transform
                    .DOScale(active ? 1.06f : 0.96f, 0.18f)
                    .SetEase(Ease.OutQuad)
                    .SetUpdate(true);
            }
        }

        private void RefreshTeamSizeSection()
        {
            int totalBots = (teamSize * 2) - 1;
            if (teamSizeValueText != null)
            {
                teamSizeValueText.text = teamSize + "v" + teamSize;
            }

            if (teamSizeSubText != null)
            {
                teamSizeSubText.text = "1 Bạn + " + totalBots + " Bot";
            }
        }

        private void RefreshDifficultySection()
        {
            if (difficultyValueText != null)
            {
                switch (difficulty)
                {
                    case BotDifficulty.Easy:
                        difficultyValueText.text = "EASY";
                        break;
                    case BotDifficulty.Medium:
                        difficultyValueText.text = "MED";
                        break;
                    default:
                        difficultyValueText.text = "HARD";
                        break;
                }
            }

            if (difficultySubText != null)
            {
                switch (difficulty)
                {
                    case BotDifficulty.Easy:
                        difficultySubText.text = "FSM AI";
                        break;
                    case BotDifficulty.Medium:
                        difficultySubText.text = "Static BT";
                        break;
                    default:
                        difficultySubText.text = "Adaptive BT";
                        break;
                }
            }
        }

        private void StartMatch()
        {
            MatchSetup.Current = MatchSetupOptions.CreateForPlay(selectedTeam, teamSize, difficulty);
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneNames.Game);
        }
    }
}
