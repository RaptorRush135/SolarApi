namespace SolarApi.Gameplay.Levels.Patches;

#pragma warning disable SA1313 // Parameter names should begin with lower-case letter

using HarmonyLib;

using Il2CppReloaded;
using Il2CppReloaded.Gameplay;

using SolarApi.Gameplay.Levels.Zombies;

[HarmonyPatch(typeof(Board), nameof(Board.SpawnZombieWave))]
internal static class SpawnZombieWavePatch
{
    [HarmonyPrefix]
    private static bool Prefix(Board __instance)
    {
        if (CustomLevel.Current is { } level)
        {
            SpawnCustomWave(new(__instance), level);

            if (__instance.IsFlagWave(__instance.mCurrentWave))
            {
                __instance.mFlagRaiseCounter = Constants.Gameplay.FLAG_RAISE_TIME;
            }

            __instance.mCurrentWave++;
            __instance.mTotalSpawnedWaves++;

            return false;
        }

        return true;
    }

    private static void SpawnCustomWave(SolarBoard board, LevelDefinition level)
    {
        int currentWave = board.CurrentWave;

        if (currentWave >= level.WaveSet.Waves.Count)
        {
            return;
        }

        WaveDefinition wave = level.WaveSet.Waves[currentWave];
        foreach (var spawn in wave.Spawns)
        {
            spawn.Spawn(board);
        }
    }
}
