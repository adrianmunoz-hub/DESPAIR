using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEditor.XR.OpenXR.Features;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.XR.Management;
using UnityEngine.XR.OpenXR;

namespace Despair.EditorTools
{
    /// <summary>
    /// Configura el proyecto para Android + Meta Quest. Cada paso se ejecuta por separado y
    /// se informa de su resultado: si una API cambia entre versiones, el informe lo dice en
    /// vez de fallar en silencio. Ejecutar siempre "Validar" después.
    /// </summary>
    public static class DespairProjectSetup
    {
        public const string ProductName = "DESPAIR";
        public const string CompanyName = "DESPAIR";
        public const string PackageId = "com.despair.despair";

        private const string ContinueKey = "DESPAIR.ContinueSetupAfterSwitch";
        private const string XrSettingsKey = "com.unity.xr.management.loader_settings";
        private const string OpenXrLoaderType = "UnityEngine.XR.OpenXR.OpenXRLoader";
        private const string MetaQuestFeatureId = "com.unity.openxr.feature.metaquest";
        private const string TouchProfileId = "com.unity.openxr.feature.input.oculustouch";

        [MenuItem("DESPAIR/1. Configurar proyecto (Android + OpenXR + URP)")]
        public static void Run()
        {
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            {
                // El cambio de plataforma recarga scripts; se continúa tras la recarga.
                SessionState.SetBool(ContinueKey, true);
                Debug.Log("[DESPAIR] Cambiando plataforma activa a Android…");
                EditorUserBuildSettings.SwitchActiveBuildTarget(NamedBuildTarget.Android, BuildTarget.Android);
                return;
            }
            RunSteps();
        }

        [InitializeOnLoadMethod]
        private static void ContinueAfterReload()
        {
            if (!SessionState.GetBool(ContinueKey, false)) return;
            SessionState.SetBool(ContinueKey, false);
            EditorApplication.delayCall += () =>
            {
                if (EditorUserBuildSettings.activeBuildTarget == BuildTarget.Android) RunSteps();
            };
        }

        /// <summary>Entry point sin interfaz para Unity -batchmode / GitHub Actions.</summary>
        public static void RunForCI()
        {
            RunSteps(false);
        }

        private static void RunSteps(bool showDialog = true)
        {
            var report = new List<string>();
            Step(report, "Ajustes de jugador / Android", ConfigurePlayer);
            Step(report, "URP (perfil Quest)", ConfigureUrp);
            Step(report, "XR Plug-in Management + OpenXR", ConfigureXr);
            AssetDatabase.SaveAssets();

            var text = string.Join("\n", report);
            Debug.Log("[DESPAIR] Informe de configuración:\n" + text);
            bool failed = report.Exists(line => line.StartsWith("FALLÓ"));
            if (showDialog)
                EditorUtility.DisplayDialog("DESPAIR", "Configuración ejecutada. Revisa el informe en la consola y pasa 'Validar proyecto'.\n\n" + text, "OK");
            if (failed)
                throw new Exception("La configuración de DESPAIR terminó con errores. Revisa el informe anterior.");
        }

        private static void Step(List<string> report, string name, Action action)
        {
            try { action(); report.Add($"OK     {name}"); }
            catch (Exception e) { report.Add($"FALLÓ  {name}: {e.Message}"); Debug.LogException(e); }
        }

        private static void ConfigurePlayer()
        {
            PlayerSettings.productName = ProductName;
            PlayerSettings.companyName = CompanyName;
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, PackageId);
            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;

            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.Android, ManagedStrippingLevel.Medium);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel29;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;

            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.Vulkan, GraphicsDeviceType.OpenGLES3 });

            EditorUserBuildSettings.androidBuildSystem = AndroidBuildSystem.Gradle;
            EditorUserBuildSettings.buildAppBundle = false; // APK, no AAB
        }

        private static void ConfigureUrp()
        {
            const string dir = "Assets/_Despair/Settings";
            DespairEditorUtil.EnsureFolder(dir);

            var rendererPath = dir + "/DESPAIR_URP_Renderer.asset";
            var assetPath = dir + "/DESPAIR_URP_Quest.asset";

            var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(rendererPath);
            if (renderer == null)
            {
                renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
                AssetDatabase.CreateAsset(renderer, rendererPath);
            }

            var asset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(assetPath);
            if (asset == null)
            {
                asset = UniversalRenderPipelineAsset.Create(renderer);
                AssetDatabase.CreateAsset(asset, assetPath);
            }

            // Valores prudentes para hardware móvil. Se ajustarán al medir rendimiento en las gafas.
            asset.msaaSampleCount = 4;
            asset.supportsHDR = false;
            asset.renderScale = 1f;
            asset.shadowDistance = 15f;
            asset.shadowCascadeCount = 1;
            EditorUtility.SetDirty(asset);

            GraphicsSettings.defaultRenderPipeline = asset;
            var current = QualitySettings.GetQualityLevel();
            for (int i = 0; i < QualitySettings.names.Length; i++)
            {
                QualitySettings.SetQualityLevel(i, false);
                QualitySettings.renderPipeline = asset;
            }
            QualitySettings.SetQualityLevel(current, false);
        }

        private static void ConfigureXr()
        {
            const BuildTargetGroup group = BuildTargetGroup.Android;

            XRGeneralSettingsPerBuildTarget perTarget;
            EditorBuildSettings.TryGetConfigObject(XrSettingsKey, out perTarget);
            if (perTarget == null)
            {
                perTarget = ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();
                DespairEditorUtil.EnsureFolder("Assets/XR");
                AssetDatabase.CreateAsset(perTarget, "Assets/XR/XRGeneralSettingsPerBuildTarget.asset");
                EditorBuildSettings.AddConfigObject(XrSettingsKey, perTarget, true);
            }

            if (!perTarget.HasSettingsForBuildTarget(group)) perTarget.CreateDefaultSettingsForBuildTarget(group);
            if (!perTarget.HasManagerSettingsForBuildTarget(group)) perTarget.CreateDefaultManagerSettingsForBuildTarget(group);

            var general = perTarget.SettingsForBuildTarget(group);
            general.InitManagerOnStart = true;
            var manager = perTarget.ManagerSettingsForBuildTarget(group);

            if (!XRPackageMetadataStore.AssignLoader(manager, OpenXrLoaderType, group))
                throw new Exception("No se pudo asignar el loader OpenXR (¿paquete com.unity.xr.openxr instalado?).");

            EditorUtility.SetDirty(perTarget);

            var openXr = OpenXRSettings.GetSettingsForBuildTargetGroup(group);
            if (openXr != null)
            {
                openXr.renderMode = OpenXRSettings.RenderMode.SinglePassInstanced;
                openXr.depthSubmissionMode = OpenXRSettings.DepthSubmissionMode.Depth16Bit;
                EditorUtility.SetDirty(openXr);
            }
            else Debug.LogWarning("[DESPAIR] No se encontraron los OpenXR Settings de Android: ajusta Render Mode a Single Pass Instanced a mano.");

            EnableFeature(group, MetaQuestFeatureId);
            EnableFeature(group, TouchProfileId);
        }

        private static void EnableFeature(BuildTargetGroup group, string id)
        {
            var feature = FeatureHelpers.GetFeatureWithIdForBuildTarget(group, id);
            if (feature == null) throw new Exception($"Feature OpenXR no encontrada: {id}");
            feature.enabled = true;
            EditorUtility.SetDirty(feature);
        }
    }
}
