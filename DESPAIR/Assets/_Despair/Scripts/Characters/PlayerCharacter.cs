using Despair.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace Despair.Characters
{
    /// <summary>
    /// Avatar del jugador. Solo conoce IPlayerPoseSource (interfaz de Core), nunca el rig XR.
    /// Mantiene el cuerpo bajo la cabeza del jugador (posición horizontal y giro en Y) y
    /// oculta la cabeza propia para que no tape la cámara. No implementa locomoción.
    /// </summary>
    [RequireComponent(typeof(CharacterVisualSwapper))]
    public class PlayerCharacter : MonoBehaviour
    {
        [SerializeField] private bool followHead = true;

        private CharacterVisualSwapper visual;
        private IPlayerPoseSource pose;

        private void Awake()
        {
            visual = GetComponent<CharacterVisualSwapper>();
        }

        private void OnEnable() => visual.VisualChanged += OnVisualChanged;
        private void OnDisable() => visual.VisualChanged -= OnVisualChanged;

        private void Start()
        {
            ServiceLocator.TryGet(out pose);
            if (visual.Body != null) OnVisualChanged(visual.Body);
        }

        private void LateUpdate()
        {
            if (!followHead || pose == null || !pose.IsTracking) return;

            var head = pose.Head;
            var yaw = Quaternion.Euler(0f, head.rotation.eulerAngles.y, 0f);
            transform.SetPositionAndRotation(new Vector3(head.position.x, transform.position.y, head.position.z), yaw);
        }

        private static void OnVisualChanged(HumanoidBody body)
        {
            // Vista en primera persona: la cabeza propia no se dibuja, pero sigue proyectando sombra.
            foreach (var r in body.Head.GetComponentsInChildren<Renderer>(true))
                r.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
        }
    }
}
