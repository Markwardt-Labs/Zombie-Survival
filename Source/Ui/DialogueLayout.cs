namespace Markwardt.ZombieSurvival;

/// <summary>Pure sizing rules of the conversation box.</summary>
public static class DialogueLayout
{
    /// <summary>Returns the width of the text column: as wide as the room allows once the portrait and borders (<paramref name="chrome"/>) are taken out, never above the widest or below the narrowest.</summary>
    public static float TextWidth(float room, float chrome, float widest, float narrowest)
        => MathF.Floor(Math.Clamp(room - chrome, narrowest, widest));
}
