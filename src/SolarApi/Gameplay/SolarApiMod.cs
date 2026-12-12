namespace SolarApi.Gameplay;

using Il2CppReloaded.Services;

using SolarApi.Gameplay.Levels;
using SolarApi.Gameplay.Levels.Zombies;
using SolarApi.Gameplay.Zombies;
using SolarApi.Gameplay.Zombies.Equipment;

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
        var lawn = new LawnDefinition(LawnType.Pool, TimeOfDay.Day);
        var waveSet = new WaveSetDefinition(
            new WaveDefinition(
                new WalkInSpawn(
                    new GargantuarZombie()
                    {
                        Redeye = true,
                    }),
                new WalkInSpawn(new BalloonZombie(), () => 1),
                new WalkInSpawn(new PlainZombie()
                {
                    Shield = PlainShieldType.TrashCan,
                })),
            new WaveDefinition(
                new WalkInSpawn(new SpecialZombie()
                {
                    Type = SpecialZombieType.Dancer,
                    BodyHealth = 5000,
                })));

        var level = new LevelDefinition(dataService, lawn, economy, waveSet);

        CustomLevel.Current = level;
    }
}
