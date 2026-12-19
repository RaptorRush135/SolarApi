namespace SolarApi.Gameplay.Levels.Patches.ProgressMeter;

#pragma warning disable SA1313 // Parameter names should begin with lower-case letter

using HarmonyLib;

using Il2CppReloaded.Gameplay;

using SolarApi.Gameplay.Levels;

using CppCollections = Il2CppSystem.Collections.Generic;

[HarmonyPatch(typeof(Board), nameof(Board.DrawProgressMeter))]
internal static class DrawProgressMeterPatch
{
    [HarmonyPrefix]
    private static bool Prefix(Board __instance)
    {
        if (CustomLevel.Current is not { } level)
        {
            return true;
        }

        var flagWaveNumbers = level.WaveSet.FlagWaveNumbers;
        int waveCount = level.WaveSet.Waves.Count;

        var xPositions = new CppCollections.List<float>(flagWaveNumbers.Count);
        var yPositions = new CppCollections.List<float>(flagWaveNumbers.Count);

        foreach (int waveNumber in flagWaveNumbers)
        {
            xPositions.Add(-(float)(waveCount - waveNumber) / waveCount);
            yPositions.Add(0);
        }

        __instance.mFlagXPositions = xPositions;
        __instance.mFlagYPositions = yPositions;

        return false;
    }
}
