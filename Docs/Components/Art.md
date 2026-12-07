# Art

Every texture is painted in code and cached by `ArtLibrary`. Figures, building facades, interior props, street props, ground tiles, backdrops and fences, door sprites, icons and the manor each have their own painter, all seeded and deterministic so peers see identical visuals. Facades report their door position and height, which the city generator uses to place front doors. Streets are composed in `ZoneView`: sky, a rooftop-edged wall of tiles behind the facades, the ground bands, props, a foreground fence in front of the players and dead-end heaps at both ends.
