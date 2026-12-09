namespace Markwardt.ZombieSurvival;

/// <summary>Pure sizing rules of the pause screen.</summary>
public static class PauseLayout
{
    /// <summary>The space kept free around the pause frame.</summary>
    public static readonly float Margin = 10f;

    /// <summary>The smallest scale at which the key list is still worth showing; under it the list goes and the buttons keep their size.</summary>
    public static readonly float HintsMinimumScale = 0.92f;

    /// <summary>Chooses whether the key list shows and the scale of the frame for an interface of a size, given the size the frame wants with and without the list. The scale never exceeds one.</summary>
    public static (bool Hints, float Scale) Choose(Vector2 logical, Vector2 withHints, Vector2 without)
    {
        float full = UiScale.PanelScale(withHints, logical, 1f, Margin * 2f);
        if (withHints.X > without.X && full >= HintsMinimumScale)
        {
            return (true, full);
        }

        return (false, UiScale.PanelScale(without, logical, 1f, Margin * 2f));
    }

    /// <summary>Returns the text a button of the pause screen shows once the game was saved, and the one it shows before.</summary>
    public static string SaveLabel(bool saved)
        => saved ? "Game saved" : "Save game";

    /// <summary>Returns the line under the question of the leave confirmation: a host's game is saved first, a guest simply leaves.</summary>
    public static string LeaveText(bool host)
        => host ? "Your game is saved first." : "You leave the host's game.";
}
