namespace SolarApi.Gameplay.Levels.Zombies;

using Il2CppReloaded.Gameplay;

public sealed record WaveSetDefinition(
    params IReadOnlyList<WaveDefinition> Waves)
{
    private readonly HashSet<ZombieType> zombieTypes =
    [
        ..Waves
            .SelectMany(w => w.Spawns)
            .Select(s => s.GetNativeType()),
    ];

    public IReadOnlyList<int> FlagWaveNumbers { get; } =
    [
        ..Waves
            .Select((wave, index) => (wave, index))
            .Where(x => x.wave.IsFlag)
            .Select(x => x.index + 1),
    ];

    public bool HasFlags => this.FlagWaveNumbers.Count > 0;

    public bool HasZombieInLevel(ZombieType type) =>
        this.zombieTypes.Contains(type);
}
