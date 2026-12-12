namespace SolarApi.Gameplay.Levels.Zombies;

public sealed class FixedRow : IRowSelector
{
    public required int Row { get; init; }

    public int GetRow() => this.Row;
}
