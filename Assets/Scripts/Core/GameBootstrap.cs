using UnityEngine;

namespace GarageBoss.Core
{
    public static class GameBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureGameManagerExists()
        {
            if (UnityEngine.Object.FindFirstObjectByType<GameManager>() != null)
            {
                return;
            }

            GameObject runtime = new GameObject("GarageBossRuntime");
            runtime.AddComponent<GameManager>();
        }
    }
}
