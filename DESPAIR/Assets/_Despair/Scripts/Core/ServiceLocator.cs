using System;
using System.Collections.Generic;
using UnityEngine;

namespace Despair.Core
{
    /// <summary>
    /// Registro mínimo de servicios. Permite que los sistemas se encuentren por
    /// interfaz sin referenciarse entre sí (p. ej. el avatar pide un
    /// IPlayerPoseSource sin saber que detrás hay un rig XR).
    /// </summary>
    public static class ServiceLocator
    {
        private static readonly Dictionary<Type, object> Services = new Dictionary<Type, object>();

        public static void Register<T>(T service) where T : class
        {
            if (service == null) throw new ArgumentNullException(nameof(service));
            Services[typeof(T)] = service;
        }

        public static void Unregister<T>(T service) where T : class
        {
            // Solo se elimina si sigue siendo la instancia registrada.
            if (Services.TryGetValue(typeof(T), out var current) && ReferenceEquals(current, service))
                Services.Remove(typeof(T));
        }

        public static bool TryGet<T>(out T service) where T : class
        {
            if (Services.TryGetValue(typeof(T), out var obj))
            {
                service = (T)obj;
                return true;
            }
            service = null;
            return false;
        }

        public static T Get<T>() where T : class
        {
            if (TryGet<T>(out var service)) return service;
            throw new InvalidOperationException($"[DESPAIR] Servicio no registrado: {typeof(T).Name}");
        }

        // Necesario si se desactiva "Reload Domain" en el editor.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Services.Clear();
    }
}
