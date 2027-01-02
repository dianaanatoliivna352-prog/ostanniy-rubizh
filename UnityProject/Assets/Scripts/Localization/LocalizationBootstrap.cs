using UnityEngine;

namespace OstanniyRubizh.Localization
{
    public static class LocalizationBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void EnsureManagerExists()
        {
            if (LocalizationManager.Instance != null) return;
            var managerObject = new GameObject("LocalizationManager");
            managerObject.AddComponent<LocalizationManager>();
        }
    }
}
