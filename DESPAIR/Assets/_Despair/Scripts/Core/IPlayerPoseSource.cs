using UnityEngine;

namespace Despair.Core
{
    /// <summary>
    /// Origen de la pose del jugador (cabeza y manos) en espacio mundo.
    /// El avatar depende de esta interfaz, no del hardware VR: así se puede
    /// sustituir el rig (o simularlo en tests) sin tocar el personaje.
    /// </summary>
    public interface IPlayerPoseSource
    {
        bool IsTracking { get; }
        Pose Head { get; }
        Pose LeftHand { get; }
        Pose RightHand { get; }
    }
}
