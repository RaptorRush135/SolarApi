namespace SolarApi.Gameplay.Levels;

using Il2CppReloaded.Gameplay;

public sealed class LawnDefinition
{
    public LawnDefinition(LawnType type, TimeOfDay timeOfDay)
    {
        this.Type = type;
        this.TimeOfDay = timeOfDay;
        this.GameArea = this.GetGameArea();
        this.AdventureLevelNumber = this.GetAdventureLevelNumber();
    }

    public LawnType Type { get; }

    public TimeOfDay TimeOfDay { get; }

    public GameArea GameArea { get; }

    public int AdventureLevelNumber { get; }

    private GameArea GetGameArea()
    {
        return this.Type switch
        {
            LawnType.Front => this.TimeOfDay == TimeOfDay.Day ? GameArea.Day : GameArea.Night,
            LawnType.Pool => this.TimeOfDay == TimeOfDay.Day ? GameArea.Pool : GameArea.Fog,
            LawnType.Roof => this.TimeOfDay == TimeOfDay.Day ? GameArea.Roof : GameArea.Boss,
        };
    }

    private int GetAdventureLevelNumber()
    {
        return this.Type switch
        {
            LawnType.Front => this.TimeOfDay == TimeOfDay.Day ? 1 : 11,
            LawnType.Pool => this.TimeOfDay == TimeOfDay.Day ? 21 : 31,
            LawnType.Roof => this.TimeOfDay == TimeOfDay.Day ? 41 : 50,
        };
    }
}
