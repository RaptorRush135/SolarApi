namespace SolarApi.Gameplay.Levels;

using Il2CppReloaded.Data;
using Il2CppReloaded.Gameplay;
using Il2CppReloaded.Services;

using SolarApi.Gameplay.Levels.Zombies;

using UnityEngine;

public sealed class LevelDefinition
{
    public LevelDefinition(
        IDataService dataService,
        LawnDefinition lawn,
        EconomyDefinition economy,
        WaveSetDefinition waveSet)
    {
        ArgumentNullException.ThrowIfNull(dataService);
        ArgumentNullException.ThrowIfNull(lawn);
        ArgumentNullException.ThrowIfNull(economy);
        ArgumentNullException.ThrowIfNull(waveSet);

        this.Lawn = lawn;
        this.Economy = economy;
        this.WaveSet = waveSet;

        var nativeEntry = Object.Instantiate(dataService.AdventureLevelsData[0]);
        nativeEntry.m_gameArea = lawn.GameArea;
        nativeEntry.m_gameMode = GameMode.Coop; // Set to coop so gameArea is actually read

        var sourceLevel = dataService.AdventureLevelsData[lawn.AdventureLevelNumber - 1];
        nativeEntry.m_backgroundPrefab = sourceLevel.m_backgroundPrefab;
        nativeEntry.m_preloadLabels = sourceLevel.m_preloadLabels;

        nativeEntry.m_initialSun = economy.StartingSun;

        this.NativeEntryData = nativeEntry;
    }

    public LawnDefinition Lawn { get; }

    public EconomyDefinition Economy { get; }

    public WaveSetDefinition WaveSet { get; }

    public LevelEntryData NativeEntryData { get; }
}
