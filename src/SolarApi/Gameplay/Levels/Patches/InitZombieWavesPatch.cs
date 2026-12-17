namespace SolarApi.Gameplay.Levels.Patches;

#pragma warning disable SA1313 // Parameter names should begin with lower-case letter

using HarmonyLib;

using Il2CppReloaded.Gameplay;

[HarmonyPatch(typeof(Board), nameof(Board.InitZombieWaves))]
internal static class InitZombieWavesPatch
{
    [HarmonyPrefix]
    private static void Prefix()
    {
        if (CustomLevel.Current != null)
        {
            IsAdventureModePatch.Override = true;
        }
    }

    [HarmonyFinalizer]
    private static void Finalizer()
    {
        IsAdventureModePatch.Override = null;
    }
}
