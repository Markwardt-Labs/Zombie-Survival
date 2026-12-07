namespace Markwardt.ZombieSurvival;

/// <summary>One of the hand written notes hidden in the city.</summary>
public sealed record NoteDef(int Index, string Id, string Title, string Text, NoteKind Kind);
