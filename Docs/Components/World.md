# World

The world is a graph of zones joined by paired gates, all built from the seed by `CityMap.Generate`, so every peer gets the same world.

## Zones

- Street: a horizontal strip with a backdrop of building fronts along the top and a fence along the bottom. Nothing is walkable above or below it. Four streets stack from the start (bottom) to the manor (top). `CityMap` lays each street out as dense city blocks: buildings stand wall to wall with no empty lots, because each stretch between two planned alleys (or the street end, or the manor) is filled exactly with buildings of random kinds. The mix favours city buildings (tenements, brownstones, towers, offices, shops) over suburban houses, and a building is unlikely to stand beside one of its own kind (`NeighbourFactor`), so a block mixes tall and low fronts. Streets are meant to be walked sideways, so links between them are rare: each pair of neighbouring streets is joined by exactly two alleys (one in each half of the street, `PlanAlleys`) and by a back door in only about one building in ten. An alley is a 72 px opening (`CityMap.AlleyWidth`) between two buildings whose walls touch its pillars. Facade images have a few empty pixels on each side that differ by painter (`FacadePainter.WallInset`), so neighbouring images overlap by those margins and the walls, not the images, touch (`BuildingInfo.WallWidth`).
- Yard: the manor grounds, one wide area behind the manor gate.
- Room: one floor of a building. A floor is one zone holding several rooms side by side; floors are separate zones joined by stairs.

Every zone has its own coordinates, a walkable floor rectangle and blockers.

## Street chunks

A street is 6000 px wide, so its scenery is built in 512 px chunks by `ZoneView` rather than all at once. A chunk holds its ground and back wall painting, facades, gates, props, trash can fires, fence tiles and the street end heaps. `StreetChunking` picks the chunks within the screen half width plus 900 px on each side of the local player. The first update after entering a street (or a jump) builds all of them, afterwards one chunk is built per frame, and chunks more than one chunk beyond that range are freed, as are all chunks of a street the player has left. The sky and the manor frontage are always built. Actors live in the shared y sorted `Entities` node, so chunking never affects them.

## Gates

A gate sits on one edge of a zone: north and south gates are placed by x, east and west gates by y. Every gate is paired with a gate on the opposite side of another zone, at the same relative position where both zones allow it. Going out through a north gate arrives at the south gate of the next zone, so a front door in the street (north edge) arrives at the front wall of the entry room, and an alley at the top of a street arrives at the alley at the bottom of the street above.

Kinds: front doors (street to entry room), back doors (the back wall of the ground floor to the bottom edge of the street above), stairs between floors, alleys (street to street, no door), the manor gate and the manor house door. Gates with a door share one `DoorState` that can be open, shut, barricaded or broken.

Streets only lead out through gates on their top and bottom edges. Street props never block the middle lane, so a straight walk along a street always works.

## Traversal

Gates are never entered by walking into them: the player stands at the gate (the prompt names it, such as "Enter Marlow House" or "Climb the stairs") and presses E. On a shut, unbarricaded door E opens it and goes through; on a barricaded door E only opens it; on an open or broken door E goes through. R closes an open door, barricades a shut one or repairs a broken one. X takes one barricade off a door that is not broken and gives back its 2 planks; the door loses the health that barricade added, so it cannot be used to mend a damaged door, and a broken door keeps its wreckage. Barricades are only ever drawn for a real barricade level: facades and windows never carry painted boards, and a door is painted shut (never ajar), so what shows on a door is its real state. Zombies chase across zones along the shortest gate route to their target; at a shut door they stop and bash it, and an open or broken door lets them through. They can only break the manor gate from outside.

## Rooms

`InteriorGenerator` builds each building as a larger copy of its painted facade. `FacadeContext` records every window the painter draws (position, size, boarded, barred, shop display) and sorts them into storeys; the building gets that many floors (one to four). The inside is 3.5 times as wide as the facade. Each floor is one zone as wide as that, split into `RoomSection`s whose partition walls avoid the facade windows and the front door; every floor shares the same layout. A building is either one row of one to four rooms or (55% of buildings) two rows of one to three columns: the back row (`Row` 0) has the back wall, north windows, wall props and the stairs and back door, the front row (`Row` 1) has the front wall, the front door and front windows, and a cross partition per column separates the rows. Side windows are placed on the outer sections of either row. Rooms of a floor are never separate zones: a vertical partition is a wall at a boundary x with a `Doorway` gap (56 px wide, at a random depth within its row) and blockers on both sides of the gap, and a cross partition is a `Horizontal` doorway in a wall at a y between rows, so people and zombies simply walk through it, with no door and no teleport. Teleporting only happens between zones: street and building, street and street, floor and floor. `ZoneView` draws each section with its own wall and floor art, a lighter threshold across the doorway and the vertical partition as tall `WallSlice`s sorted by depth with the door frame on the slices beside the gap, and cross partitions as low cutaway `CrossWall` pieces (so the back row stays visible) with jamb posts at the gap.

The front door of the street arrives at the south wall of the ground floor at the same x as on the facade. Sections of the ground floor follow the building program (the entry section first, a bank's vault in a section with no front window); upper floors use a pool per building kind (bedrooms and bathrooms above a house, offices above an office). Sections are furnished from their seed, keeping the spots in front of gates and doorways clear. Each pair of floors is joined by a staircase: `StairsUp` and `StairsDown` gates, both on the north (back) wall, with no door, entered with E like any gate and drawn by `StairsVisual`. `ZoneInfo.Level` is the floor. The manor uses a hand-designed plan of two floors with three rooms each (kitchen, hall and dining room below; study, bedroom and workshop above).

## Pathfinding

Each zone has a lazily built `NavGrid` (8 px cells, cells near blockers excluded). Zombies walk straight when the line is clear, otherwise they follow an A* route around furniture, props and wall blocks, smoothed into few waypoints and recomputed every second or when the target moves. Between zones they use the gate route; inside a zone they path to the gate's standing spot before crossing or bashing.

## Windows

The front (south) wall of each floor copies the facade: every painted window of that floor becomes a room window at the same fraction of the width, so a facade with three windows on a floor has three windows inside, further apart, with the same boarded and barred state and a shape from its size (shop displays become shopfronts). A window that lands on the front door slides sideways. `WindowPlanner` gives the other outside walls windows from the seed, per building and room type (kind: small, medium, wide, tall, slit or shopfront; optionally boarded, stained or barred). Only exterior walls get windows (the back wall, the front wall and the two end walls of a floor, and the end rooms for the sides), and never where a gate sits or where furniture is against a north window. The manor plan places its windows by hand. `ZoneInfo.Windows` is rebuilt identically on every peer.
