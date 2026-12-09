using UnityEngine;

namespace Despair.Core
{
    /// <summary>
    /// Arranque global. Se ejecuta solo, sin necesidad de colocar nada en la escena.
    /// </summary>
    public static class GameBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
            ServiceLocator.Register(new GameStateService());

            // La pantalla de las gafas no debe apagarse mientras se juega.
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            Application.runInBackground = false;

            Debug.Log($"[DESPAIR] Bootstrap listo. Plataforma: {Application.platform}, Unity {Application.unityVersion}");
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void OnFirstSceneLoaded()
        {
            if (ServiceLocator.TryGet<GameStateService>(out var state))
                state.SetState(GameState.Playing);
        }
    }
}
