namespace SolarApi.Gameplay.Zombies;

using Il2CppReloaded.Gameplay;

public interface IZombieType
{
    ZombieType GetNativeType();

    void Initialize(Zombie zombie);
}
