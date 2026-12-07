namespace Markwardt.ZombieSurvival;

/// <summary>A named bonus a skill unlocks at a level.</summary>
public sealed record SkillPerk(SkillKind Kind, int Level, string Name, string Description);
