namespace Markwardt.ZombieSurvival;

/// <summary>One line of the sound table: a mechanic, the action or state change that makes noise, and the sound it plays, or none with the reason it is quiet.</summary>
/// <param name="Mechanic">The mechanic the sound belongs to.</param>
/// <param name="Trigger">The action or state change that plays it.</param>
/// <param name="Sound">The name in the sound bank, or null when the mechanic is quiet by design.</param>
/// <param name="Quiet">Why the mechanic has no sound, empty when it has one.</param>
public readonly record struct SoundRow(string Mechanic, string Trigger, string? Sound, string Quiet = "");
