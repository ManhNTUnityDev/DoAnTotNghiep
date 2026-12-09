using System;
using UnityEngine;

namespace ChaseGame.Infrastructure
{
    public enum GameLanguage
    {
        English = 0,
        Vietnamese = 1,
    }

    public enum FpsLimitOption
    {
        Fps30 = 0,
        Fps60 = 1,
        Unlimited = 2,
    }

    /// <summary>
    /// Persistent player settings backed by PlayerPrefs.
    /// Audio flags and language are stored and broadcast for future audio/localization hookup;
    /// FPS limit is applied immediately via Application.targetFrameRate.
    /// </summary>
    public static class GameSettings
    {
        private const string MusicKey = "ChaseGame.Settings.Music";
        private const string SoundKey = "ChaseGame.Settings.Sound";
        private const string LanguageKey = "ChaseGame.Settings.Language";
        private const string FpsLimitKey = "ChaseGame.Settings.FpsLimit";

        public static event Action Changed;

        public static bool MusicEnabled
        {
            get => PlayerPrefs.GetInt(MusicKey, 1) != 0;
            set
            {
                PlayerPrefs.SetInt(MusicKey, value ? 1 : 0);
                PlayerPrefs.Save();
                Changed?.Invoke();
            }
        }

        public static bool SoundEnabled
        {
            get => PlayerPrefs.GetInt(SoundKey, 1) != 0;
            set
            {
                PlayerPrefs.SetInt(SoundKey, value ? 1 : 0);
                PlayerPrefs.Save();
                Changed?.Invoke();
            }
        }

        public static GameLanguage Language
        {
            get => (GameLanguage)Mathf.Clamp(PlayerPrefs.GetInt(LanguageKey, 0), 0, 1);
            set
            {
                PlayerPrefs.SetInt(LanguageKey, (int)value);
                PlayerPrefs.Save();
                Changed?.Invoke();
            }
        }

        public static FpsLimitOption FpsLimit
        {
            get => (FpsLimitOption)Mathf.Clamp(PlayerPrefs.GetInt(FpsLimitKey, (int)FpsLimitOption.Fps60), 0, 2);
            set
            {
                PlayerPrefs.SetInt(FpsLimitKey, (int)value);
                PlayerPrefs.Save();
                ApplyFpsLimit(value);
                Changed?.Invoke();
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void ApplyOnBoot()
        {
            ApplyFpsLimit(FpsLimit);
        }

        public static void ApplyFpsLimit(FpsLimitOption option)
        {
            QualitySettings.vSyncCount = 0;
            switch (option)
            {
                case FpsLimitOption.Fps30:
                    Application.targetFrameRate = 30;
                    break;
                case FpsLimitOption.Fps60:
                    Application.targetFrameRate = 60;
                    break;
                default:
                    Application.targetFrameRate = -1;
                    break;
            }
        }

        public static string FormatFpsLabel(FpsLimitOption option)
        {
            switch (option)
            {
                case FpsLimitOption.Fps30: return "30";
                case FpsLimitOption.Fps60: return "60";
                default: return "MAX";
            }
        }

        public static string FormatLanguageLabel(GameLanguage lang)
        {
            return lang == GameLanguage.Vietnamese ? "Tiếng Việt" : "English";
        }
    }
}
