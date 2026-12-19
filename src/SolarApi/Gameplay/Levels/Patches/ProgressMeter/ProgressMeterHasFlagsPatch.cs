namespace SolarApi.Gameplay.Levels.Patches.ProgressMeter;

#pragma warning disable SA1313 // Parameter names should begin with lower-case letter

using HarmonyLib;

using Il2CppReloaded.Gameplay;

using SolarApi.Gameplay.Levels;

[HarmonyPatch(typeof(Board), nameof(Board.ProgressMeterHasFlags))]
internal static class ProgressMeterHasFlagsPatch
{
    [HarmonyPrefix]
    private static bool Prefix(ref bool __result)
    {
        if (CustomLevel.Current is not { } level)
        {
            return true;
        }

        __result = level.WaveSet.HasFlags;
        return false;
    }
}
