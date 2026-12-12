namespace SolarApi.Gameplay.Levels.Zombies;

using SolarApi.Gameplay;
using SolarApi.Gameplay.Zombies;

public sealed record WalkInSpawn(
    IZombieType Type,
    Func<int>? RowSelector = null)
    : IZombieSpawn
{
    public void Spawn(SolarBoard board)
    {
        if (this.RowSelector?.Invoke() is { } row)
        {
            board.SpawnZombie(this.Type, row);
            return;
        }

        board.SpawnZombie(this.Type);
    }
}
