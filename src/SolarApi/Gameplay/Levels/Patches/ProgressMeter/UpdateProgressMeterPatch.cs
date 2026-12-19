namespace SolarApi.Gameplay.Levels.Patches.ProgressMeter;

#pragma warning disable SA1313 // Parameter names should begin with lower-case letter

using System.Diagnostics.Contracts;

using HarmonyLib;

using Il2CppReloaded;
using Il2CppReloaded.Gameplay;

using SolarApi.Gameplay.Levels;

using CppCollections = Il2CppSystem.Collections.Generic;

[HarmonyPatch(typeof(Board), nameof(Board.UpdateProgressMeter))]
internal static class UpdateProgressMeterPatch
{
    [HarmonyPrefix]
    private static bool Prefix(Board __instance)
    {
        if (CustomLevel.Current is not { } level)
        {
            return true;
        }

        if (__instance.mApp.IsFinalBossLevel())
        {
            return true;
        }

        if (__instance.mCurrentWave == 0
            || __instance.mNumWaves <= 1)
        {
            return false;
        }

        UpdateCustomProgressMeter(__instance, level);

        return false;
    }

    private static void UpdateCustomProgressMeter(Board board, LevelDefinition level)
    {
        board.mShowProgress = true;

        if (board.mFlagRaiseCounter > 0)
        {
            board.mFlagRaiseCounter--;
        }

        var waves = level.WaveSet;
        var flagWaveNumbers = waves.FlagWaveNumbers;
        int waveCount = waves.Waves.Count;
        int currentWave = board.mCurrentWave;

        int meterWidth = 150 - (flagWaveNumbers.Count * 12);

        int waveStartPos = (currentWave - 1) * meterWidth / (waveCount - 1);
        int waveEndPos = meterWidth * currentWave / (waveCount - 1);

        FillFlagYPositions(ref waveStartPos, ref waveEndPos, flagWaveNumbers, board.mFlagYPositions, currentWave, board.mFlagRaiseCounter);

        AdvanceProgress(board, waveStartPos, waveEndPos, waveCount, currentWave, meterWidth);
    }

    private static void AdvanceProgress(Board board, int waveStartPos, int waveEndPos, int waveCount, int currentWave, int meterWidth)
    {
        float waveProgress = GetWaveProgress(board, currentWave);
        int targetMeterWidth = Common.ClampInt(Common.FloatRoundToInt((waveEndPos - waveStartPos) * waveProgress) + waveStartPos, 1, 150);
        int remainingProgress = targetMeterWidth - board.mProgressMeterWidth;
        int counter = board.mMainCounter;
        int perWave = meterWidth / (waveCount - 1);
        if ((remainingProgress > perWave && counter % 5 == 0)
            || (remainingProgress > 0 && counter % 20 == 0))
        {
            board.mProgressMeterWidth++;
        }
    }

    private static void FillFlagYPositions(
        ref int waveStartPos,
        ref int waveEndPos,
        IReadOnlyList<int> flagWaves,
        CppCollections.List<float> flagYPositions,
        int currentWave,
        int flagRaiseCounter)
    {
        if (flagWaves.Count == 0)
        {
            return;
        }

        int flagsPassed = flagWaves.Count(w => w <= currentWave);
        waveStartPos += flagsPassed * 12;
        waveEndPos += flagsPassed * 12;

        for (int k = 0; k < flagWaves.Count; k++)
        {
            int wave = flagWaves[k];
            flagYPositions[k] = GetFlagYPosition(wave, currentWave, flagRaiseCounter);
        }
    }

    [Pure]
    private static int GetFlagYPosition(int wave, int currentWave, int flagRaiseCounter)
    {
        const int RaisedFlagPos = 14;
        if (wave < currentWave)
        {
            return RaisedFlagPos;
        }

        if (wave == currentWave)
        {
            int raiseTime = Constants.Gameplay.FLAG_RAISE_TIME;
            return Common.TodAnimateCurve(raiseTime, 0, flagRaiseCounter, 0, RaisedFlagPos, TodCurves.Linear);
        }

        return 0;
    }

    private static float GetWaveProgress(Board board, int currentWave)
    {
        float progress = (float)(board.mZombieCountDownStart - board.mZombieCountDown) / board.mZombieCountDownStart;
        if (board.mZombieHealthToNextWave == -1)
        {
            return progress;
        }

        int totalHealth = board.TotalZombiesHealthInWave(currentWave - 1);

        int damageTarget = GetDamageTarget();

        float healthFraction = (float)(board.mZombieHealthToNextWave - totalHealth + damageTarget) / damageTarget;

        return Math.Max(progress, healthFraction);

        int GetDamageTarget()
        {
            int damageTarget = board.mZombieHealthWaveStart - board.mZombieHealthToNextWave;
            return Math.Max(1, damageTarget);
        }
    }
}
