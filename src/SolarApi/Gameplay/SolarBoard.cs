namespace SolarApi.Gameplay;

using Il2CppReloaded.Gameplay;

using SolarApi.Gameplay.Zombies;

public sealed class SolarBoard
{
    public SolarBoard(Board native)
    {
        ArgumentNullException.ThrowIfNull(native);
        this.Native = native;
    }

    public Board Native { get; }

    public int CurrentWave => this.Native.mCurrentWave;

    public void SpawnZombie(IZombieType zombieType)
    {
        var zombie = this.Native.AddZombie(zombieType.GetNativeType(), this.CurrentWave);
        if (zombie != null)
        {
            zombieType.Initialize(zombie);
        }
    }

    public void SpawnZombie(IZombieType zombieType, int row)
    {
        var zombie = this.Native.AddZombieInRow(zombieType.GetNativeType(), row, this.CurrentWave);
        if (zombie != null)
        {
            zombieType.Initialize(zombie);
        }
    }
}
