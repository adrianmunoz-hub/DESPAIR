
using System.Linq;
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
            var scenes = EditorBuildSettings.scenes;

            bool hasEnabledScene = scenes != null &&
                scenes.Any(scene => scene.enabled);

            if (!hasEnabledScene)
            {
                Debug.Log("[DESPAIR] Generando escena inicial...");

                DespairSceneBuilder.BuildMainScene();

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
            }

            var mainScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(
                DespairSceneBuilder.ScenePath
            );

            if (mainScene == null)
            {
                throw new BuildFailedException(
                    "[DESPAIR] No se ha podido generar DESPAIR_Main.unity"
                );
            }

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(
                    DespairSceneBuilder.ScenePath, true
                )
            };

            Debug.Log("[DESPAIR] Escena preparada correctamente.");
        }
    }
}
