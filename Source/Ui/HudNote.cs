namespace Markwardt.ZombieSurvival;

/// <summary>What a small HUD note says: an optional icon name of <see cref="MenuIcons"/>, an optional muted caption over the text, and the text. A note without a caption is one line, which wraps if it is long.</summary>
/// <param name="Icon">The icon name, or null for no icon.</param>
/// <param name="Caption">The muted line over the text, or null.</param>
/// <param name="Text">The main line.</param>
/// <param name="Chime">Whether a soft chime plays when the note appears.</param>
public sealed record HudNote(string? Icon, string? Caption, string Text, bool Chime = true);
