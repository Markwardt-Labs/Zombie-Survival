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
}
