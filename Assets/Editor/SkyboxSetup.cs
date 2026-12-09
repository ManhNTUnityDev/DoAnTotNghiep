#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace ChaseGame.Editor
{
    /// <summary>
    /// Configures Assets/Skybox/Day.png (2:1 equirectangular panorama) into Assets/Skybox/Skybox.mat
    /// using the Skybox/Panoramic shader, and assigns it to Assets/Scenes/Game.unity.
    /// </summary>
    public static class SkyboxSetup
    {
        private const string TexturePath = "Assets/Skybox/Day.png";
        private const string MaterialPath = "Assets/Skybox/Skybox.mat";
        private const string GameScenePath = "Assets/Scenes/Game.unity";

        [MenuItem("Tools/ChaseGame/Setup Day Skybox (Game Scene)")]
        public static void Run()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("[SkyboxSetup] Exit Play mode first.");
                return;
            }

            // 1. Configure Day.png texture importer for seamless 360° panoramic skybox
            var importer = AssetImporter.GetAtPath(TexturePath) as TextureImporter;
            if (importer == null)
            {
                Debug.LogError("[SkyboxSetup] Could not find texture at " + TexturePath);
                return;
            }

            importer.textureType = TextureImporterType.Default;
            importer.textureShape = TextureImporterShape.Texture2D;
            importer.sRGBTexture = true;
            importer.mipmapEnabled = false;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.wrapModeU = TextureWrapMode.Repeat;
            importer.wrapModeV = TextureWrapMode.Clamp;
            importer.maxTextureSize = 2048;
            importer.SaveAndReimport();

            var dayTex = AssetDatabase.LoadAssetAtPath<Texture2D>(TexturePath);
            if (dayTex == null)
            {
                Debug.LogError("[SkyboxSetup] Failed to load Texture2D at " + TexturePath);
                return;
            }

            // 2. Configure Skybox.mat with Skybox/Panoramic shader
            Shader panoramicShader = Shader.Find("Skybox/Panoramic");
            if (panoramicShader == null)
            {
                Debug.LogError("[SkyboxSetup] Shader 'Skybox/Panoramic' not found.");
                return;
            }

            var skyboxMat = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (skyboxMat == null)
            {
                skyboxMat = new Material(panoramicShader);
                AssetDatabase.CreateAsset(skyboxMat, MaterialPath);
            }
            else
            {
                skyboxMat.shader = panoramicShader;
            }

            skyboxMat.SetTexture("_MainTex", dayTex);
            skyboxMat.SetColor("_Tint", new Color(0.5f, 0.5f, 0.5f, 1f)); // neutral tint for Unity Skybox shaders
            skyboxMat.SetFloat("_Exposure", 1.0f);
            skyboxMat.SetFloat("_Rotation", 0f);
            skyboxMat.SetFloat("_Mapping", 1f);   // 1 = Latitude Longitude Layout (Equirectangular 2:1)
            skyboxMat.SetFloat("_ImageType", 0f); // 0 = 360 Degrees
            EditorUtility.SetDirty(skyboxMat);
            AssetDatabase.SaveAssets();

            // 3. Assign to Game.unity RenderSettings and ensure Main Camera clears to Skybox
            var scene = EditorSceneManager.OpenScene(GameScenePath, OpenSceneMode.Single);
            RenderSettings.skybox = skyboxMat;

            foreach (var cam in Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (cam != null && cam.CompareTag("MainCamera"))
                {
                    cam.clearFlags = CameraClearFlags.Skybox;
                    EditorUtility.SetDirty(cam);
                }
            }

            DynamicGI.UpdateEnvironment();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);

            Debug.Log("[SkyboxSetup] Applied Skybox/Panoramic (Day.png) to " + GameScenePath);
        }
    }
}
#endif
