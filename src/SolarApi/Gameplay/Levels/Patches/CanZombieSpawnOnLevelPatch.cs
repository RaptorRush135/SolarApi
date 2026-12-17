namespace SolarApi.Gameplay.Levels.Patches;

#pragma warning disable SA1313 // Parameter names should begin with lower-case letter

using HarmonyLib;

using Il2CppReloaded.Gameplay;

[HarmonyPatch(typeof(Board), nameof(Board.CanZombieSpawnOnLevel))]
internal static class CanZombieSpawnOnLevelPatch
{
    [HarmonyPrefix]
    private static bool Prefix(ref bool __result, ZombieType theZombieType)
    {
        if (CustomLevel.Current is { } level)
        {
            __result = level.WaveSet.HasZombieInLevel(theZombieType);
            return false;
        }

        return true;
    }
}
