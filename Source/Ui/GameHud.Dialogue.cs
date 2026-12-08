namespace Markwardt.ZombieSurvival;

public partial class GameHud
{
    private DialoguePanel? dialogue;

    /// <summary>Gets whether a conversation box is showing.</summary>
    public bool DialogueOpen => dialogue != null;

    /// <summary>Gets the conversation box while it is open, for automated runs.</summary>
    public DialoguePanel? DialogueBox => dialogue;

    /// <summary>Shows the conversation box for a running talk, closing the game menu or any panel that was open. It is only here while the talk lasts.</summary>
    public void ShowDialogue(DialogueSession session, DialogueSpeaker speaker, Action<int> choose, Action leave)
    {
        CloseDialogue();
        ClosePanel();
        dialogue = new DialoguePanel(session, speaker, choose, leave);
        root.AddChild(dialogue);
    }

    /// <summary>Redraws the conversation box after the node or the choices changed.</summary>
    public void RefreshDialogue()
        => dialogue?.Refresh();

    /// <summary>Removes the conversation box.</summary>
    public void CloseDialogue()
    {
        if (dialogue != null)
        {
            root.RemoveChild(dialogue);
            dialogue.QueueFree();
            dialogue = null;
        }
    }
}
