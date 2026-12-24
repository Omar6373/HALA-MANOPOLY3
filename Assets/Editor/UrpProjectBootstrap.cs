#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace HalaManopoly.Editor
{
    /// <summary>
    /// Creates and activates the project's baseline URP assets on first Editor import.
    /// The generated assets are saved into Assets/Settings and become normal versioned assets.
    /// </summary>
    [InitializeOnLoad]
    internal static class UrpProjectBootstrap
    {
        private const string SettingsFolder = "Assets/Settings";
        private const string RendererPath = SettingsFolder + "/HM_UniversalRenderer.asset";
        private const string PipelinePath = SettingsFolder + "/HM_URP_Mobile.asset";

        static UrpProjectBootstrap()
        {
            EditorApplication.delayCall += EnsureUrpAssets;
        }

        private static void EnsureUrpAssets()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
                return;

            if (!AssetDatabase.IsValidFolder(SettingsFolder))
                AssetDatabase.CreateFolder("Assets", "Settings");

            var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(RendererPath);
            if (renderer == null)
            {
                renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
                AssetDatabase.CreateAsset(renderer, RendererPath);
            }

            var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PipelinePath);
            if (pipeline == null)
            {
                pipeline = UniversalRenderPipelineAsset.Create(renderer);
                AssetDatabase.CreateAsset(pipeline, PipelinePath);
            }

            GraphicsSettings.defaultRenderPipeline = pipeline;
            EditorUtility.SetDirty(renderer);
            EditorUtility.SetDirty(pipeline);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
    }
}
#endif
