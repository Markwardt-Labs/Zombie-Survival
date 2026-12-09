namespace Markwardt.ZombieSurvival;

/// <summary>The two corner notes of a horde: one when it can be heard coming and one when it has gone.</summary>
public static class HordeNotes
{
    /// <summary>The note when a horde is on its way.</summary>
    public static readonly string ComingText = "There are many footsteps in the distance.";

    /// <summary>The note when the horde is over.</summary>
    public static readonly string GoneText = "The footsteps in the distance are gone.";

    /// <summary>Returns the text of the note for a horde that is coming or has gone.</summary>
    public static string Text(bool coming)
        => coming ? ComingText : GoneText;

    /// <summary>Returns the note the HUD shows: a skull and the text, without a caption.</summary>
    public static HudNote Note(bool coming)
        => new("skull", null, Text(coming));
}
