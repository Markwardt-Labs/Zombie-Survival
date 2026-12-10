namespace Markwardt.ZombieSurvival;

public partial class GameHud
{
    private readonly LocationNoticeQueue locationNotices = new();

    private readonly Queue<HudNote> plainNotes = new();

    private readonly HudNoteView locationNotice = new();

    private readonly DesignDock noticeDock = new(DockAlign.Start, DockAlign.Start);

    private float noticeTime = -1f;

    /// <summary>Gets whether a small note is showing, for automated runs.</summary>
    public bool LocationNoticeShowing => locationNotice.Visible;

    /// <summary>Gets the caption of the note showing, for automated runs.</summary>
    public string LocationNoticeCaption => locationNotice.Caption;

    /// <summary>Gets the text on the note showing, for automated runs.</summary>
    public string LocationNoticeTitle => locationNotice.Title;

    /// <summary>Gets how many new locations wait for their note, for automated runs.</summary>
    public int LocationNoticesPending => locationNotices.Pending;

    /// <summary>Gets how many other notes wait to be shown, for automated runs.</summary>
    public int PlainNotesPending => plainNotes.Count;

    /// <summary>Tells the player of a location they have just learned with a short note, unless the setting is off. Notes of locations learned together wait for one another.</summary>
    public void AnnounceLocation(LocationInfo info)
    {
        if (GameSettings.Current.LocationNotices)
        {
            locationNotices.Enqueue(info.Id, info.Name, info.Id.Kind);
        }
    }

    /// <summary>Tells the player something with a short note of a line of text, unless the setting is off. It shows after the notes already waiting, in the same place and with the same timing. The same text is never queued twice.</summary>
    public void AnnounceNote(HudNote note)
    {
        if (GameSettings.Current.LocationNotices && plainNotes.All(n => n.Text != note.Text))
        {
            plainNotes.Enqueue(note);
        }
    }

    /// <summary>Tells the player that a horde can be heard coming, or that it has gone. A horde note of the other kind that still waits is dropped, because what it says is no longer so.</summary>
    public void AnnounceHorde(bool coming)
    {
        string outdated = HordeNotes.Text(!coming);
        HudNote[] waiting = [.. plainNotes.Where(n => n.Text != outdated)];
        plainNotes.Clear();
        foreach (HudNote note in waiting)
        {
            plainNotes.Enqueue(note);
        }

        AnnounceNote(HordeNotes.Note(coming));
    }

    private void BuildNotices()
    {
        noticeDock.AddChild(locationNotice);
        root.AddChild(noticeDock);
    }

    private HudNote? NextNote()
        => plainNotes.Count > 0 ? plainNotes.Dequeue() : locationNotices.Next()?.ToNote();

    // What a conversation, a shop or the menu teaches is said at once, over them. The note waits only for the screens that
    // take over the view (pause, ending, death and loading), then carries on where it was.
    private void UpdateNotices(float dt)
    {
        LayerNotice();
        bool blocked = pauseMenu != null || endingScreen != null || death.Visible || connecting.Visible;
        if (noticeTime < 0f)
        {
            if (blocked || NextNote() is not { } next)
            {
                return;
            }

            locationNotice.Present(next, Root.Size.X);
            noticeTime = 0f;
        }

        if (blocked)
        {
            locationNotice.SetAlpha(0f);
            return;
        }

        bool covered = npcPanel != null || menu != null || openPanel != null;
        // The panel's rectangle is in view units; the note sits in interface units.
        Rect2 shown = PanelRect;
        float toInterface = root.Size.X / Math.Max(1f, root.GetViewportRect().Size.X);
        locationNotice.Position = HudNoteLayout.Place(new Rect2(shown.Position * toInterface, shown.Size * toInterface), covered, root.Size.Y, locationNotice.Size);
        noticeTime += dt;
        if (noticeTime >= HudNoteTiming.Total)
        {
            noticeTime = -1f;
            locationNotice.SetAlpha(0f);
            return;
        }

        locationNotice.SetAlpha(HudNoteTiming.Alpha(noticeTime));
    }

    // Panels are added above the screen effects, so the note is raised over an open panel and put back under the fades after.
    private void LayerNotice()
    {
        if (dialogue != null || npcPanel != null || menu != null || openPanel != null)
        {
            if (noticeDock.GetIndex() < root.GetChildCount() - 1)
            {
                noticeDock.MoveToFront();
            }
        }
        else if (noticeDock.GetIndex() > flash.GetIndex())
        {
            root.MoveChild(noticeDock, flash.GetIndex());
        }
    }
}
