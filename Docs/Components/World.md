# World

The world is a graph of zones joined by paired gates, all built from the seed by `CityMap.Generate`, so every peer gets the same world.

## Zones

- Street: a horizontal strip with a backdrop of building fronts along the top and a fence along the bottom. Nothing is walkable above or below it. Four streets stack from the start (bottom) to the manor (top).
- Yard: the manor grounds, one wide area behind the manor gate.
- Room: one room of a building. Buildings are small grids of rooms joined horizontally and vertically, not strips.

Every zone has its own coordinates, a walkable floor rectangle and blockers.

## Gates

A gate sits on one edge of a zone: north and south gates are placed by x, east and west gates by y. Every gate is paired with a gate on the opposite side of another zone, at the same relative position where both zones allow it. Going out through a north gate arrives at the south gate of the next zone, so a front door in the street (north edge) arrives at the front wall of the entry room, and an alley at the top of a street arrives at the alley at the bottom of the street above.

Kinds: front doors (street to entry room), back doors (a top room to the bottom edge of the street above), room doors, alleys (street to street, no door), the manor gate and the manor house door. Gates with a door share one `DoorState` that can be open, shut, barricaded or broken.

Streets only lead out through gates on their top and bottom edges. Street props never block the middle lane, so a straight walk along a street always works.

## Traversal

Walking into an open gate goes through it. Walking into a shut, unbarricaded door opens it first. E opens or closes a door and R barricades or repairs it. Zombies chase across zones along the shortest gate route to their target; at a shut door they stop and bash it, and an open or broken door lets them through. They can only break the manor gate from outside.

## Rooms

`InteriorGenerator` picks a room program per building type, lays the rooms on a one or two row grid, links neighbours, and furnishes each room from its seed while keeping the spots in front of gates clear. The manor uses a hand-designed plan of six rooms.

## Visibility

Inside a building only the current room is shown. Where a room door is open or broken, the neighbouring room is shown through a clipped `PeekWindow` at the doorway (a wide band for side doors, a small slice for doors on the back and front walls), dimmed and including its zombies and players. Shut doors show nothing. Windows are released when the player changes zone.

## Pathfinding

Each zone has a lazily built `NavGrid` (8 px cells, cells near blockers excluded). Zombies walk straight when the line is clear, otherwise they follow an A* route around furniture, props and wall blocks, smoothed into few waypoints and recomputed every second or when the target moves. Between zones they use the gate route; inside a zone they path to the gate's standing spot before crossing or bashing.

## Windows

`WindowPlanner` gives each room windows from its seed, per building and room type (kind: small, medium, wide, tall, slit or shopfront; optionally boarded, stained or barred). Only exterior walls get windows, meaning walls with no neighbouring grid cell on that side, and never where a gate sits or where furniture is against a north window. The manor plan places its windows by hand. `ZoneInfo.Windows` is rebuilt identically on every peer.
