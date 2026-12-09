using System;

namespace Despair.Core
{
    /// <summary>
    /// Bus de eventos tipado. Cada tipo de evento (struct) tiene su propio canal,
    /// de modo que quien publica no conoce a quien escucha.
    /// </summary>
    public static class EventBus<T> where T : struct
    {
        private static Action<T> handlers;

        public static void Subscribe(Action<T> handler) => handlers += handler;
        public static void Unsubscribe(Action<T> handler) => handlers -= handler;
        public static void Publish(T evt) => handlers?.Invoke(evt);
        public static void Clear() => handlers = null;
    }
}
