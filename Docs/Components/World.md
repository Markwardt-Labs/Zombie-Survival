# World

`CityMap.Generate(seed)` builds everything from the seed, so every peer produces the same city. Streets are walkable rectangles, buildings are billboards on a base line, and blockers are rectangles for scenery. Road props never cover the middle lane, so a straight walk along a street stays possible and zombie paths stay valid.

Zombies navigate a node graph (A*) along street lanes. An intact manor gate blocks zombies but not people.

Zone 0 is outdoors; zone building id plus one is that building's interior. Interiors are drawn at their own coordinates and only the local player's zone is visible. `InteriorGenerator` picks a room program per building type, places required and optional props, containers and hiding props from the building seed. The manor uses a fixed plan.

Facade width ranges come from the facade painter, which `BuildingSizes` delegates to.
