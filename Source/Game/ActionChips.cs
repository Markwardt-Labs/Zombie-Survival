namespace Markwardt.ZombieSurvival;

/// <summary>One icon of the action marker with the key that does it.</summary>
/// <param name="Icon">The picture of the action.</param>
/// <param name="Action">The input action name whose key is shown, or null when no key does it.</param>
/// <param name="Label">The words of the action without the key.</param>
/// <param name="Blocked">Whether the action cannot be done now.</param>
public sealed record ActionChip(ActionIcon Icon, string? Action, string Label, bool Blocked);

/// <summary>Works out which chips the marker of an interaction shows.</summary>
public static class ActionChips
{
    private static readonly string separator = "    ";

    /// <summary>Returns the chips of an interaction: the main action first, then one chip for each key in its second prompt.</summary>
    public static IReadOnlyList<ActionChip> Build(Interaction interaction)
    {
        string? mainKey = KeyBindings.ActionOfToken(interaction.Prompt);
        List<ActionChip> chips = [new(interaction.Icon, interaction.IsRefused ? null : mainKey, KeyBindings.WithoutToken(interaction.Prompt), interaction.IsRefused)];
        if (interaction.SecondaryPrompt == null)
        {
            return chips;
        }

        foreach (string part in interaction.SecondaryPrompt.Split(separator, StringSplitOptions.RemoveEmptyEntries))
        {
            string? key = KeyBindings.ActionOfToken(part);
            char token = part.Length > 0 ? part[0] : 'R';
            chips.Add(new ActionChip(token == 'Z' ? ActionIcons.FromPrompt(part) : ActionIcons.ForToken(token, interaction.SecondaryIcon), key, KeyBindings.WithoutToken(part), false));
        }

        return chips;
    }
}
