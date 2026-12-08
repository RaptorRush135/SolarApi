namespace SolarApi.Gameplay.Levels.Patches;

#pragma warning disable SA1313 // Parameter names should begin with lower-case letter

using HarmonyLib;

using Il2CppReloaded.Gameplay;

[HarmonyPatch(typeof(Board), nameof(Board.UpdateSunSpawning))]
internal static class UpdateSunSpawningPatch
{
    [HarmonyPrefix]
    private static void Prefix(Board __instance, ref BackgroundType __state)
    {
        __state = __instance.mBackground;

        if (CustomLevel.Current is not { } level)
        {
            return;
        }

        switch (level.Economy.SkySun)
        {
            case SkySunMode.Always:
                __instance.mBackground = BackgroundType.Day;
                break;

            case SkySunMode.Never:
                __instance.mBackground = BackgroundType.Night;
                break;
        }
    }

    [HarmonyFinalizer]
    private static void Finalizer(
        Board __instance,
        BackgroundType __state)
    {
        __instance.mBackground = __state;
    }
}
