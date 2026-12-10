namespace Markwardt.ZombieSurvival;

/// <summary>One fitting or patch of damage on the back wall of a room.</summary>
/// <param name="Section">The room.</param>
/// <param name="Kind">What it is.</param>
/// <param name="Area">The rectangle it fills on the wall, in room coordinates.</param>
/// <param name="Look">Which of its looks it takes.</param>
public readonly record struct RoomFitting(int Section, RoomFittingKind Kind, Rect2 Area, int Look);
