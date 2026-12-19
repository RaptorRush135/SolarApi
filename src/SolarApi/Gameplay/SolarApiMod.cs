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
                new WalkInSpawn(new PlainZombie()),
                new WalkInSpawn(new PlainZombie()
                {
                    Helmet = PlainHelmetType.TrafficCone,
                    Shield = PlainShieldType.TrashCan,
                }),
                new WalkInSpawn(new PlainZombie()
                {
                    Helmet = PlainHelmetType.TrafficCone,
                })),
            new WaveDefinition(
                new WalkInSpawn(new BalloonZombie()),
                new WalkInSpawn(new SpecialZombie(SpecialZombieType.Pogo)),
                new WalkInSpawn(new SpecialZombie(SpecialZombieType.Pogo)),
                new WalkInSpawn(new ShieldZombie()
                {
                    Shield = ZombieShieldType.Ladder,
                })),
            new WaveDefinition(
                new WalkInSpawn(new PlainZombie()
                {
                    HoldsFlag = true,
                    Helmet = PlainHelmetType.Pail,
                    Shield = PlainShieldType.Door,
                }),
                new WalkInSpawn(new SpecialZombie(SpecialZombieType.Dancer)),
                new WalkInSpawn(new GargantuarZombie()))
            {
                IsFlag = true,
            });

        var level = new LevelDefinition(dataService, lawn, economy, waveSet);

        CustomLevel.Current = level;
    }
}
