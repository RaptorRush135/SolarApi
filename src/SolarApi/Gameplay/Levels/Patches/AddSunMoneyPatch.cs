namespace SolarApi.Gameplay.Levels.Patches;

#pragma warning disable SA1313 // Parameter names should begin with lower-case letter

using HarmonyLib;

using Il2CppReloaded.Gameplay;

[HarmonyPatch(typeof(Board), nameof(Board.AddSunMoney))]
internal static class AddSunMoneyPatch
{
    [HarmonyPrefix]
    private static bool Prefix(Board __instance, int theAmount, int playerIndex)
    {
        if (CustomLevel.Current is { } level)
        {
            var sun = __instance.mSunMoney[playerIndex];
            sun.Amount = Math.Min(sun.Amount + theAmount, level.Economy.MaxSun);
            return false;
        }

        return true;
    }
}
