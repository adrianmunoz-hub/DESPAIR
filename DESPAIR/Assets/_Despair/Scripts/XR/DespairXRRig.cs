using Despair.Core;
using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Management;

namespace Despair.XR
{
    /// <summary>
    /// Expone la cabeza y las manos del rig XR como IPlayerPoseSource y registra el
    /// servicio. Es el único punto del juego que conoce el rig; el resto usa la interfaz.
    /// </summary>
    public class DespairXRRig : MonoBehaviour, IPlayerPoseSource
    {
        [SerializeField] private Transform head;
        [SerializeField] private Transform leftHand;
        [SerializeField] private Transform rightHand;

        public void Configure(Transform head, Transform leftHand, Transform rightHand)
        {
            this.head = head;
            this.leftHand = leftHand;
            this.rightHand = rightHand;
        }

        public bool IsTracking => InputDevices.GetDeviceAtXRNode(XRNode.Head).isValid;
        public Pose Head => new Pose(head.position, head.rotation);
        public Pose LeftHand => new Pose(leftHand.position, leftHand.rotation);
        public Pose RightHand => new Pose(rightHand.position, rightHand.rotation);

        private void OnEnable() => ServiceLocator.Register<IPlayerPoseSource>(this);
        private void OnDisable() => ServiceLocator.Unregister<IPlayerPoseSource>(this);

        private void Start()
        {
            // Diagnóstico para comprobar en las gafas que OpenXR arrancó de verdad.
            var manager = XRGeneralSettings.Instance != null ? XRGeneralSettings.Instance.Manager : null;
            var loader = manager != null ? manager.activeLoader : null;
            Debug.Log(loader != null
                ? $"[DESPAIR] XR activo. Loader: {loader.name}"
                : "[DESPAIR] ATENCIÓN: no hay loader XR activo (¿OpenXR sin configurar o ejecutando fuera de las gafas?)");
        }
    }
}
