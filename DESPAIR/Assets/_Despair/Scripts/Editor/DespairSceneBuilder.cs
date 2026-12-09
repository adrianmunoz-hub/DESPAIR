using Despair.Characters;
using Despair.XR;
using Unity.XR.CoreUtils;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit;

namespace Despair.EditorTools
{
    /// <summary>
    /// Crea la escena inicial DESPAIR_Main: rig XR, avatar humano provisional,
    /// suelo y ambiente oscuro. Todo provisional y sustituible.
    /// </summary>
    public static class DespairSceneBuilder
    {
        public const string ScenePath = "Assets/_Despair/Scenes/DESPAIR_Main.unity";
        private const string MaterialsDir = "Assets/_Despair/Art/Materials";
        private const string PrefabPath = "Assets/_Despair/Prefabs/Characters/PlaceholderHuman.prefab";

        [MenuItem("DESPAIR/2. Crear escena inicial")]
        public static void BuildMainScene()
        {
            DespairEditorUtil.EnsureFolder("Assets/_Despair/Scenes");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            ConfigureAtmosphere();
            CreateLight();
            CreateGround();
            var rig = CreateXrRig();
            CreatePlayer();

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            Debug.Log("[DESPAIR] Escena creada y añadida a Build Settings: " + ScenePath);
        }

        private static void ConfigureAtmosphere()
        {
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.04f, 0.05f, 0.07f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(0.03f, 0.035f, 0.045f);
            RenderSettings.fogStartDistance = 8f;
            RenderSettings.fogEndDistance = 70f;
        }

        private static void CreateLight()
        {
            var go = new GameObject("Moonlight");
            var light = go.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(0.55f, 0.65f, 0.9f);
            light.intensity = 0.4f;
            light.shadows = LightShadows.Hard;
            go.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        }

        private static void CreateGround()
        {
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground (provisional)";
            ground.transform.localScale = new Vector3(10f, 1f, 10f); // 100 x 100 m
            ground.GetComponent<Renderer>().sharedMaterial = GetMaterial("Ground", new Color(0.12f, 0.12f, 0.13f));
        }

        private static DespairXRRig CreateXrRig()
        {
            var originGo = new GameObject("XR Origin");
            var offset = new GameObject("Camera Offset");
            offset.transform.SetParent(originGo.transform, false);

            // Cámara (cabeza)
            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            camGo.transform.SetParent(offset.transform, false);
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = RenderSettings.fogColor;
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 200f;
            camGo.AddComponent<AudioListener>();
            var headDriver = camGo.AddComponent<TrackedPoseDriver>();
            headDriver.positionInput = new InputActionProperty(Action("HeadPos", "<XRHMD>/centerEyePosition", "Vector3"));
            headDriver.rotationInput = new InputActionProperty(Action("HeadRot", "<XRHMD>/centerEyeRotation", "Quaternion"));
            headDriver.trackingStateInput = new InputActionProperty(Action("HeadState", "<XRHMD>/trackingState", "Integer"));

            // Manos (mandos)
            var left = CreateHand("LeftHand", offset.transform, "LeftHand");
            var right = CreateHand("RightHand", offset.transform, "RightHand");

            var origin = originGo.AddComponent<XROrigin>();
            origin.Origin = originGo;
            origin.CameraFloorOffsetObject = offset;
            origin.Camera = cam;
            origin.RequestedTrackingOriginMode = XROrigin.TrackingOriginMode.Floor;

            // Necesario para las interacciones de XRI que se añadirán en fases posteriores.
            new GameObject("XR Interaction Manager").AddComponent<XRInteractionManager>();

            var rig = originGo.AddComponent<DespairXRRig>();
            rig.Configure(camGo.transform, left, right);
            return rig;
        }

        private static Transform CreateHand(string name, Transform parent, string usage)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var driver = go.AddComponent<TrackedPoseDriver>();
            driver.positionInput = new InputActionProperty(Action(name + "Pos", $"<XRController>{{{usage}}}/devicePosition", "Vector3"));
            driver.rotationInput = new InputActionProperty(Action(name + "Rot", $"<XRController>{{{usage}}}/deviceRotation", "Quaternion"));
            driver.trackingStateInput = new InputActionProperty(Action(name + "State", $"<XRController>{{{usage}}}/trackingState", "Integer"));
            return go.transform;
        }

        private static InputAction Action(string name, string binding, string controlType)
            => new InputAction(name, InputActionType.Value, binding, expectedControlType: controlType);

        private static void CreatePlayer()
        {
            var player = new GameObject("Player");
            var visualRoot = new GameObject("Visual");
            visualRoot.transform.SetParent(player.transform, false);

            var swapper = player.AddComponent<CharacterVisualSwapper>();
            swapper.SetVisualRoot(visualRoot.transform);
            player.AddComponent<PlayerCharacter>();

            var prefab = GetOrCreatePlaceholderPrefab();
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, visualRoot.transform);
            swapper.Adopt(instance);
        }

        private static GameObject GetOrCreatePlaceholderPrefab()
        {
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            if (existing != null) return existing;

            DespairEditorUtil.EnsureFolder("Assets/_Despair/Prefabs/Characters");
            var temp = new GameObject("TempBuild");
            var body = PlaceholderHumanoidBuilder.Build(temp.transform, GetMaterial("Human", new Color(0.55f, 0.5f, 0.45f)));
            var prefab = PrefabUtility.SaveAsPrefabAsset(body.gameObject, PrefabPath);
            Object.DestroyImmediate(temp);
            return prefab;
        }

        private static Material GetMaterial(string name, Color color)
        {
            DespairEditorUtil.EnsureFolder(MaterialsDir);
            var path = $"{MaterialsDir}/DESPAIR_{name}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat != null) return mat;

            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) throw new System.Exception("Shader URP/Lit no encontrado: ¿URP instalado?");
            mat = new Material(shader);
            mat.SetColor("_BaseColor", color);
            AssetDatabase.CreateAsset(mat, path);
            return mat;
        }
    }
}
