namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    // Where the action marker hovers for the things the player can act on. Each is the foot of the thing and the height of its sprite.
    private ActionAnchor SelfAnchor => ActionAnchor.Person(Local.Position);

    private static ActionAnchor PropAnchor(PlacedProp prop)
        => new(new Vector2(prop.X, prop.FootY), prop.Def.Height);

    private static ActionAnchor StreetAnchor(StreetProp prop)
        => new(prop.Position, StreetPropCatalog.Get(prop.Id).Height);

    private static ActionAnchor ContainerAnchor(ZoneInfo zone, ContainerInfo container)
        => zone.IsRoom ? PropAnchor(zone.Props[container.PropIndex]) : StreetAnchor(StreetContainers.PropOf(zone, container));
}
