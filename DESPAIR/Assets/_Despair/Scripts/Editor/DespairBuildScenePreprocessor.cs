
using System;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Despair.EditorTools
{
    public class DespairBuildScenePreprocessor : IPreprocessBuildWithReport
    {
        public int callbackOrder => -1000;

        public void OnPreprocessBuild(BuildReport report)
        {
            if (EditorBuildSettings.scenes == null ||
                EditorBuildSettings.scenes.Length == 0)
            {
                Debug.Log("[DESPAIR] No hay escenas. Generando escena inicial...");

                DespairSceneBuilder.BuildMainScene();

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
            }

            bool foundScene = false;

            foreach (var scene in EditorBuildSettings.scenes)
            {
                if (scene.enabled)
                {
                    foundScene = true;
                    break;
                }
            }

            if (!foundScene)
            {
                throw new BuildFailedException(
                    "[DESPAIR] No se pudo generar una escena válida."
                );
            }

            Debug.Log("[DESPAIR] Comprobación de escenas completada.");
        }
    }
}
