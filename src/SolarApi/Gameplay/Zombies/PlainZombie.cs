namespace SolarApi.Gameplay.Zombies;

using Il2CppReloaded.Gameplay;

using SolarApi.Gameplay.Zombies.Equipment;
using SolarApi.Gameplay.Zombies.Health;

public sealed record PlainZombie : IZombieType
{
    public int? BodyHealth { get; init; }

    public ZombieEquipment<PlainHelmetType>? Helmet { get; init; }

    public ZombieEquipment<PlainShieldType>? Shield { get; init; }

    public bool HoldsFlag { get; init; }

    public bool? WearsDuckyTube { get; init; }

    public ZombieType GetNativeType()
    {
        // TODO: Implement combinations
        if (this.Helmet?.Type == PlainHelmetType.TrafficCone)
        {
            return ZombieType.TrafficCone;
        }

        if (this.Helmet?.Type == PlainHelmetType.Pail)
        {
            return ZombieType.Pail;
        }

        if (this.Shield?.Type == PlainShieldType.Door)
        {
            return ZombieType.Door;
        }

        if (this.Shield?.Type == PlainShieldType.TrashCan)
        {
            return ZombieType.TrashCan;
        }

        if (this.HoldsFlag)
        {
            return ZombieType.Flag;
        }

        return ZombieType.Normal;
    }

    public void Initialize(Zombie zombie)
    {
        ZombieHealth.ApplyOverride(zombie, this.BodyHealth, ZombieHealthType.Body);
        ZombieHealth.ApplyOverride(zombie, this.Helmet?.Health, ZombieHealthType.Helmet);
        ZombieHealth.ApplyOverride(zombie, this.Shield?.Health, ZombieHealthType.Shield);
    }
}
