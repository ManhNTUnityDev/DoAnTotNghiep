using UnityEngine;

namespace ChaseGame.Infrastructure
{
    /// <summary>
    /// Central registry of game audio clips and default volumes.
    /// Loaded from Resources/AudioCatalog at boot by AudioManager.
    /// </summary>
    [CreateAssetMenu(menuName = "ChaseGame/Audio Catalog", fileName = "AudioCatalog")]
    public sealed class AudioCatalog : ScriptableObject
    {
        [Header("Background Music")]
        [SerializeField] private AudioClip backgroundMusic;
        [Range(0f, 1f)]
        [SerializeField] private float musicVolume = 0.45f;

        [Header("UI SFX")]
        [SerializeField] private AudioClip uiClick;
        [Range(0f, 1f)]
        [SerializeField] private float sfxVolume = 0.85f;

        public AudioClip BackgroundMusic => backgroundMusic;
        public float MusicVolume => musicVolume;
        public AudioClip UiClick => uiClick;
        public float SfxVolume => sfxVolume;
    }
}
