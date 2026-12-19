namespace SolarApi.Gameplay.Levels.Patches;

#pragma warning disable SA1313 // Parameter names should begin with lower-case letter

using HarmonyLib;

using Il2CppReloaded.Gameplay;

[HarmonyPatch(typeof(Board), nameof(Board.IsFlagWave))]
internal static class IsFlagWavePatch
{
    [HarmonyPrefix]
    private static bool Prefix(int theWaveNumber, ref bool __result)
    {
        if (CustomLevel.Current is not { } level)
        {
            return true;
        }

        var waves = level.WaveSet.Waves;

        if ((uint)theWaveNumber >= (uint)waves.Count)
        {
            __result = false;
            return false;
        }

        __result = waves[theWaveNumber].IsFlag;
        return false;
    }
}
