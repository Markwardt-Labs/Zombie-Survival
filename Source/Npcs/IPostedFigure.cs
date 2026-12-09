namespace Markwardt.ZombieSurvival;

/// <summary>The figure of a person with a post, whose node stays there while the person can be drawn away from it: fighting or running, or in a calm pose on a seat or a bed.</summary>
public interface IPostedFigure
{
    /// <summary>Gets how far from the node the person is drawn now, for what floats over their head.</summary>
    Vector2 FigureOffset { get; }

    /// <summary>Gets where the person is to be talked to: their post, or where they have fought or run to. A calm pose does not move it, since it ends when a player comes near.</summary>
    Vector2 FigureSpot { get; }
}
