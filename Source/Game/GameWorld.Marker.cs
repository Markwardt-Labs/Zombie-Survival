namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly ActionMarker marker = new();

    private ActionAnchor? heldAim;

    /// <summary>Gets what the action marker shows now, such as "Open[E] Barricade[R]", or an empty text when it is hidden.</summary>
    public string MarkerSummary => marker.Summary;

    /// <summary>Gets the action marker over the target of the current interaction.</summary>
    public ActionMarker Marker => marker;

    /// <summary>Gets or sets whether tall props stay solid whatever they hide, so an automated run can show the difference.</summary>
    public bool DebugNoFade { get; set; }

    // Puts the marker of the current interaction over its target in the zone the local player is in.
    private void UpdateActionMarker(float dt)
    {
        ZoneView view = EnsureView(Local.Zone);
        if (marker.GetParent() != view.Entities)
        {
            marker.GetParent()?.RemoveChild(marker);
            view.Entities.AddChild(marker);
        }

        marker.SetTarget(current, MarkerAllowed(current));
        // The window can show more world than the picture; the bars hide it, so the marker stays inside the 640x360 picture.
        Rect2 visible = ActionMarkerLayout.ViewOf(camera.Position + camera.Offset, CameraRules.ViewSize, camera.Zoom);
        marker.Advance(dt, visible, lighting.Ambient, Local.IsHiding ? null : OcclusionRules.Box(Local.Position, 12f, ActionMarkerLayout.FigureHeight));
        if (!DebugNoFade)
        {
            // Someone hiding is not shown, so what they hide in stays solid.
            ActionAnchor? aimed = marker.Shown && !Local.IsHiding ? current?.Anchor : null;
            // A conversation or a shop hides the marker, but whoever is talked to stays in view.
            if (Hud.AnyPanelOpen)
            {
                aimed ??= heldAim;
            }
            else
            {
                heldAim = aimed;
            }

            view.UpdateOcclusion(dt, Local.Position, aimed, visible.GetCenter().X);
        }
    }

    private bool MarkerAllowed(Interaction? interaction)
    {
        if (interaction == null || !built || !load.IsDone || Local.Dead || Hud.AnyPanelOpen || transitioning)
        {
            return false;
        }

        // The foot of a door lies on the wall between two rooms, so it is judged from a few pixels toward the player.
        return PointSeen(Local.Zone, interaction.Anchor.Foot.MoveToward(Local.Position, 6f));
    }
}
