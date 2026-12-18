namespace SolarApi.Gameplay.Levels.Patches;

#pragma warning disable SA1313 // Parameter names should begin with lower-case letter

using HarmonyLib;

using Il2CppReloaded.Gameplay;

[HarmonyPatch(typeof(Board), nameof(Board.UpdateProgressMeter))]
internal static class UpdateProgressMeterPatch
{
    [HarmonyPrefix]
    private static bool Prefix(Board __instance)
    {
        return CustomLevel.Current == null || __instance.mNumWaves > 1;
    }
}
