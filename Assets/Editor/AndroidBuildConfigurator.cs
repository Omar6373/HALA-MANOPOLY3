#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace HalaManopoly.Editor
{
    /// <summary>
    /// Applies the approved Android baseline whenever the project is opened in the Editor.
    /// Does not change the application identifier or signing credentials.
    /// </summary>
    [InitializeOnLoad]
    internal static class AndroidBuildConfigurator
    {
        static AndroidBuildConfigurator()
        {
            EditorApplication.delayCall += ApplySettings;
        }

        [MenuItem("HALA MANOPOLY/Apply Android Build Settings")]
        private static void ApplySettings()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
                return;

            PlayerSettings.productName = "HALA MANOPOLY";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.SetScriptingBackend(
                BuildTargetGroup.Android,
                ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

            // Keep the package identifier and signing configuration under the owner's control.
            AssetDatabase.SaveAssets();
            Debug.Log("[HALA MANOPOLY] Android baseline applied: IL2CPP, ARM64, Portrait.");
        }
    }
}
#endif
