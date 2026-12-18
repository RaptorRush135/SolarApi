namespace SolarApi.Gameplay.Levels.Patches;

#pragma warning disable SA1313 // Parameter names should begin with lower-case letter

using HarmonyLib;

using Il2CppReloaded.Gameplay;

using SolarApi.Gameplay.Levels.Zombies;
using SolarApi.Il2Cpp;

[HarmonyPatch(typeof(Board), nameof(Board.PickZombieWaves))]
internal static class PickZombieWavesPatch
{
    [HarmonyPrefix]
    private static bool Prefix(Board __instance)
    {
        if (CustomLevel.Current is { } customLevel)
        {
            ApplyCustomWaves(__instance, customLevel.WaveSet.Waves);
            return false;
        }

        return true;
    }

    private static void ApplyCustomWaves(Board board, IReadOnlyList<WaveDefinition> customWaves)
    {
        var zombiesInWave = new Il2Cpp2DArray<ZombieType>(
            board.mZombiesInWave,
            v => (Il2CppSystem.Object)(int)v);

        if (customWaves.Count > zombiesInWave.Length0)
        {
            throw new InvalidOperationException(
                $"The wave set contains {customWaves.Count} waves, " +
                $"but the native array only supports {zombiesInWave.Length0}.");
        }

        int waveCapacity = zombiesInWave.Length1;

        board.mNumWaves = customWaves.Count;

        for (int waveIndex = 0; waveIndex < customWaves.Count; waveIndex++)
        {
            var wave = customWaves[waveIndex];
            int zombieIndex = 0;

            foreach (var spawn in wave.Spawns)
            {
                if (zombieIndex >= waveCapacity - 1)
                {
                    throw new InvalidOperationException(
                        $"Wave {waveIndex} exceeds the maximum zombie capacity of {waveCapacity}.");
                }

                zombiesInWave[waveIndex, zombieIndex++] = spawn.GetNativeType();
            }

            zombiesInWave[waveIndex, zombieIndex] = ZombieType.Invalid;
        }
    }
}
