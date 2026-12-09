using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace ChaseGame.Menu
{
    /// <summary>
    /// Home / Lobby screen controller in Menu.unity.
    /// Routes between Home, SettingsPanelView, and MatchSetupView.
    /// </summary>
    public sealed class MainMenuView : MonoBehaviour
    {
        [Header("Home Panel")]
        [SerializeField] private GameObject homePanel;
        [SerializeField] private RectTransform logoTransform;
        [SerializeField] private Button playButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button quitButton;

        [Header("Sub-Panels")]
        [SerializeField] private MatchSetupView matchSetupView;
        [SerializeField] private SettingsPanelView settingsPanel;

        private void Awake()
        {
            if (playButton != null) playButton.onClick.AddListener(OpenMatchSetup);
            if (settingsButton != null) settingsButton.onClick.AddListener(OpenSettings);
            if (quitButton != null) quitButton.onClick.AddListener(Quit);

            if (matchSetupView != null)
            {
                matchSetupView.BackClicked += ShowHome;
                matchSetupView.Close();
            }

            if (settingsPanel != null)
            {
                settingsPanel.Closed += ShowHome;
                settingsPanel.gameObject.SetActive(false);
            }

            ShowHome();
        }

        private void Start()
        {
            Time.timeScale = 1f;
            StartIdleAnimations();
        }

        private void OnDestroy()
        {
            if (logoTransform != null) logoTransform.DOKill();
            if (playButton != null) playButton.transform.DOKill();
        }

        private void StartIdleAnimations()
        {
            if (logoTransform != null)
            {
                logoTransform.localScale = Vector3.one;
                logoTransform
                    .DOScale(1.04f, 1.1f)
                    .SetEase(Ease.InOutSine)
                    .SetLoops(-1, LoopType.Yoyo)
                    .SetUpdate(true);
            }

            if (playButton != null)
            {
                playButton.transform.localScale = Vector3.one;
                playButton.transform
                    .DOScale(1.04f, 0.85f)
                    .SetEase(Ease.InOutSine)
                    .SetLoops(-1, LoopType.Yoyo)
                    .SetUpdate(true);
            }
        }

        public void ShowHome()
        {
            if (homePanel != null) homePanel.SetActive(true);
            if (matchSetupView != null) matchSetupView.Close();
            if (settingsPanel != null) settingsPanel.gameObject.SetActive(false);
        }

        public void OpenMatchSetup()
        {
            if (homePanel != null) homePanel.SetActive(false);
            if (settingsPanel != null) settingsPanel.gameObject.SetActive(false);
            if (matchSetupView != null) matchSetupView.Open();
        }

        public void OpenSettings()
        {
            if (settingsPanel != null) settingsPanel.Open();
        }

        private static void Quit()
        {
#if UNITY_EDITOR
            EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
