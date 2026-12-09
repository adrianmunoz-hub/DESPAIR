using System;
using UnityEngine;

namespace Despair.Characters
{
    /// <summary>
    /// Mantiene el modelo 3D de un personaje bajo un nodo propio. Cambiar de
    /// modelo no afecta a la lógica (PlayerCharacter, etc.): solo se exige que
    /// el nuevo prefab tenga un HumanoidBody completo.
    /// </summary>
    public class CharacterVisualSwapper : MonoBehaviour, ICharacterVisual
    {
        [SerializeField] private Transform visualRoot;

        private GameObject current;

        public event Action<HumanoidBody> VisualChanged;

        public Transform VisualRoot => visualRoot != null ? visualRoot : transform;
        public HumanoidBody Body { get; private set; }

        private void Awake()
        {
            // Si la escena ya trae un modelo colocado, lo adopta.
            if (Body == null)
            {
                var existing = VisualRoot.GetComponentInChildren<HumanoidBody>(true);
                if (existing != null) Adopt(existing.gameObject);
            }
        }

        public void SetVisualRoot(Transform root) => visualRoot = root;

        /// <summary>Registra una instancia ya colocada bajo VisualRoot.</summary>
        public bool Adopt(GameObject instance)
        {
            var body = instance.GetComponentInChildren<HumanoidBody>(true);
            string missing = "HumanoidBody";
            if (body == null || !body.IsComplete(out missing))
            {
                Debug.LogError($"[DESPAIR] Modelo rechazado: HumanoidBody ausente o incompleto. Falta: {missing}", instance);
                return false;
            }
            current = instance;
            Body = body;
            VisualChanged?.Invoke(body);
            return true;
        }

        public bool Swap(GameObject modelPrefab)
        {
            if (modelPrefab == null) return false;

            var instance = Instantiate(modelPrefab, VisualRoot);
            instance.transform.localPosition = Vector3.zero;
            instance.transform.localRotation = Quaternion.identity;

            var body = instance.GetComponentInChildren<HumanoidBody>(true);
            string missing = "HumanoidBody";
            if (body == null || !body.IsComplete(out missing))
            {
                Debug.LogError($"[DESPAIR] Modelo rechazado (se conserva el anterior). Falta: {missing}", modelPrefab);
                Destroy(instance);
                return false;
            }

            if (current != null) Destroy(current);
            current = instance;
            Body = body;
            VisualChanged?.Invoke(body);
            return true;
        }
    }
}
