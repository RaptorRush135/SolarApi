namespace SolarApi.Gameplay.Levels.Patches;

#pragma warning disable SA1313 // Parameter names should begin with lower-case letter

using HarmonyLib;

using Il2CppReloaded.Gameplay;

[HarmonyPatch(typeof(Board), nameof(Board.InitLevel))]
internal static class InitLevelPatch
{
    [HarmonyPostfix]
    private static void Postfix(Board __instance)
    {
        if (CustomLevel.Current is not { Economy.SkySun: SkySunMode.Always })
        {
            return;
        }

        if (__instance.mSunCountDown <= 0)
        {
            // TODO: Allow custom
            __instance.mSunCountDown = UnityEngine.Random.Range(425, 701);
        }
    }
}
