using UnityEngine;

namespace Despair.Characters
{
    /// <summary>
    /// Contrato anatómico de todo personaje humano de DESPAIR: cabeza, torso,
    /// dos brazos y dos piernas. Cualquier modelo 3D que sustituya al provisional
    /// debe exponer estas seis referencias para ser aceptado.
    /// </summary>
    public class HumanoidBody : MonoBehaviour
    {
        [SerializeField] private Transform head;
        [SerializeField] private Transform torso;
        [SerializeField] private Transform leftArm;
        [SerializeField] private Transform rightArm;
        [SerializeField] private Transform leftLeg;
        [SerializeField] private Transform rightLeg;

        public Transform Head => head;
        public Transform Torso => torso;
        public Transform LeftArm => leftArm;
        public Transform RightArm => rightArm;
        public Transform LeftLeg => leftLeg;
        public Transform RightLeg => rightLeg;

        public void Assign(Transform head, Transform torso, Transform leftArm, Transform rightArm,
                           Transform leftLeg, Transform rightLeg)
        {
            this.head = head;
            this.torso = torso;
            this.leftArm = leftArm;
            this.rightArm = rightArm;
            this.leftLeg = leftLeg;
            this.rightLeg = rightLeg;
        }

        public bool IsComplete(out string missing)
        {
            missing = string.Empty;
            if (head == null) missing += "head ";
            if (torso == null) missing += "torso ";
            if (leftArm == null) missing += "leftArm ";
            if (rightArm == null) missing += "rightArm ";
            if (leftLeg == null) missing += "leftLeg ";
            if (rightLeg == null) missing += "rightLeg ";
            return missing.Length == 0;
        }

        private void OnValidate()
        {
            if (!IsComplete(out var missing))
                Debug.LogWarning($"[DESPAIR] HumanoidBody incompleto en '{name}'. Falta: {missing}", this);
        }
    }
}
