namespace SolarApi.Gameplay.Levels.Zombies;

public sealed class RandomOfRows : IRowSelector
{
    public required IReadOnlyList<int> Rows
    {
        get;
        init => field = value.Count > 0
            ? value
            : throw new ArgumentException("At least one row is required.", nameof(this.Rows));
    }

    public int GetRow()
    {
        int rowIndex = UnityEngine.Random.Range(0, this.Rows.Count);
        return this.Rows[rowIndex];
    }
}
