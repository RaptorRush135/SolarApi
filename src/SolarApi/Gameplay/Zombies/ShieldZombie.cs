namespace SolarApi.Gameplay.Zombies;

using Il2CppReloaded.Gameplay;

using SolarApi.Gameplay.Zombies.Equipment;
using SolarApi.Gameplay.Zombies.Health;

public sealed record ShieldZombie : IZombieType
{
    public int? BodyHealth { get; init; }

    public required ZombieEquipment<ZombieShieldType> Shield { get; init; }

    public ZombieType GetNativeType() => (ZombieType)this.Shield.Type;

    public void Initialize(Zombie zombie)
    {
        ZombieHealth.ApplyOverride(zombie, this.BodyHealth, ZombieHealthType.Body);
        ZombieHealth.ApplyOverride(zombie, this.Shield.Health, ZombieHealthType.Shield);
    }
}
