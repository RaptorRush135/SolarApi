namespace SolarApi.Gameplay.Levels;

#pragma warning disable SA1313 // Parameter names should begin with lower-case letter

using HarmonyLib;

using Il2CppReloaded.Data;
using Il2CppReloaded.Services;
using Il2CppReloaded.TreeStateActivities;

public static class CustomLevel
{
    public static LevelDefinition? Current { get; set; }
}

[HarmonyPatch(typeof(GameplayActivity), nameof(GameplayActivity.GetLevelEntryData))]
internal static class GetLevelEntryDataPatch
{
    [HarmonyPrefix]
    private static bool Prefix(ref LevelEntryData __result)
    {
        if (CustomLevel.Current is { } level)
        {
            __result = level.NativeEntryData;
            return false;
        }

        return true;
    }
}

[HarmonyPatch(typeof(GameplayService), nameof(GameplayService.SetCurrentLevelData))]
internal static class SetCurrentLevelDataPatch
{
    [HarmonyPrefix]
    private static void Prefix(ref LevelEntryData levelData)
    {
        if (CustomLevel.Current is { } level)
        {
            levelData = level.NativeEntryData;
        }
    }
}
