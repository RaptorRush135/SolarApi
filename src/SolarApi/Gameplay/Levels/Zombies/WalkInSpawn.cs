namespace SolarApi.Gameplay.Levels.Zombies;

using Il2CppReloaded.Gameplay;

using SolarApi.Gameplay;
using SolarApi.Gameplay.Zombies;

public sealed record WalkInSpawn(
    IZombieType Type,
    Func<int>? RowSelector = null)
    : IZombieSpawn
{
    public ZombieType GetNativeType()
        => this.Type.GetNativeType();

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
