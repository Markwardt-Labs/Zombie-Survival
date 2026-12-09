namespace Markwardt.ZombieSurvival;

/// <summary>The pure rule for the sounds of a player's own deeds (searching, a lock, a hammer, a door, a bandage) that the other peers hear too: only a short name the sound bank makes passes, never a loop, and the host never relays anything else.</summary>
public static class OwnSoundRules
{
    private static readonly HashSet<string> quiet = ["click", "hurt", "coins", "menu_open", "menu_close"];

    /// <summary>Returns whether the name of a sound may travel to the other peers as the sound of a player's own deed.</summary>
    public static bool Passes(string name)
        => name.Length is > 0 and <= 24 && !quiet.Contains(name) && SoundBank.Has(name) && !SoundBank.IsLoop(name);
}
