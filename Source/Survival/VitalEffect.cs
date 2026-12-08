namespace Markwardt.ZombieSurvival;

/// <summary>One condition an item starts: what it is, for how long and how strong.</summary>
/// <param name="Kind">The condition.</param>
/// <param name="Seconds">How long it lasts.</param>
/// <param name="Rate">How strong it is; hit points a second for bleeding and mending, unused for the rest.</param>
public readonly record struct VitalEffect(VitalKind Kind, float Seconds, float Rate = 0f);
