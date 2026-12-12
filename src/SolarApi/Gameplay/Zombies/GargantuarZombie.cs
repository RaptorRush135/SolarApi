namespace SolarApi.Gameplay.Zombies;

using Il2CppReloaded.Gameplay;

using SolarApi.Gameplay.Zombies.Health;

public sealed record GargantuarZombie : IZombieType
{
    public int? BodyHealth { get; init; }

    public bool Redeye { get; init; }

    public ZombieType GetNativeType()
    {
        return this.Redeye
            ? ZombieType.RedeyeGargantuar
            : ZombieType.Gargantuar;
    }

    public void Initialize(Zombie zombie)
    {
        ZombieHealth.ApplyOverride(zombie, this.BodyHealth, ZombieHealthType.Body);
    }
}
