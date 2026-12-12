namespace SolarApi.Gameplay.Levels.Zombies;

public sealed record WaveSetDefinition(
    params IReadOnlyList<WaveDefinition> Waves);
