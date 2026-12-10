#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using ChaseGame.Infrastructure;

namespace ChaseGame.Editor
{
    /// <summary>
    /// Ensures Assets/Resources/AudioCatalog.asset exists and is wired to Music.ogg and UI_Click.ogg.
    /// Runs automatically after script compilation if the asset is missing, and is also available via menu.
    /// </summary>
    [InitializeOnLoad]
    public static class AudioSetup
    {
        private const string ResourcesFolder = "Assets/Resources";
        private const string CatalogPath = ResourcesFolder + "/AudioCatalog.asset";
        private const string MusicClipPath = "Assets/_Assets/Audio/Music.ogg";
        private const string UiClickClipPath = "Assets/_Assets/Audio/UI_Click.ogg";

        static AudioSetup()
        {
            EditorApplication.delayCall += EnsureCatalogIfMissing;
        }

        private static void EnsureCatalogIfMissing()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            var existing = AssetDatabase.LoadAssetAtPath<AudioCatalog>(CatalogPath);
            if (existing != null && existing.BackgroundMusic != null && existing.UiClick != null)
            {
                return;
            }

            SetupCatalog();
        }

        [MenuItem("Tools/ChaseGame/Setup Audio Catalog")]
        public static void SetupCatalog()
        {
            if (!AssetDatabase.IsValidFolder(ResourcesFolder))
            {
                AssetDatabase.CreateFolder("Assets", "Resources");
            }

            var catalog = AssetDatabase.LoadAssetAtPath<AudioCatalog>(CatalogPath);
            if (catalog == null)
            {
                catalog = ScriptableObject.CreateInstance<AudioCatalog>();
                AssetDatabase.CreateAsset(catalog, CatalogPath);
            }

            var musicClip = AssetDatabase.LoadAssetAtPath<AudioClip>(MusicClipPath);
            var clickClip = AssetDatabase.LoadAssetAtPath<AudioClip>(UiClickClipPath);

            var so = new SerializedObject(catalog);
            if (musicClip != null)
            {
                so.FindProperty("backgroundMusic").objectReferenceValue = musicClip;
            }
            else
            {
                Debug.LogWarning("[AudioSetup] Music clip not found at " + MusicClipPath);
            }

            if (clickClip != null)
            {
                so.FindProperty("uiClick").objectReferenceValue = clickClip;
            }
            else
            {
                Debug.LogWarning("[AudioSetup] UI Click clip not found at " + UiClickClipPath);
            }

            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();

            Debug.Log("[AudioSetup] Wired AudioCatalog at " + CatalogPath);
        }
    }
}
#endif
