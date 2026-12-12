namespace SolarApi.Gameplay.Zombies.Equipment;

public sealed record ZombieEquipment<T>(
    T Type,
    int? Health = null)
    where T : struct, Enum
{
    public static implicit operator ZombieEquipment<T>(T type)
        => new(type);
}
