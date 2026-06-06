using UnityEngine;

namespace GarageBoss.Visuals
{
    public static class WorkshopVisualBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureVisualControllerExists()
        {
            if (Object.FindFirstObjectByType<WorkshopVisualController>() != null)
            {
                return;
            }

            GameObject visuals = new GameObject("Workshop Visual Controller");
            visuals.AddComponent<WorkshopVisualController>();
        }
    }
}
