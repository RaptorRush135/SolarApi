namespace SolarApi.Gameplay.Levels.Patches;

#pragma warning disable SA1313 // Parameter names should begin with lower-case letter

using HarmonyLib;

using Il2CppReloaded.TreeStateActivities;

[HarmonyPatch(typeof(GameplayActivity), nameof(GameplayActivity.IsAdventureMode))]
internal static class IsAdventureModePatch
{
    internal static bool? Override { get; set; }

    [HarmonyPrefix]
    private static bool Prefix(ref bool __result)
    {
        if (Override is { } overrideValue)
        {
            __result = overrideValue;
            return false;
        }

        return true;
    }
}
