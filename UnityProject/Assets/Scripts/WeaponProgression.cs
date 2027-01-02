using UnityEngine;
using OstanniyRubizh.Arsenal;

namespace OstanniyRubizh.Progression
{
    /// <summary>
    /// Local demo mastery progression. Online release must move this authority
    /// to the game server to prevent edited PlayerPrefs from granting upgrades.
    /// Each weapon is levelled independently through eliminations with that weapon.
    /// </summary>
    public static class WeaponProgression
    {
        private const string KeyPrefix = "OR_WEAPON_MASTERY_";
        private static readonly int[] Thresholds = { 0, 5, 15, 30, 50 };

        public static int GetEliminations(int weaponId)
        {
            if (ArsenalCatalog.FindById(weaponId) == null) return 0;
            return Mathf.Max(0, PlayerPrefs.GetInt(KeyPrefix + weaponId, 0));
        }

        public static WeaponEvolution GetEvolution(int weaponId)
        {
            int kills = GetEliminations(weaponId);
            int tier = 0;
            for (int i = 1; i < Thresholds.Length; i++)
                if (kills >= Thresholds[i]) tier = i;
            return (WeaponEvolution)tier;
        }

        public static int GetNextThreshold(int weaponId)
        {
            int kills = GetEliminations(weaponId);
            for (int i = 1; i < Thresholds.Length; i++)
                if (kills < Thresholds[i]) return Thresholds[i];
            return Thresholds[Thresholds.Length - 1];
        }

        public static int GetEliminationsToNextTier(int weaponId)
        {
            int kills = GetEliminations(weaponId);
            int next = GetNextThreshold(weaponId);
            return Mathf.Max(0, next - kills);
        }

        public static bool RecordElimination(int weaponId)
        {
            if (ArsenalCatalog.FindById(weaponId) == null) return false;

            int current = GetEliminations(weaponId);
            // The mastery tiers stop at 50. Keep the lifetime counter safe from
            // integer overflow without repeatedly writing an unchanged value.
            if (current == int.MaxValue) return false;

            WeaponEvolution before = GetEvolution(weaponId);
            int updated = current + 1;
            PlayerPrefs.SetInt(KeyPrefix + weaponId, updated);
            PlayerPrefs.Save();
            return GetEvolution(weaponId) != before;
        }

        public static string GetTierName(WeaponEvolution tier)
        {
            int index = Mathf.Clamp((int)tier, 0, ArsenalCatalog.EvolutionNames.Length - 1);
            return ArsenalCatalog.EvolutionNames[index];
        }
    }
}
