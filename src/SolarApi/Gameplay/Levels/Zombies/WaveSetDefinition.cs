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

    public bool HasZombieInLevel(ZombieType type) =>
        this.zombieTypes.Contains(type);
}
