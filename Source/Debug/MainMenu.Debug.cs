namespace Markwardt.ZombieSurvival;

public partial class MainMenu
{
    /// <summary>Opens the character editor, for automated runs.</summary>
    public void DebugOpenCharacter()
        => OpenCharacter(CloseDialog, false);
}
