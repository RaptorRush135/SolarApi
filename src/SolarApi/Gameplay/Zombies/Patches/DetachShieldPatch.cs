namespace SolarApi.Gameplay.Zombies.Patches;

#pragma warning disable SA1313 // Parameter names should begin with lower-case letter

using HarmonyLib;

using Il2CppReloaded.Gameplay;

[HarmonyPatch(typeof(Zombie), nameof(Zombie.DetachShield))]
internal static class DetachShieldPatch
{
    [HarmonyPrefix]
    private static void Prefix(Zombie __instance, out bool __state)
    {
        __state =
            __instance.mZombieType == ZombieType.Normal
            && __instance.mShieldType == ShieldType.Garbage
            && __instance.mController?.m_skinController.m_currentSkin == PlainZombie.SkinNames.MultiVariant;
    }

    [HarmonyPostfix]
    private static void Postfix(Zombie __instance, bool __state)
    {
        if (__state)
        {
            __instance.mController.SetSkin(PlainZombie.SkinNames.MultiVariant);
            __instance.mController.m_skinController.SetPrefixHidden(PlainZombie.SkinTracks.GarbageCan.TrackName, true);
            // TODO: Restore flag type?
        }
    }
}
