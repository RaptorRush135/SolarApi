namespace SolarApi.Gameplay.Zombies.Health;

using Il2CppReloaded.Gameplay;

public static class ZombieHealth
{
    public static void ApplyOverride(Zombie zombie, int? @override, ZombieHealthType healthType)
    {
        if (@override is not { } value)
        {
            return;
        }

        switch (healthType)
        {
            case ZombieHealthType.Body:
                zombie.mBodyHealth = value;
                zombie.mBodyMaxHealth = value;
                break;
            case ZombieHealthType.Helmet:
                zombie.mHelmHealth = value;
                zombie.mHelmMaxHealth = value;
                break;
            case ZombieHealthType.Shield:
                zombie.mShieldHealth = value;
                zombie.mShieldMaxHealth = value;
                break;
            case ZombieHealthType.Balloon:
                zombie.mFlyingHealth = value;
                zombie.mFlyingMaxHealth = value;
                break;
        }
    }
}
