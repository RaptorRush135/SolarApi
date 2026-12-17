namespace SolarApi.Gameplay.Levels.Zombies;

using Il2CppReloaded.Gameplay;

using SolarApi.Gameplay;

public interface IZombieSpawn
{
    ZombieType GetNativeType();

    void Spawn(SolarBoard board);
}
