using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Despair.EditorTools
{
    /// <summary>Pipeline completo sin interfaz para GitHub Actions.</summary>
    public static class DespairCI
    {
        public static void Build()
        {
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
                throw new Exception("La plataforma activa no es Android. Ejecuta Unity Builder con targetPlatform: Android.");

            Debug.Log("[DESPAIR CI] 1/4 Configurando Android, URP y OpenXR...");
            DespairProjectSetup.RunForCI();

            Debug.Log("[DESPAIR CI] 2/4 Generando escena inicial...");
            DespairSceneBuilder.BuildMainScene();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("[DESPAIR CI] 3/4 Validando configuración...");
            DespairValidator.ValidateForCI();

            Debug.Log("[DESPAIR CI] 4/4 Compilando APK ARM64...");
            var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
            if (scenes.Length == 0)
                throw new Exception("No hay escenas habilitadas en Build Settings.");

            var options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = "Build/Android/DESPAIR.apk",
                target = BuildTarget.Android,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            Debug.Log($"[DESPAIR CI] Resultado: {report.summary.result}; errores: {report.summary.totalErrors}; warnings: {report.summary.totalWarnings}");
            if (report.summary.result != BuildResult.Succeeded)
                throw new Exception("La compilación Android de DESPAIR no terminó correctamente: " + report.summary.result);
        }
    }
}
