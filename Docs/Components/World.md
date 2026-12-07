# World

The world is a graph of zones joined by paired gates, all built from the seed by `CityMap.Generate`, so every peer gets the same world.

## Zones

- Street: a horizontal strip with a backdrop of building fronts along the top and a fence along the bottom. Nothing is walkable above or below it. Four streets stack from the start (bottom) to the manor (top).
- Yard: the manor grounds, one wide area behind the manor gate.
- Room: one room of a building. Buildings are small grids of rooms joined horizontally and vertically, not strips.

Every zone has its own coordinates, a walkable floor rectangle and blockers.

## Street chunks

A street is 6000 px wide, so its scenery is built in 512 px chunks by `ZoneView` rather than all at once. A chunk holds its ground and back wall painting, facades, gates, props, trash can fires, fence tiles and the street end heaps. `StreetChunking` picks the chunks within the screen half width plus 900 px on each side of the local player. The first update after entering a street (or a jump) builds all of them, afterwards one chunk is built per frame, and chunks more than one chunk beyond that range are freed, as are all chunks of a street the player has left. The sky and the manor frontage are always built. Actors live in the shared y sorted `Entities` node, so chunking never affects them.

## Gates

A gate sits on one edge of a zone: north and south gates are placed by x, east and west gates by y. Every gate is paired with a gate on the opposite side of another zone, at the same relative position where both zones allow it. Going out through a north gate arrives at the south gate of the next zone, so a front door in the street (north edge) arrives at the front wall of the entry room, and an alley at the top of a street arrives at the alley at the bottom of the street above.

Kinds: front doors (street to entry room), back doors (a top room to the bottom edge of the street above), room doors, alleys (street to street, no door), the manor gate and the manor house door. Gates with a door share one `DoorState` that can be open, shut, barricaded or broken.

Streets only lead out through gates on their top and bottom edges. Street props never block the middle lane, so a straight walk along a street always works.

## Traversal

Gates are never entered by walking into them: the player stands at the gate (the prompt names it, such as "Enter Marlow House" or "Climb the stairs") and presses E. On a shut, unbarricaded door E opens it and goes through; on a barricaded door E only opens it; on an open or broken door E goes through. R closes an open door, barricades a shut one or repairs a broken one. Zombies chase across zones along the shortest gate route to their target; at a shut door they stop and bash it, and an open or broken door lets them through. They can only break the manor gate from outside.

## Rooms

`InteriorGenerator` builds each building as a larger copy of its painted facade. `FacadeContext` records every window the painter draws (position, size, boarded, barred, shop display) and sorts them into storeys; the building gets that many floors (one to four). The inside is 3.5 times as wide as the facade. The width is split into one to three columns whose walls avoid the facade windows and the front door, and every floor shares those columns. A one floor building may have a back row of rooms behind the front row (a bank always puts its vault there). Total rooms are capped at eight.

The front door of the street arrives at the south wall of the entry room at the same fraction of the width as on the facade. Rooms on the ground floor follow the building program; upper floors use a pool per building kind (bedrooms and bathrooms above a house, offices above an office). Rooms are furnished from their seed, keeping the spots in front of gates clear. Neighbouring rooms on one floor are joined by doors. Each pair of floors is joined by a staircase: `StairsUp` and `StairsDown` gates, both on the north (back) wall, with no door, entered with E like any gate and drawn by `StairsVisual`. `ZoneInfo.Level` is the floor of a room. The manor uses a hand-designed plan of six rooms on one floor.

## Visibility

Inside a building only the current room is shown. Where a room door is open or broken, the neighbouring room is shown through a clipped `PeekWindow` at the doorway (a wide band for side doors, a small slice for doors on the back and front walls), dimmed and including its zombies and players. Shut doors show nothing. Windows are released when the player changes zone.

## Pathfinding

Each zone has a lazily built `NavGrid` (8 px cells, cells near blockers excluded). Zombies walk straight when the line is clear, otherwise they follow an A* route around furniture, props and wall blocks, smoothed into few waypoints and recomputed every second or when the target moves. Between zones they use the gate route; inside a zone they path to the gate's standing spot before crossing or bashing.

## Windows

The front (south) wall of each room copies the facade: every painted window of that floor becomes a room window at the same fraction of the width, so a facade with three windows on a floor has three windows inside, further apart, with the same boarded and barred state and a shape from its size (shop displays become shopfronts). A window that lands on the front door slides sideways. `WindowPlanner` gives the other outside walls windows from the seed, per building and room type (kind: small, medium, wide, tall, slit or shopfront; optionally boarded, stained or barred). Only exterior walls get windows, meaning walls with no neighbouring room on that side, and never where a gate sits or where furniture is against a north window. The manor plan places its windows by hand. `ZoneInfo.Windows` is rebuilt identically on every peer.
