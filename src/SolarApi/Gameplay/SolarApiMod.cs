namespace SolarApi.Gameplay;

using Il2CppReloaded.Services;

using SolarApi.Gameplay.Levels;

internal sealed class SolarApiMod(
    IDataService dataService)
    : SolarMod
{
    protected override void OnInitialize()
    {
        var economy = new EconomyDefinition()
        {
            StartingSun = 500,
            MaxSun = 700,
            SkySun = SkySunMode.Always,
        };
        var lawn = new LawnDefinition(LawnType.Pool, TimeOfDay.Night);
        var level = new LevelDefinition(dataService, lawn, economy);

        CustomLevel.Current = level;
    }
}
