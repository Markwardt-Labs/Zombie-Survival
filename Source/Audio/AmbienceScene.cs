namespace Markwardt.ZombieSurvival;

/// <summary>What decides the ambience: the place the local player is in, the weather and the ride.</summary>
/// <param name="Kind">The kind of zone the player is in.</param>
/// <param name="Access">How the district of the zone is reached, which tells the sort of tunnel.</param>
/// <param name="District">The district of the zone.</param>
/// <param name="Storm">Whether a storm is on.</param>
/// <param name="Ride">What the player rides, if anything.</param>
/// <param name="Moving">Whether the player is moving.</param>
/// <param name="Weather">The weather event that is on, which shapes the wind and the rain loops.</param>
/// <param name="Building">The kind of building a room is in; a house elsewhere.</param>
/// <param name="Hour">The hour of the day, which decides what comes through the windows of a room.</param>
/// <param name="Crowd">How many of the dead stand awake within <see cref="AmbiencePlan.CrowdRadius"/> of the player.</param>
public readonly record struct AmbienceScene(ZoneKind Kind, AccessType Access, District District, bool Storm, RideKind Ride, bool Moving, WorldEventKind Weather = WorldEventKind.None, int Crowd = 0, BuildingType Building = BuildingType.House, float Hour = 12f);
