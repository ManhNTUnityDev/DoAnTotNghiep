using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using ChaseGame.Infrastructure;

namespace ChaseGame.Menu
{
    /// <summary>
    /// Reusable Settings overlay (Music, Sound, Language, FPS Limit).
    /// Backed by GameSettings (PlayerPrefs); FPS Limit takes effect immediately.
    /// </summary>
    public sealed class SettingsPanelView : MonoBehaviour
    {
        [Header("Navigation")]
        [SerializeField] private Button backButton;

        [Header("Decorative Gears")]
        [SerializeField] private RectTransform gearLarge;
        [SerializeField] private RectTransform gearSmall;
        [SerializeField] private float gearSpeedDegPerSec = 24f;

        [Header("SFX Rows")]
        [SerializeField] private Button musicPrevButton;
        [SerializeField] private Button musicNextButton;
        [SerializeField] private TMP_Text musicValueText;

        [SerializeField] private Button soundPrevButton;
        [SerializeField] private Button soundNextButton;
        [SerializeField] private TMP_Text soundValueText;

        [Header("VFX Rows")]
        [SerializeField] private Button languagePrevButton;
        [SerializeField] private Button languageNextButton;
        [SerializeField] private TMP_Text languageValueText;

        [SerializeField] private Button fpsPrevButton;
        [SerializeField] private Button fpsNextButton;
        [SerializeField] private TMP_Text fpsValueText;

        public event Action Closed;

        private void Awake()
        {
            if (backButton != null) backButton.onClick.AddListener(Close);

            if (musicPrevButton != null) musicPrevButton.onClick.AddListener(ToggleMusic);
            if (musicNextButton != null) musicNextButton.onClick.AddListener(ToggleMusic);

            if (soundPrevButton != null) soundPrevButton.onClick.AddListener(ToggleSound);
            if (soundNextButton != null) soundNextButton.onClick.AddListener(ToggleSound);

            if (languagePrevButton != null) languagePrevButton.onClick.AddListener(() => StepLanguage(-1));
            if (languageNextButton != null) languageNextButton.onClick.AddListener(() => StepLanguage(1));

            if (fpsPrevButton != null) fpsPrevButton.onClick.AddListener(() => StepFps(-1));
            if (fpsNextButton != null) fpsNextButton.onClick.AddListener(() => StepFps(1));
        }

        private void OnEnable()
        {
            Refresh();
        }

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;
            if (gearLarge != null)
            {
                gearLarge.Rotate(0f, 0f, -gearSpeedDegPerSec * dt);
            }

            if (gearSmall != null)
            {
                gearSmall.Rotate(0f, 0f, gearSpeedDegPerSec * 1.4f * dt);
            }
        }

        public void Open()
        {
            gameObject.SetActive(true);
            Refresh();
        }

        public void Close()
        {
            gameObject.SetActive(false);
            Closed?.Invoke();
        }

        public void Refresh()
        {
            if (musicValueText != null)
            {
                musicValueText.text = GameSettings.MusicEnabled ? "ON" : "OFF";
            }

            if (soundValueText != null)
            {
                soundValueText.text = GameSettings.SoundEnabled ? "ON" : "OFF";
            }

            if (languageValueText != null)
            {
                languageValueText.text = GameSettings.FormatLanguageLabel(GameSettings.Language);
            }

            if (fpsValueText != null)
            {
                fpsValueText.text = GameSettings.FormatFpsLabel(GameSettings.FpsLimit);
            }
        }

        private void ToggleMusic()
        {
            GameSettings.MusicEnabled = !GameSettings.MusicEnabled;
            Refresh();
        }

        private void ToggleSound()
        {
            GameSettings.SoundEnabled = !GameSettings.SoundEnabled;
            Refresh();
        }

        private void StepLanguage(int delta)
        {
            int count = 2;
            int next = (((int)GameSettings.Language + delta) % count + count) % count;
            GameSettings.Language = (GameLanguage)next;
            Refresh();
        }

        private void StepFps(int delta)
        {
            int count = 3;
            int next = (((int)GameSettings.FpsLimit + delta) % count + count) % count;
            GameSettings.FpsLimit = (FpsLimitOption)next;
            Refresh();
        }
    }
}
