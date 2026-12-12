namespace SolarApi.Gameplay.Levels.Zombies;

public sealed record WaveDefinition(
    params IReadOnlyList<IZombieSpawn> Spawns)
{
    // public bool IsFlag { get; init; }
}
