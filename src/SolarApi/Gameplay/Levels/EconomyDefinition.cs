namespace SolarApi.Gameplay.Levels;

public sealed class EconomyDefinition
{
    public int StartingSun { get; init; } = 50;

    public int MaxSun { get; init; } = 9990;

    public SkySunMode SkySun { get; init; } = SkySunMode.Auto;
}
