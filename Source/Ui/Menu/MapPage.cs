namespace Markwardt.ZombieSurvival;

/// <summary>The map page: the known sources with the compass, the objectives, the base and the outposts, and the actions for the place the player stands in.</summary>
public sealed class MapPage(MenuContext context) : MenuPage(context)
{
    /// <inheritdoc/>
    public override MenuTab Tab => MenuTab.Map;

    /// <inheritdoc/>
    public override Control Build()
        => Hud.BuildSurvey();
}
