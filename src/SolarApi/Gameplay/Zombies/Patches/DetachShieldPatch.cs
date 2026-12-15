namespace SolarApi.Gameplay.Zombies.Patches;

#pragma warning disable SA1313 // Parameter names should begin with lower-case letter

using HarmonyLib;

using Il2CppReloaded.Gameplay;

[HarmonyPatch(typeof(Zombie), nameof(Zombie.DetachShield))]
internal static class DetachShieldPatch
{
    [HarmonyPrefix]
    private static void Prefix(Zombie __instance, out DetachShieldState? __state)
    {
        __state = null;
        if (__instance.mZombieType is not (ZombieType.Normal or ZombieType.Flag))
        {
            return;
        }

        string? skin = __instance.mController?.m_skinController.m_currentSkin;
        if (skin == null
            || !PlainZombie.SkinNames.IsMultiVariantSkin(skin))
        {
            return;
        }

        __state = new DetachShieldState(skin, __instance.mZombieType, __instance.mShieldType);
    }

    [HarmonyPostfix]
    private static void Postfix(Zombie __instance, DetachShieldState? __state)
    {
        if (__state is not { } state)
        {
            return;
        }

        if (state.ShieldType == ShieldType.Garbage)
        {
            __instance.mController.SetSkin(state.Skin);
            __instance.mController.m_skinController.SetPrefixHidden(PlainZombie.SkinTracks.GarbageCan.TrackName, true);
            if (state.ZombieType == ZombieType.Flag)
            {
                __instance.mZombieType = ZombieType.Flag;
            }
        }
    }

    private readonly record struct DetachShieldState(
        string Skin,
        ZombieType ZombieType,
        ShieldType ShieldType);
}
