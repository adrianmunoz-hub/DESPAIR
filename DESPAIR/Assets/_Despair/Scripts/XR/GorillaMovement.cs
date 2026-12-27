using Despair.Core;
using UnityEngine;

namespace Despair.XR
{
    /// <summary>
    /// Locomoción física de brazos: al apoyar una mano contra una superficie,
    /// el desplazamiento de esa mano impulsa el cuerpo en sentido contrario.
    /// No usa joystick ni teletransporte.
    /// </summary>
    [RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
    public sealed class GorillaMovement : MonoBehaviour
    {
        [Header("Locomoción")]
        [SerializeField, Min(0.03f)] private float handRadius = 0.09f;
        [SerializeField, Min(0f)] private float pushMultiplier = 1.12f;
        [SerializeField, Min(0.1f)] private float maxSpeed = 7.5f;
        [SerializeField] private LayerMask movementLayers = ~0;
        [SerializeField, Min(0f)] private float releaseDamping = 0.15f;

        private Rigidbody body;
        private IPlayerPoseSource poseSource;
        private Vector3 previousLeft;
        private Vector3 previousRight;
        private bool initialized;

        public Vector3 Velocity => body != null ? body.velocity : Vector3.zero;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.useGravity = true;
            body.constraints = RigidbodyConstraints.FreezeRotation;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

            var capsule = GetComponent<CapsuleCollider>();
            capsule.direction = 1;
            capsule.height = 1.45f;
            capsule.radius = 0.24f;
            capsule.center = new Vector3(0f, 0.88f, 0f);
        }

        private void Start()
        {
            ServiceLocator.TryGet(out poseSource);
            if (poseSource == null || !poseSource.IsTracking) return;

            previousLeft = poseSource.LeftHand.position;
            previousRight = poseSource.RightHand.position;
            initialized = true;
        }

        private void FixedUpdate()
        {
            if (poseSource == null || !poseSource.IsTracking) return;

            Vector3 left = poseSource.LeftHand.position;
            Vector3 right = poseSource.RightHand.position;

            if (!initialized)
            {
                previousLeft = left;
                previousRight = right;
                initialized = true;
                return;
            }

            Vector3 push = Vector3.zero;
            push += GetHandPush(left, previousLeft);
            push += GetHandPush(right, previousRight);

            previousLeft = left;
            previousRight = right;

            if (push.sqrMagnitude > 0.000001f)
            {
                Vector3 desiredVelocity = push * (pushMultiplier / Time.fixedDeltaTime);
                body.velocity = Vector3.ClampMagnitude(body.velocity + desiredVelocity, maxSpeed);
            }
            else if (releaseDamping > 0f)
            {
                Vector3 horizontal = new Vector3(body.velocity.x, 0f, body.velocity.z);
                body.velocity -= horizontal * Mathf.Clamp01(releaseDamping * Time.fixedDeltaTime);
            }
        }

        private Vector3 GetHandPush(Vector3 current, Vector3 previous)
        {
            if (!Physics.CheckSphere(current, handRadius, movementLayers, QueryTriggerInteraction.Ignore))
                return Vector3.zero;

            Vector3 displacement = previous - current;
            // Evita impulsos extremos por saltos de tracking.
            return Vector3.ClampMagnitude(displacement, 0.22f);
        }

        private void OnDrawGizmosSelected()
        {
            if (!Application.isPlaying || poseSource == null) return;
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(poseSource.LeftHand.position, handRadius);
            Gizmos.DrawWireSphere(poseSource.RightHand.position, handRadius);
        }
    }
}