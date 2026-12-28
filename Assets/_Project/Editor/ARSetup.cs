using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.XR.ARCore;
using UnityEditor.XR.ARSubsystems;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.XR.Management;

namespace CircuitBound.EditorTools
{
    // Menu: CircuitBound > Set Up AR. Changes the project settings that AR needs.
    // It is safe to run more than once.
    public static class ARSetup
    {
        private const string CardFolder = "Assets/_Project/Art/ARCards";
        private const string LibraryName = "/ARCards.asset";
        private const string SceneFolder = "Assets/_Project/Scenes/";
        private const string RendererPath = "Assets/Settings/Mobile_Renderer.asset";

        // PC Assembly, File Sharing and Network Simulation each have their own cards.
        private static readonly string[] CardFolders = { CardFolder, CardFolder + "/FileSharing", CardFolder + "/NetworkSim" };
        private static readonly string[] SceneNames = { "PCAssemblyAR", "FileSharingAR", "NetworkSimAR" };

        private const string LoaderName = "UnityEngine.XR.ARCore.ARCoreLoader";

        [MenuItem("CircuitBound/Set Up AR")]
        public static void Run()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                EditorUtility.DisplayDialog("Set Up AR", "Stop Play mode first, then click Set Up AR again.", "OK");
                return;
            }

            try
            {
                TurnOnARCore();
                MakeARCoreOptional();
                UseOpenGLFirst();
                AddCameraBackground();
                int cards = CardFolders.Sum(FillCardLibrary);
                foreach (string scene in SceneNames) AddScene(SceneFolder + scene + ".unity");
                AssetDatabase.SaveAssets();
                EditorUtility.DisplayDialog("Set Up AR", "AR is ready. " + cards + " AR cards were added.", "OK");
            }
            catch (System.Exception error)
            {
                Debug.LogException(error);
                EditorUtility.DisplayDialog("Set Up AR", "AR setup did not finish:\n\n" + error.Message, "OK");
            }
        }

        // Project Settings > XR Plug-in Management > Android > Google ARCore
        private static void TurnOnARCore()
        {
            const BuildTargetGroup android = BuildTargetGroup.Android;
            XRGeneralSettingsPerBuildTarget settings = GetXRSettings();
            if (!settings.HasManagerSettingsForBuildTarget(android)) settings.CreateDefaultManagerSettingsForBuildTarget(android);

            XRManagerSettings manager = settings.ManagerSettingsForBuildTarget(android);
            if (!XRPackageMetadataStore.IsLoaderAssigned(LoaderName, android)
                && !XRPackageMetadataStore.AssignLoader(manager, LoaderName, android))
            {
                throw new System.InvalidOperationException("Google ARCore could not be turned on for Android.");
            }
            EditorUtility.SetDirty(manager);
            EditorUtility.SetDirty(settings);
        }

        private static XRGeneralSettingsPerBuildTarget GetXRSettings()
        {
            if (EditorBuildSettings.TryGetConfigObject(XRGeneralSettings.settingsKey, out XRGeneralSettingsPerBuildTarget settings)
                && settings != null)
            {
                return settings;
            }

            settings = FindAsset<XRGeneralSettingsPerBuildTarget>();
            if (settings == null)
            {
                Directory.CreateDirectory("Assets/XR");
                AssetDatabase.Refresh();
                settings = ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();
                AssetDatabase.CreateAsset(settings, "Assets/XR/XRGeneralSettingsPerBuildTarget.asset");
            }
            EditorBuildSettings.AddConfigObject(XRGeneralSettings.settingsKey, settings, true);
            return settings;
        }

        // Optional lets the app install on phones without ARCore. Those phones use the 3D lesson.
        private static void MakeARCoreOptional()
        {
            ARCoreSettings settings = ARCoreSettings.currentSettings;
            if (settings == null) settings = FindAsset<ARCoreSettings>();
            if (settings == null)
            {
                Directory.CreateDirectory("Assets/XR/Settings");
                AssetDatabase.Refresh();
                settings = ScriptableObject.CreateInstance<ARCoreSettings>();
                AssetDatabase.CreateAsset(settings, "Assets/XR/Settings/ARCoreSettings.asset");
            }
            settings.requirement = ARCoreSettings.Requirement.Optional;
            settings.depth = ARCoreSettings.Requirement.Optional;
            EditorUtility.SetDirty(settings);
            ARCoreSettings.currentSettings = settings;
        }

        // With Vulkan, ARCore needs Android 10 or later. OpenGL ES 3 works on older phones too.
        private static void UseOpenGLFirst()
        {
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.OpenGLES3, GraphicsDeviceType.Vulkan });
        }

        // Draws the camera picture behind the 3D models.
        private static void AddCameraBackground()
        {
            ScriptableRendererData data = AssetDatabase.LoadAssetAtPath<ScriptableRendererData>(RendererPath);
            if (data == null) throw new FileNotFoundException("Missing " + RendererPath);
            if (data.rendererFeatures.Any(item => item is ARBackgroundRendererFeature)) return;

            ARBackgroundRendererFeature feature = ScriptableObject.CreateInstance<ARBackgroundRendererFeature>();
            feature.name = nameof(ARBackgroundRendererFeature);
            AssetDatabase.AddObjectToAsset(feature, data);
            AssetDatabase.TryGetGUIDAndLocalFileIdentifier(feature, out string _, out long id);

            SerializedObject renderer = new SerializedObject(data);
            SerializedProperty features = renderer.FindProperty("m_RendererFeatures");
            SerializedProperty map = renderer.FindProperty("m_RendererFeatureMap");
            features.arraySize++;
            features.GetArrayElementAtIndex(features.arraySize - 1).objectReferenceValue = feature;
            map.arraySize++;
            map.GetArrayElementAtIndex(map.arraySize - 1).longValue = id;
            renderer.ApplyModifiedProperties();
            EditorUtility.SetDirty(data);
        }

        // Tells ARCore which pictures to look for. Each card is named after its picture file.
        private static int FillCardLibrary(string folder)
        {
            XRReferenceImageLibrary library = AssetDatabase.LoadAssetAtPath<XRReferenceImageLibrary>(folder + LibraryName);
            if (library == null) throw new FileNotFoundException("Missing " + folder + LibraryName);

            string[] cards = Directory.GetFiles(folder, "*.png").Select(path => path.Replace('\\', '/')).OrderBy(path => path).ToArray();
            while (library.count > 0) library.RemoveAt(library.count - 1);
            foreach (string path in cards)
            {
                int index = library.count;
                library.Add();
                library.SetTexture(index, AssetDatabase.LoadAssetAtPath<Texture2D>(path), false);
                library.SetName(index, Path.GetFileNameWithoutExtension(path));
                // No fixed size, so a card works printed in any size or shown on a screen.
                library.SetSpecifySize(index, false);
            }
            EditorUtility.SetDirty(library);
            return cards.Length;
        }

        private static void AddScene(string path)
        {
            List<EditorBuildSettingsScene> scenes = EditorBuildSettings.scenes.ToList();
            if (scenes.Any(scene => scene.path == path)) return;
            scenes.Add(new EditorBuildSettingsScene(path, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        private static T FindAsset<T>() where T : Object
        {
            string guid = AssetDatabase.FindAssets("t:" + typeof(T).Name).FirstOrDefault();
            return guid == null ? null : AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid));
        }
    }
}
