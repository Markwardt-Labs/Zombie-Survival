namespace Markwardt.ZombieSurvival;

/// <summary>What a workbench panel shows about the things it works on: the held weapon with its condition and mods, and the worn armor.</summary>
/// <param name="Item">The item id of the held weapon, or null when nothing is held.</param>
/// <param name="Name">The name of the weapon.</param>
/// <param name="Wear">How much of its condition the weapon lost, from zero to one.</param>
/// <param name="Mods">The names of the mods fitted.</param>
/// <param name="ArmorPieces">How many pieces of armor are worn.</param>
/// <param name="ArmorWear">The average share of condition the worn armor lost.</param>
public sealed record BenchModel(string? Item, string Name, float Wear, IReadOnlyList<string> Mods, int ArmorPieces, float ArmorWear)
{
    /// <summary>Reads the bench from the state of a talk.</summary>
    public static BenchModel Of(DialogueContext context)
    {
        ItemStack? held = context.Held is { } stack && stack.Def.IsWeapon ? stack : null;
        return new BenchModel(
            held?.Id,
            held?.Def.Name ?? string.Empty,
            held == null ? 0f : PlaceRules.Wear(held.Durability, ModRules.MaxDurability(held)),
            held == null ? [] : [.. ModRules.Parse(held.Mods).Select(m => ModRules.Find(m)!.Name)],
            context.ArmorWorn,
            context.ArmorWear);
    }

    /// <summary>Gets the line about the weapon: its name and condition, or what to do when nothing is held.</summary>
    public string WeaponLine
        => Item == null ? "Nothing held. Hold a weapon to work on it." : $"{Name}, {PanelText.Condition(Wear).ToLowerInvariant()}";

    /// <summary>Gets the line about the mods of the weapon.</summary>
    public string ModLine
        => Item == null ? string.Empty : Mods.Count == 0 ? $"No mods, room for {ModRules.MaxMods}" : $"{string.Join(", ", Mods)} ({Mods.Count} of {ModRules.MaxMods})";

    /// <summary>Gets the line about the armor.</summary>
    public string ArmorLine
        => ArmorPieces == 0 ? "No armor worn" : $"Armor, {PanelText.Condition(ArmorWear).ToLowerInvariant()}";
}
