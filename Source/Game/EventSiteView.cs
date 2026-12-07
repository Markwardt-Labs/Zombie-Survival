namespace Markwardt.ZombieSurvival;

/// <summary>Draws one event site in a street, with a flare plume that sways above a supply crate or a distress signal.</summary>
public sealed partial class EventSiteView : Node2D
{
    private readonly Sprite2D? plume;

    private readonly Vector2 plumeHome;

    private float clock;

    public EventSiteView(EventSite site)
    {
        Position = site.Position;
        StreetPropDef def = StreetPropCatalog.Get(site.Prop);
        if (site.Kind != EventSiteKind.Signal)
        {
            Texture2D texture = ArtLibrary.StreetProp(site.Prop, site.Seed);
            AddChild(new Sprite2D { Texture = ArtLibrary.Shadow(Math.Max(10, def.FootWidth)), Position = new Vector2(0, -2), ZIndex = -1, Modulate = new Color(1, 1, 1, 0.8f) });
            AddChild(new Sprite2D { Texture = texture, Centered = false, Position = new Vector2(-(texture.GetWidth() / 2), -texture.GetHeight()), FlipH = site.Seed % 2 == 1 && site.Kind == EventSiteKind.Wreck });
        }

        if (site.Kind is EventSiteKind.Crate or EventSiteKind.Signal)
        {
            StreetPropDef flare = StreetPropCatalog.Get("flare_plume");
            Texture2D smoke = ArtLibrary.StreetProp("flare_plume", site.Seed);
            plumeHome = new Vector2(-(flare.Width / 2f), -flare.Height - 4f);
            plume = new Sprite2D { Texture = smoke, Centered = false, Position = plumeHome, ZIndex = 2 };
            AddChild(plume);
        }
    }

    /// <summary>Takes the plume away, as when the crate has been emptied.</summary>
    public void Quench()
        => plume?.QueueFree();

    public override void _Process(double delta)
    {
        clock += (float)delta;
        if (plume != null && IsInstanceValid(plume))
        {
            plume.Modulate = new Color(1f, 1f, 1f, 0.75f + (0.25f * MathF.Sin(clock * 3.1f)));
            plume.Position = plumeHome + new Vector2(MathF.Round(MathF.Sin(clock * 1.7f) * 1.5f), 0f);
        }
    }
}
