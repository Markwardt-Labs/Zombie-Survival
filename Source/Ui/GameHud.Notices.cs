namespace Markwardt.ZombieSurvival;

public partial class GameHud
{
    private readonly LocationNoticeQueue locationNotices = new();

    private readonly Queue<HudNote> plainNotes = new();

    private readonly HudNoteView locationNotice = new();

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

    /// <summary>Gets the note, for automated runs.</summary>
    public HudNoteView LocationNoticeNode => locationNotice;

    /// <summary>Tells the player of a location they have just learned with a short note, unless the setting is off. Notes of locations learned together wait for one another.</summary>
    public void AnnounceLocation(LocationInfo info)
    {
        if (GameSettings.Current.LocationNotices)
        {
            locationNotices.Enqueue(info.Id, info.Name, info.Id.Kind);
        }
    }

    /// <summary>Tells the player something with a short note of a line of text, unless the setting is off. It shows after the notes already waiting, in the same place and with the same timing and waits for open panels in the same way. The same text is never queued twice.</summary>
    public void AnnounceNote(HudNote note)
    {
        if (GameSettings.Current.LocationNotices && plainNotes.All(n => n.Text != note.Text))
        {
            plainNotes.Enqueue(note);
        }
    }

    private void BuildNotices()
        => topLeft.AddChild(locationNotice);

    private HudNote? NextNote()
        => plainNotes.Count > 0 ? plainNotes.Dequeue() : locationNotices.Next()?.ToNote();

    // The note waits while a panel, the death screen or the loading screen is up, then carries on where it was.
    private void UpdateNotices(float dt)
    {
        bool blocked = AnyPanelOpen || death.Visible || connecting.Visible;
        if (noticeTime < 0f)
        {
            if (blocked || NextNote() is not { } next)
            {
                return;
            }

            locationNotice.Present(next, Root.Size.X);
            noticeTime = 0f;
            if (next.Chime)
            {
                world.PlaySound("ping", Vector2.Zero, 0, 0.25f, true);
            }
        }

        if (blocked)
        {
            locationNotice.SetAlpha(0f);
            return;
        }

        noticeTime += dt;
        if (noticeTime >= HudNoteTiming.Total)
        {
            noticeTime = -1f;
            locationNotice.SetAlpha(0f);
            return;
        }

        locationNotice.SetAlpha(HudNoteTiming.Alpha(noticeTime));
    }
}
