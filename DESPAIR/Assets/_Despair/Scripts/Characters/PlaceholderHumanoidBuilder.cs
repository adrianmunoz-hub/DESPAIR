using UnityEngine;

namespace Despair.Characters
{
    /// <summary>
    /// Genera un humano provisional con primitivas (cabeza, torso, 2 brazos, 2 piernas,
    /// ~1,75 m). Es solo un sustituto hasta tener modelos reales.
    /// </summary>
    public static class PlaceholderHumanoidBuilder
    {
        public static HumanoidBody Build(Transform parent, Material material = null, float height = 1.75f)
        {
            float s = height / 1.75f;

            var root = new GameObject("PlaceholderHuman");
            root.transform.SetParent(parent, false);

            var head = Part(root.transform, "Head", PrimitiveType.Sphere, new Vector3(0f, 1.64f, 0f) * s, new Vector3(0.22f, 0.25f, 0.23f) * s, material);
            var torso = Part(root.transform, "Torso", PrimitiveType.Cube, new Vector3(0f, 1.22f, 0f) * s, new Vector3(0.38f, 0.56f, 0.20f) * s, material);
            var armL = Part(root.transform, "LeftArm", PrimitiveType.Capsule, new Vector3(-0.26f, 1.20f, 0f) * s, new Vector3(0.09f, 0.32f, 0.09f) * s, material);
            var armR = Part(root.transform, "RightArm", PrimitiveType.Capsule, new Vector3(0.26f, 1.20f, 0f) * s, new Vector3(0.09f, 0.32f, 0.09f) * s, material);
            var legL = Part(root.transform, "LeftLeg", PrimitiveType.Capsule, new Vector3(-0.10f, 0.44f, 0f) * s, new Vector3(0.14f, 0.44f, 0.14f) * s, material);
            var legR = Part(root.transform, "RightLeg", PrimitiveType.Capsule, new Vector3(0.10f, 0.44f, 0f) * s, new Vector3(0.14f, 0.44f, 0.14f) * s, material);

            var body = root.AddComponent<HumanoidBody>();
            body.Assign(head, torso, armL, armR, legL, legR);
            return body;
        }

        private static Transform Part(Transform parent, string name, PrimitiveType type, Vector3 localPos, Vector3 scale, Material material)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = scale;

            // Las piezas son solo visuales: sin colliders.
            var col = go.GetComponent<Collider>();
            if (col != null)
            {
                if (Application.isPlaying) Object.Destroy(col);
                else Object.DestroyImmediate(col);
            }

            if (material != null) go.GetComponent<Renderer>().sharedMaterial = material;
            return go.transform;
        }
    }
}
