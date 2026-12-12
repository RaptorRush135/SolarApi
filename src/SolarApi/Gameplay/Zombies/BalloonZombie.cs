namespace SolarApi.Gameplay.Zombies;

using Il2CppReloaded.Gameplay;

using SolarApi.Gameplay.Zombies.Health;

public sealed record BalloonZombie : IZombieType
{
    public int? BodyHealth { get; init; }

    public int? BalloonHealth { get; init; }

    public ZombieType GetNativeType() => ZombieType.Balloon;

    public void Initialize(Zombie zombie)
    {
        ZombieHealth.ApplyOverride(zombie, this.BodyHealth, ZombieHealthType.Body);
        ZombieHealth.ApplyOverride(zombie, this.BalloonHealth, ZombieHealthType.Balloon);
    }
}
