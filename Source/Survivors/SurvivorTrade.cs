namespace Markwardt.ZombieSurvival;

/// <summary>What a survivor was good at before the outbreak; working a matching role gives double effect.</summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum SurvivorTrade
{
    Cook,
    Nurse,
    Mechanic,
    Carpenter,
    Scout,
    Soldier,
    Farmer,
}
