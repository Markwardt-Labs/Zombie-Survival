namespace Markwardt.ZombieSurvival;

/// <summary>Which piece of furniture would be pushed against a door, on which side of it, and where it would end up.</summary>
/// <param name="Zone">The room the door and the furniture are in.</param>
/// <param name="Prop">The furniture.</param>
/// <param name="Side">The side of a doorway the furniture stands on, minus one or one; always one for doors to the street.</param>
/// <param name="X">The x of the middle of the furniture when it is in place.</param>
/// <param name="FootY">The y of the foot of the furniture when it is in place.</param>
public sealed record BracePlan(ZoneInfo Zone, PlacedProp Prop, int Side, float X, float FootY)
{
    /// <summary>Gets the ground the furniture blocks once it is in place, in the same shape the generator uses for a prop.</summary>
    public Rect2 Block => BraceGeometry.Block(Prop.Def, X, FootY);
}
