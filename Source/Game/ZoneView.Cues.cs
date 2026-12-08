namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    private HorizonSmoke? horizonSmoke;

    /// <summary>Shows or hides the smoke on the horizon of a street, where the dead gather before an aftermath raid.</summary>
    public void SetHorizonSmoke(bool on)
    {
        if (horizonSmoke == null)
        {
            if (!on || !Zone.IsStreetLike)
            {
                return;
            }

            horizonSmoke = new HorizonSmoke(Zone.Width);
            AddChild(horizonSmoke);
            MoveChild(horizonSmoke, (skyline?.GetIndex() ?? 0) + 1);
        }

        horizonSmoke.Set(on);
    }

    /// <summary>Gets the horizon smoke of this street, or null when it was never shown.</summary>
    public HorizonSmoke? Smoke => horizonSmoke;

    /// <summary>Makes the prop of a project in this zone brighten for a moment, as the station that took part in a craft, a repair or a cure, and returns where the top of it is, or null when it does not stand here.</summary>
    public Vector2? PulseBaseProp(string project)
    {
        BaseDressed? item = baseDressed.FirstOrDefault(d => d.Spot.Project == project);
        if (item == null || !IsInstanceValid(item.Sprite))
        {
            return null;
        }

        if (!GameSettings.Current.ReduceFlashing)
        {
            Tween tween = item.Sprite.CreateTween();
            tween.TweenProperty(item.Sprite, "modulate", new Color(1.55f, 1.45f, 1.15f), 0.12f);
            tween.TweenProperty(item.Sprite, "modulate", Colors.White, 0.35f);
        }

        BasePropInfo info = item.Spot.Info;
        return new Vector2(item.Spot.Foot.X, item.Spot.SortY - info.Height);
    }

    /// <summary>Returns where the top of the prop of a project stands in this zone, or null.</summary>
    public Vector2? BasePropTop(string project)
    {
        BaseDressed? item = baseDressed.FirstOrDefault(d => d.Spot.Project == project);
        return item == null ? null : new Vector2(item.Spot.Foot.X, item.Spot.SortY - item.Spot.Info.Height);
    }
}
