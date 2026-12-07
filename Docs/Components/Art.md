# Art

Every texture is painted in code and cached by `ArtLibrary`. Figures, building facades, interior props, street props, ground tiles, backdrops and fences, door sprites, icons and the manor each have their own painter, all seeded and deterministic so peers see identical visuals. Facades report their door position and height, which the city generator uses to place front doors, and the windows they painted with the storey of each, which the interior generator copies. Interior props are painted by `InteriorArt`, which merges the base painters with `ResidentialDecor`, `OfficeLobbyDecor`, `ShopBarDecor`, `InstitutionDecor` and `IndustrialDecor`, one painter per prop id. Streets are composed in `ZoneView`: sky, a rooftop-edged wall of tiles behind the facades, the ground bands, props, a foreground fence in front of the players and dead-end heaps at both ends.

Survivors and zombies share one figure renderer. `FigureLook.Female` picks a body build (`FigureSpec.For(kind, female)`: narrower shoulders and waist, wider hips and a bust, lashes and lips); the torso is two capsules joined at a waist. `SurvivorLook` holds the player's choices and encodes to a short string for settings and the network. Zombies get a random body.

## Lighting

Nothing painted is powered: lamps, signs and windows are dark glass, so all light is dynamic. `GameWorld.Lighting` (`LightRig`) owns a `CanvasModulate` ambient driven by `DayCycle` (outdoor ambient by hour, an interior ambient that is dim by day and nearly black at night) and eases between them when the player changes zone. Sky, window glass and flames use light mask 2 with a modulate of one over the ambient so they glow unaffected by it. `ZoneView.UpdateLighting` feeds the rig to the sky (`SkyView` crossfades the `SkyPhase` textures), the `RoomWindow` lights and the `FireLight` flames. Rooms seen through a doorway have their lights disabled. Players carry a cone `PointLight2D` while the flashlight is on.

Only the back wall of a room shows full door and window graphics. On the front and side walls, windows and doors are flat parts of the wall: a window is a plain dark-edged panel of glass (still lit, with bars drawn inside it when barred), and the front door is a wooden patch in the front wall strip that turns into a dark gap when open, with flat planks when barricaded (`GateStyle.WallPatch`). A street back door is likewise a flat patch of the bottom sidewalk (`GateStyle.Flush`) in a gap of the foreground fence, with no door sprite.

Living figures shade skin with warm shadows that keep its saturation (`FigureBuffer.Shade`, `FigureRenderer.SkinShadow`), unlike cloth, whose shadows shift cool; the cool shift turned light skin grey. Zombie skin keeps the cool shadows.

Facade painters record the front door leaf (`FacadeResult.DoorOpening`), and the street draws the open, broken and barricaded door over exactly that rectangle so it always lines up with the painted door. Painters never paint boards over windows or doors; a wrecked window is shattered instead.

Room windows are part of the wall: they draw at z -1, above the wall and floor paint (z -2) and below the y-sorted entities (z 0), so furniture and people standing in front of a back wall window always cover it.

Facade painters cover low shops and houses and tall city fronts: `Tenement` (4 or 5 storey brick walk-up, sometimes with a shop at street level), `Brownstone` (stone townhouse with a high stoop), `Highrise` (5 to 7 storey glass and concrete tower, up to 224 px tall so its crown can leave the top of the screen), `Theater` (marquee and poster cases) and `Hardware`. Only the lowest four storeys have rooms behind them; higher windows are painted only.

Behind the facades, `SkylineView` draws two ranks of crisp hazy towers (grey shapes tinted by the time of day and unaffected by the scene ambient, like the sky) so the gaps above low roofs show a dense city.

Every alley has an `AlleyStyle` chosen from the city seed and its gate pair: wall material (dark brick, concrete block, stucco, painted brick), junk on the left wall (dumpster, bins, cart and tires, sofa), fixtures on the right (fire escape and crates, pallets and gas cylinders, laundry lines, scaffold), what hangs overhead (brick lintel, steel beam, corrugated roof, banner), how the far end closes (street, chain gate, courtyard trees, half lowered shutter), the daylight color and the ground. The opening seen from the street above and the fence gap seen from the street below share the style of their alley.
