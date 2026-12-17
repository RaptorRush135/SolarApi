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
                new WalkInSpawn(new PlainZombie()
                {
                    Shield = PlainShieldType.Door,
                    Helmet = PlainHelmetType.TrafficCone,
                }),
                new WalkInSpawn(new PlainZombie()
                {
                    Shield = PlainShieldType.TrashCan,
                    Helmet = PlainHelmetType.Pail,
                    HoldsFlag = true,
                }),
                new WalkInSpawn(new BalloonZombie()),
                new WalkInSpawn(new ShieldZombie()
                {
                    Shield = ZombieShieldType.Ladder,
                }),
                new WalkInSpawn(new GargantuarZombie())));

        var level = new LevelDefinition(dataService, lawn, economy, waveSet);

        CustomLevel.Current = level;
    }
}
