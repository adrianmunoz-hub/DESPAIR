namespace Despair.Core
{
    public enum GameState
    {
        Boot,
        Playing,
        Paused
    }

    /// <summary>Evento publicado en <see cref="EventBus{T}"/> cuando cambia el estado global.</summary>
    public readonly struct GameStateChanged
    {
        public readonly GameState Previous;
        public readonly GameState Current;

        public GameStateChanged(GameState previous, GameState current)
        {
            Previous = previous;
            Current = current;
        }
    }

    /// <summary>Estado global del juego. Solo guarda el estado y avisa del cambio; no contiene lógica de juego.</summary>
    public sealed class GameStateService
    {
        public GameState Current { get; private set; } = GameState.Boot;

        public void SetState(GameState next)
        {
            if (next == Current) return;
            var previous = Current;
            Current = next;
            EventBus<GameStateChanged>.Publish(new GameStateChanged(previous, next));
        }
    }
}
