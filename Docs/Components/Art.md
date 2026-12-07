# Art

Every texture is painted in code and cached by `ArtLibrary`. Figures, building facades, interior props, street props, ground tiles, backdrops and fences, door sprites, icons and the manor each have their own painter, all seeded and deterministic so peers see identical visuals. Facades report their door position and height, which the city generator uses to place front doors, and the windows they painted with the storey of each, which the interior generator copies. Streets are composed in `ZoneView`: sky, a rooftop-edged wall of tiles behind the facades, the ground bands, props, a foreground fence in front of the players and dead-end heaps at both ends.

Survivors and zombies share one figure renderer. `FigureLook.Female` picks a body build (`FigureSpec.For(kind, female)`: narrower shoulders and waist, wider hips and a bust, lashes and lips); the torso is two capsules joined at a waist. `SurvivorLook` holds the player's choices and encodes to a short string for settings and the network. Zombies get a random body.

## Lighting

Nothing painted is powered: lamps, signs and windows are dark glass, so all light is dynamic. `GameWorld.Lighting` (`LightRig`) owns a `CanvasModulate` ambient driven by `DayCycle` (outdoor ambient by hour, a constant dark interior ambient) and eases between them when the player changes zone. Sky, window glass and flames use light mask 2 with a modulate of one over the ambient so they glow unaffected by it. `ZoneView.UpdateLighting` feeds the rig to the sky (`SkyView` crossfades the `SkyPhase` textures), the `RoomWindow` lights and the `FireLight` flames. Rooms seen through a doorway have their lights disabled. Players carry a cone `PointLight2D` while the flashlight is on.

Only the back wall of a room shows full door and window graphics. On the front and side walls, windows and doors are flat parts of the wall: a window is a plain dark-edged panel of glass (still lit, with bars drawn inside it when barred), and the front door is a wooden patch in the front wall strip that turns into a dark gap when open, with flat planks when barricaded (`GateStyle.WallPatch`). A street back door is likewise a flat patch of the bottom sidewalk (`GateStyle.Flush`) in a gap of the foreground fence, with no door sprite.

Living figures shade skin with warm shadows that keep its saturation (`FigureBuffer.Shade`, `FigureRenderer.SkinShadow`), unlike cloth, whose shadows shift cool; the cool shift turned light skin grey. Zombie skin keeps the cool shadows.

Facade painters record the front door leaf (`FacadeResult.DoorOpening`), and the street draws the open, broken and barricaded door over exactly that rectangle so it always lines up with the painted door. Painters never paint boards over windows or doors; a wrecked window is shattered instead.

Room windows are part of the wall: they draw at z -1, above the wall and floor paint (z -2) and below the y-sorted entities (z 0), so furniture and people standing in front of a back wall window always cover it.
