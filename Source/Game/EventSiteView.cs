namespace Markwardt.ZombieSurvival;

/// <summary>Draws one event site in a street, with a flare plume that sways above a supply crate or a distress signal.</summary>
public sealed partial class EventSiteView : Node2D
{
    private readonly Sprite2D? plume;

    private readonly Vector2 plumeHome;

    private float clock;

    private readonly EventSite site;

    private readonly Sprite2D? body;

    private bool shownOpened;

    public EventSiteView(EventSite site)
    {
        this.site = site;
        Position = site.Position;
        StreetPropDef def = StreetPropCatalog.Get(site.Prop);
        if (site.Kind != EventSiteKind.Signal)
        {
            Texture2D texture = ArtLibrary.StreetProp(site.Prop, site.Seed);
            AddChild(new Sprite2D { Texture = ArtLibrary.Shadow(Math.Max(10, def.FootWidth)), Position = new Vector2(0, -2), ZIndex = -1, Modulate = new Color(1, 1, 1, 0.8f) });
            body = new Sprite2D { Texture = texture, Centered = false, Position = new Vector2(-(texture.GetWidth() / 2), -texture.GetHeight()), FlipH = site.Seed % 2 == 1 && site.Kind == EventSiteKind.Wreck };
            AddChild(body);
            if (SignalRules.Falls(site.Kind, site.Seed))
            {
                AddChild(new DropVisual(site, body));
            }
        }

        if (site.Kind is EventSiteKind.Crate or EventSiteKind.Signal)
        {
            StreetPropDef flare = StreetPropCatalog.Get("flare_plume");
            Texture2D smoke = ArtLibrary.StreetProp("flare_plume", site.Seed);
            plumeHome = new Vector2(-(flare.Width / 2f), -flare.Height - 4f);
            plume = new Sprite2D { Texture = smoke, Centered = false, Position = plumeHome, ZIndex = 2 };
            // The flare burning at the foot of its smoke throws a red light until it is spent.
            plume.AddChild(new PointLight2D { Texture = LightTextures.Radial, TextureScale = 1.4f, Color = new Color(1f, 0.3f, 0.22f), Energy = 0.9f, Position = new Vector2(flare.Width / 2f, flare.Height - 4f) });
            AddChild(plume);
        }
    }

    /// <summary>Gets whether the site is drawn as opened: an emptied crate or bag, or a flare that has gone out.</summary>
    public bool ShowsOpened => shownOpened;

    public override void _Process(double delta)
    {
        if (site.Opened && !shownOpened)
        {
            ShowOpened();
        }

        clock += (float)delta;
        if (plume != null && IsInstanceValid(plume))
        {
            // A crate in the air has not lit its marker yet.
            plume.Visible = !shownOpened && !site.Falling;
            plume.Modulate = new Color(1f, 1f, 1f, 0.75f + (0.25f * MathF.Sin(clock * 3.1f)));
            plume.Position = plumeHome + new Vector2(MathF.Round(MathF.Sin(clock * 1.7f) * 1.5f), 0f);
        }
    }

    // The same on every machine, from the opened flag of the site: the flare is spent and what was opened stands open.
    private void ShowOpened()
    {
        shownOpened = true;
        if (plume != null)
        {
            plume.Visible = false;
        }

        if (body == null || site.Kind is not (EventSiteKind.Crate or EventSiteKind.Cargo))
        {
            return;
        }

        if (site.Prop == "supply_crate")
        {
            body.Texture = ContainerStateArt.OpenedSupplyCrate(new Vector2I(body.Texture.GetWidth(), body.Texture.GetHeight()));
            return;
        }

        // Dropped bags and suitcases hang open like any searched one on the street.
        ContainerOpening opening = ContainerLooks.OpeningOf(ContainerKind.Luggage);
        Texture2D overlay = ContainerStateArt.Opened($"site:{site.Prop}:{site.Seed % 4}", ContainerKind.Luggage, body.Texture);
        AddChild(new Sprite2D { Texture = overlay, Centered = false, Position = body.Position + new Vector2(-ContainerLooks.Pad(opening), -ContainerLooks.Lift(opening)) });
        body.Modulate = ContainerLooks.SearchedTint;
    }
}
