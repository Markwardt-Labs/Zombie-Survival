namespace Markwardt.ZombieSurvival;

/// <summary>The seven skills every player trains by doing.</summary>
public enum SkillKind
{
    Melee,
    Scavenging,
    Stealth,
    Medicine,
    Crafting,

    /// <summary>Bows, guns and thrown weapons; added in the fifth round, so it comes last.</summary>
    Marksmanship,

    /// <summary>Traps and repair kits; added in the fifth round, so it comes last.</summary>
    Mechanics,
}
