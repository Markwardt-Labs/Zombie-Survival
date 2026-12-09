namespace Markwardt.ZombieSurvival;

public partial class GameHud
{
    private readonly LocationNoticeQueue locationNotices = new();

    private readonly LocationNoticeView locationNotice = new();

    private float noticeTime = -1f;

    /// <summary>Gets whether the note about a new location is showing, for automated runs.</summary>
    public bool LocationNoticeShowing => locationNotice.Visible;

    /// <summary>Gets the caption of the note showing, for automated runs.</summary>
    public string LocationNoticeCaption => locationNotice.Caption;

    /// <summary>Gets the name on the note showing, for automated runs.</summary>
    public string LocationNoticeTitle => locationNotice.Title;

    /// <summary>Gets how many new locations wait for their note, for automated runs.</summary>
    public int LocationNoticesPending => locationNotices.Pending;

    /// <summary>Gets the note, for automated runs.</summary>
    public LocationNoticeView LocationNoticeNode => locationNotice;

    /// <summary>Tells the player of a location they have just learned with a short note, unless the setting is off. Notes of locations learned together wait for one another.</summary>
    public void AnnounceLocation(LocationInfo info)
    {
        if (GameSettings.Current.LocationNotices)
        {
            locationNotices.Enqueue(info.Id, info.Name, info.Id.Kind);
        }
    }

    private void BuildNotices()
        => topLeft.AddChild(locationNotice);

    // The note waits while a panel, the death screen or the loading screen is up, then carries on where it was.
    private void UpdateNotices(float dt)
    {
        bool blocked = AnyPanelOpen || death.Visible || connecting.Visible;
        if (noticeTime < 0f)
        {
            if (blocked || locationNotices.Next() is not { } next)
            {
                return;
            }

            locationNotice.Present(next, Root.Size.X);
            noticeTime = 0f;
            world.PlaySound("ping", Vector2.Zero, 0, 0.25f, true);
        }

        if (blocked)
        {
            locationNotice.SetAlpha(0f);
            return;
        }

        noticeTime += dt;
        if (noticeTime >= LocationNoticeTiming.Total)
        {
            noticeTime = -1f;
            locationNotice.SetAlpha(0f);
            return;
        }

        locationNotice.SetAlpha(LocationNoticeTiming.Alpha(noticeTime));
    }
}
