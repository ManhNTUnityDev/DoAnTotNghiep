using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using ChaseGame.Match;

namespace ChaseGame.Infrastructure
{
    /// <summary>
    /// Persistent audio controller (DontDestroyOnLoad) that manages looping background music
    /// and one-shot UI/gameplay SFX, synced live with GameSettings (MusicEnabled / SoundEnabled).
    /// Music waits until Loading finishes (AudioManager.StartMusic) when booting from Loading,
    /// or starts immediately if launched directly in Menu/Game.
    /// Automatically ensures an AudioListener exists in every scene and binds UI click SFX to all UI buttons.
    /// </summary>
    public sealed class AudioManager : MonoBehaviour
    {
        private const string CatalogResourcePath = "AudioCatalog";

        private static AudioManager instance;

        private AudioCatalog catalog;
        private AudioSource musicSource;
        private AudioSource sfxSource;
        private AudioListener fallbackListener;
        private bool musicUnlocked;
        private bool musicPaused;
        private readonly HashSet<int> boundButtonIds = new HashSet<int>();

        public static AudioManager Instance => instance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            EnsureInstance();
        }

        public static AudioManager EnsureInstance()
        {
            if (instance != null)
            {
                return instance;
            }

            var existing = FindFirstObjectByType<AudioManager>();
            if (existing != null)
            {
                instance = existing;
                return instance;
            }

            var go = new GameObject("AudioManager");
            DontDestroyOnLoad(go);
            instance = go.AddComponent<AudioManager>();
            return instance;
        }

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);

            catalog = Resources.Load<AudioCatalog>(CatalogResourcePath);

            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.playOnAwake = false;
            musicSource.loop = true;
            musicSource.spatialBlend = 0f;
            musicSource.ignoreListenerPause = true;

            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
            sfxSource.loop = false;
            sfxSource.spatialBlend = 0f;
            sfxSource.ignoreListenerPause = true;

            fallbackListener = gameObject.AddComponent<AudioListener>();
            fallbackListener.enabled = false;

            if (catalog != null && catalog.BackgroundMusic != null)
            {
                musicSource.clip = catalog.BackgroundMusic;
                musicSource.volume = catalog.MusicVolume;
            }

            if (catalog != null)
            {
                sfxSource.volume = catalog.SfxVolume;
            }

            GameSettings.Changed += ApplySettings;
            SceneManager.sceneLoaded += OnSceneLoaded;

            // If launched directly in Menu or Game (skipping Loading), allow music immediately.
            string activeScene = SceneManager.GetActiveScene().name;
            if (!string.IsNullOrEmpty(activeScene) && activeScene != SceneNames.Loading)
            {
                musicUnlocked = true;
            }

            SyncAudioListener();
            ApplySettings();
        }

        private void Start()
        {
            SyncAudioListener();
            BindButtonsInActiveScene();
        }

        private void OnDestroy()
        {
            if (instance == this)
            {
                GameSettings.Changed -= ApplySettings;
                SceneManager.sceneLoaded -= OnSceneLoaded;
                instance = null;
            }
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.name != SceneNames.Loading)
            {
                musicUnlocked = true;
            }

            boundButtonIds.Clear();
            SyncAudioListener();
            BindButtonsInActiveScene();
            ApplySettings();
            StartCoroutine(BindButtonsNextFrame());
        }

        private IEnumerator BindButtonsNextFrame()
        {
            yield return null;
            SyncAudioListener();
            BindButtonsInActiveScene();
        }

        /// <summary>
        /// Ensures exactly one enabled AudioListener exists in the active scene so audio
        /// always plays in Loading, Menu, and Game without duplicate-listener warnings.
        /// </summary>
        private void SyncAudioListener()
        {
            if (fallbackListener == null) return;

            bool hasOtherEnabledListener = false;
            var listeners = FindObjectsByType<AudioListener>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            foreach (var listener in listeners)
            {
                if (listener != null && listener != fallbackListener && listener.enabled)
                {
                    hasOtherEnabledListener = true;
                    break;
                }
            }

            fallbackListener.enabled = !hasOtherEnabledListener;
        }

        /// <summary>
        /// Unlocks and starts background music (called by LoadingBar right after the loading bar completes).
        /// </summary>
        public static void StartMusic()
        {
            var mgr = EnsureInstance();
            if (mgr == null) return;
            mgr.musicUnlocked = true;
            mgr.SyncAudioListener();
            mgr.ApplySettings();
        }

        /// <summary>
        /// Applies current GameSettings.MusicEnabled and GameSettings.SoundEnabled to audio sources.
        /// </summary>
        public void ApplySettings()
        {
            bool musicOn = GameSettings.MusicEnabled;
            bool soundOn = GameSettings.SoundEnabled;

            if (musicSource != null)
            {
                if (catalog != null)
                {
                    musicSource.volume = catalog.MusicVolume;
                }

                musicSource.mute = !musicOn;

                if (musicUnlocked && musicOn)
                {
                    if (musicPaused)
                    {
                        musicSource.UnPause();
                        musicPaused = false;
                    }
                    else if (musicSource.clip != null && !musicSource.isPlaying)
                    {
                        musicSource.Play();
                    }
                }
                else
                {
                    if (musicSource.isPlaying)
                    {
                        musicSource.Pause();
                        musicPaused = true;
                    }
                }
            }

            if (sfxSource != null)
            {
                if (catalog != null)
                {
                    sfxSource.volume = catalog.SfxVolume;
                }

                sfxSource.mute = !soundOn;
            }
        }

        /// <summary>
        /// Plays the standard UI click sound if Sound is enabled in GameSettings.
        /// </summary>
        public static void PlayUiClick()
        {
            if (!GameSettings.SoundEnabled)
            {
                return;
            }

            var mgr = EnsureInstance();
            if (mgr == null || mgr.catalog == null || mgr.catalog.UiClick == null)
            {
                return;
            }

            mgr.PlayOneShotInternal(mgr.catalog.UiClick, 1f);
        }

        /// <summary>
        /// Plays any one-shot SFX clip if Sound is enabled in GameSettings.
        /// </summary>
        public static void PlaySfx(AudioClip clip, float volumeScale = 1f)
        {
            if (clip == null || !GameSettings.SoundEnabled)
            {
                return;
            }

            var mgr = EnsureInstance();
            if (mgr == null)
            {
                return;
            }

            mgr.PlayOneShotInternal(clip, Mathf.Clamp01(volumeScale));
        }

        private void PlayOneShotInternal(AudioClip clip, float volumeScale)
        {
            if (sfxSource == null || clip == null)
            {
                return;
            }

            sfxSource.mute = false;
            sfxSource.PlayOneShot(clip, volumeScale);
        }

        /// <summary>
        /// Attaches UI click SFX to every standard UI Button in the loaded scene
        /// (including inactive panels such as Settings, Match Setup, Pause, and Result),
        /// while excluding in-game AbilityButtonViews.
        /// </summary>
        public void BindButtonsInActiveScene()
        {
            var buttons = FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (var btn in buttons)
            {
                if (btn == null) continue;

                if (btn.GetComponent<AbilityButtonView>() != null) continue;

                int id = btn.GetInstanceID();
                if (!boundButtonIds.Add(id)) continue;

                btn.onClick.AddListener(PlayUiClick);
            }
        }
    }
}
