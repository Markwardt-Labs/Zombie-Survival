namespace Markwardt.ZombieSurvival;

/// <summary>The people page: the recruited survivors with their roles, the specialists and what the base gets from them.</summary>
public sealed class PeoplePage(MenuContext context) : MenuPage(context)
{
    /// <inheritdoc/>
    public override MenuTab Tab => MenuTab.People;

    /// <inheritdoc/>
    public override Control Build()
        => Hud.BuildPeople();
}
