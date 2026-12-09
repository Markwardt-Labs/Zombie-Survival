namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private ServiceBoard? serviceBoard;

    private string serviceReply = string.Empty;

    /// <summary>Gets who the local player talks to, or null.</summary>
    public DialogueSpeaker? ConversationSpeaker => talkSpeaker;

    /// <summary>Gets the rows of the shop, craft or services panel that is open over the talk, or null.</summary>
    public ServiceBoard? ServiceBoard => serviceBoard;

    /// <summary>Gets what the speaker said about the last row taken, shown in the panel.</summary>
    public string ServiceReply => serviceReply;

    /// <summary>Opens a panel over the talk for the action choices of some nodes of the tree of the speaker. Nothing opens without a talk.</summary>
    public void OpenServicePanel(PanelKind kind, IReadOnlyList<string> nodes)
    {
        if (talk == null || talkSpeaker == null)
        {
            return;
        }

        serviceBoard = new ServiceBoard(talk.Tree, kind, nodes, BuildDialogueContext(talkSpeaker));
        serviceReply = string.Empty;
        Hud.ShowServicePanel(talkSpeaker, kind);
    }

    /// <summary>Opens the trade panel of the trader over the talk, with the small swaps of the trader beside the deals of the stall.</summary>
    public void OpenTradePanel()
    {
        if (trader == null)
        {
            return;
        }

        serviceReply = string.Empty;
        serviceBoard = talk != null && talkSpeaker != null && talk.Tree.Find(Fx.TradeSwapsNode) != null ? new ServiceBoard(talk.Tree, PanelKind.Shop, [Fx.TradeSwapsNode], BuildDialogueContext(talkSpeaker)) : null;
        Hud.OpenTrade();
    }

    /// <summary>Takes a row of the open panel: runs the very effects of the choice it stands for, then works the rows out again and keeps what the speaker answers.</summary>
    public void TakeService(int index)
    {
        if (talk == null || talkSpeaker == null || serviceBoard == null || index < 0 || index >= serviceBoard.Entries.Count)
        {
            return;
        }

        ServiceEntry entry = serviceBoard.Entries[index];
        IReadOnlyList<DialogueEffect> effects = serviceBoard.Take(index);
        if (effects.Count == 0)
        {
            return;
        }

        RunDialogueEffects(effects);
        DialogueContext fresh = BuildDialogueContext(talkSpeaker);
        talk.Refresh(fresh);
        serviceBoard.Refresh(fresh);
        serviceReply = entry.Next != null ? serviceBoard.Say(entry.Next) : string.Empty;
        Hud.RefreshNpcPanel();
    }

    /// <summary>Works the rows of the open panel out again from the bag and the day, after something changed.</summary>
    public void RefreshService()
    {
        if (serviceBoard != null && talkSpeaker != null && talk != null)
        {
            serviceBoard.Refresh(BuildDialogueContext(talkSpeaker));
        }
    }

    /// <summary>Closes the open panel. The talk goes on at the node it was at, and a panel opened without a talk just closes.</summary>
    public void CloseNpcPanel()
    {
        serviceBoard = null;
        serviceReply = string.Empty;
        Hud.CloseNpcPanel();
        if (talk != null && talkSpeaker != null)
        {
            talk.Refresh(BuildDialogueContext(talkSpeaker));
            Hud.RefreshDialogue();
        }
    }
}
