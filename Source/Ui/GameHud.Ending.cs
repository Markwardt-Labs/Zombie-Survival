namespace Markwardt.ZombieSurvival;

public partial class GameHud
{
    private EndingScreen? endingScreen;

    /// <summary>Gets whether the ending is showing.</summary>
    public bool EndingOpen => endingScreen != null;

    /// <summary>Shows the epilogue over everything, with buttons to keep playing and to return to the menu.</summary>
    public void ShowEnding(Epilogue epilogue, Action keepPlaying, Action toMenu)
    {
        CloseEnding();
        ClosePanel();
        endingScreen = new EndingScreen(epilogue, keepPlaying, toMenu);
        root.AddChild(endingScreen);
    }

    /// <summary>Closes the ending.</summary>
    public void CloseEnding()
    {
        if (endingScreen != null)
        {
            root.RemoveChild(endingScreen);
            endingScreen.QueueFree();
            endingScreen = null;
        }
    }

    /// <summary>Rolls the ending to a place, from 0 to 1, for automated runs.</summary>
    public void DebugEndingScroll(float fraction)
        => endingScreen?.SeekTo(fraction);
}
