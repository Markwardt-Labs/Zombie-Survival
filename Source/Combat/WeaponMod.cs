namespace Markwardt.ZombieSurvival;

/// <summary>An attachment or treatment that can be fitted to a weapon at the base workbench.</summary>
public sealed record WeaponMod
{
    /// <summary>Gets the stable id stored in the weapon's mod list.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the name shown in the Modify tab.</summary>
    public required string Name { get; init; }

    /// <summary>Gets a short line about what the mod does.</summary>
    public required string Description { get; init; }

    /// <summary>Gets the items taken from the bag when the mod is fitted.</summary>
    public required Dictionary<string, int> Cost { get; init; }

    /// <summary>Gets whether the mod fits melee weapons.</summary>
    public bool Melee { get; init; }

    /// <summary>Gets whether the mod fits firearms and bows.</summary>
    public bool Ranged { get; init; }

    /// <summary>Gets the base project that must be built, or null when any base can do it.</summary>
    public string? Station { get; init; }
}
