using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.XR.Management;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Despair.EditorTools
{
    /// <summary>Comprueba la configuración real del proyecto y lo cuenta tal cual, sin dar nada por supuesto.</summary>
    public static class DespairValidator
    {
        [MenuItem("DESPAIR/3. Validar proyecto")]
        public static void Validate()
        {
            ValidateInternal(true);
        }

        /// <summary>Valida sin ventanas y falla el proceso de CI si hay errores.</summary>
        public static void ValidateForCI()
        {
            int failures = ValidateInternal(false);
            if (failures > 0)
                throw new System.Exception($"La validación de DESPAIR encontró {failures} fallo(s). Revisa la consola.");
        }

        private static int ValidateInternal(bool showDialog)
        {
            var lines = new List<string>();
            int failures = 0;

            void Check(string name, bool ok, string detail = "")
            {
                if (!ok) failures++;
                lines.Add($"{(ok ? "OK   " : "FALLO")} {name}{(string.IsNullOrEmpty(detail) ? "" : " — " + detail)}");
            }

            Check("Nombre del producto = DESPAIR", PlayerSettings.productName == DespairProjectSetup.ProductName, PlayerSettings.productName);
            Check("Plataforma activa = Android", EditorUserBuildSettings.activeBuildTarget == BuildTarget.Android, EditorUserBuildSettings.activeBuildTarget.ToString());
            Check("Identificador de paquete", PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android) == DespairProjectSetup.PackageId, PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android));
            Check("Arquitectura solo ARM64", PlayerSettings.Android.targetArchitectures == AndroidArchitecture.ARM64, PlayerSettings.Android.targetArchitectures.ToString());
            Check("Scripting backend IL2CPP", PlayerSettings.GetScriptingBackend(NamedBuildTarget.Android) == ScriptingImplementation.IL2CPP);
            Check("Min SDK >= 29", PlayerSettings.Android.minSdkVersion >= AndroidSdkVersions.AndroidApiLevel29, PlayerSettings.Android.minSdkVersion.ToString());
            Check("Espacio de color Linear", PlayerSettings.colorSpace == ColorSpace.Linear);
            Check("Salida APK (no AAB)", !EditorUserBuildSettings.buildAppBundle);
            Check("URP asignado como pipeline por defecto", GraphicsSettings.defaultRenderPipeline is UniversalRenderPipelineAsset);

            XRGeneralSettingsPerBuildTarget perTarget;
            EditorBuildSettings.TryGetConfigObject("com.unity.xr.management.loader_settings", out perTarget);
            var manager = perTarget != null ? perTarget.ManagerSettingsForBuildTarget(BuildTargetGroup.Android) : null;
            bool openXr = false;
            if (manager != null)
                foreach (var l in manager.activeLoaders)
                    if (l != null && l.GetType().Name == "OpenXRLoader") openXr = true;
            Check("Loader OpenXR activo para Android", openXr);

            bool sceneInBuild = false;
            foreach (var s in EditorBuildSettings.scenes)
                if (s.enabled && s.path == DespairSceneBuilder.ScenePath) sceneInBuild = true;
            Check("DESPAIR_Main en Build Settings", sceneInBuild);

            var text = string.Join("\n", lines);
            Debug.Log($"[DESPAIR] Validación: {failures} fallo(s)\n{text}");
            if (showDialog)
                EditorUtility.DisplayDialog("DESPAIR — Validación", $"{failures} fallo(s)\n\n{text}", "OK");
            return failures;
        }
    }
}
