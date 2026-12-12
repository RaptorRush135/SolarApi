namespace SolarApi.Gameplay.Zombies;

using Il2CppReloaded.Gameplay;

using SolarApi.Gameplay.Zombies.Health;

public sealed record SpecialZombie : IZombieType
{
    public int? BodyHealth { get; init; }

    public required SpecialZombieType Type { get; init; }

    public ZombieType GetNativeType() => (ZombieType)this.Type;

    public void Initialize(Zombie zombie)
    {
        ZombieHealth.ApplyOverride(zombie, this.BodyHealth, ZombieHealthType.Body);
    }
}
