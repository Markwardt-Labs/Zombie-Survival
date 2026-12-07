# Gameplay

The city is four street strips stacked from the lower left start to the manor at the upper right. Players move left and right and into the screen along a strip, and cannot jump. They leave a street only through a building door or an alley, and every door arrives at the matching door on the other side. A door, alley or staircase is used by standing at it and pressing E; running into it does nothing.

## Interface

The HUD shows only what the survivor could know by looking: the toolbar (small, at the top center: it shows only the slots that hold something, packed and centred, so three items put the middle one at the centre of the screen), the other players' health, and the prompt of what E (or R) does where they stand. There are no health or stamina bars and no place name: being hurt shows as blood creeping in from the screen edges (none above 90 percent health, a little at 75, a decent amount at 50 and a lot at 25, kept thin so the middle of the screen stays clear; `Blood.gdshader`), plus a slight red tint over the whole view below 25 percent. There is no objective text, no arrow to the manor and no pop-up messages about loot found, damage healed, broken doors, a fallen gate or players joining. The player learns those things from the world: items appear in the bag, the weapon slot empties when it breaks, doors and the gate look broken. The only big text is the banner for reaching the manor and for finishing an upgrade.

A dead player lies where they fell under a dark red "YOU DIED" screen. There is no respawn timer: after a short delay (1.5 seconds, so a button mash does not skip the death) the Respawn button becomes active, and clicking it or pressing E brings the player back at the start (or the manor yard once the manor is reached) with half of their non-weapon items (`GameWorld.RespawnLocal`).

## Pacing

A director alternates quiet spells and small random zombie groups. Now and then a chorus of zombie roars (`SoundBank` "roar": five low, rasping synthesized throats starting one after another), heard with a screen shake and flash, warns for about seven seconds, then a horde spawns staggered along the street of the nearest player. Most hordes are small (about 10 to 20 zombies, ending after at most 110 seconds); a large horde (about 45 to 60 or more) is rare, only after the first few cycles and at most once in forty minutes. When a horde ends, a few of its zombies (a sixth, between two and six) stay in the area as ordinary wanderers and the rest gradually walk away from the players, each after its own delay, and vanish once they are well off screen. A zombie that is still chasing someone keeps chasing and leaves only after it loses them.

Chases do not last forever. Each chasing zombie builds doubt: slowly while it has no line of sight to its target (any other zone, or a wall between them) and while the target is too far to notice, a jump the first time the chase enters a zone it has not been in (going in and out of the same rooms adds nothing, so it cannot be exploited), and each swing at a shut door, which counts more for every barricade on it. Being close to the target in sight clears doubt quickly. When doubt passes a limit the zombie gives up, goes back to wandering and ignores that player unless they come very near for a few seconds. Each zombie has its own temper, and stronger zombies give up later (brutes far later, runners slightly sooner than walkers). Whatever the player does, at least a quarter of the largest group that has been chasing them (never fewer than one) keeps pursuing. The HUD never states the director phase, zombie counts or a horde warning, so players read the situation from the world. Players should shelter in a building until the horde is nearly cleared. A horde also ends after a time limit. Zombies follow players through alleys and doors; a shut door must be bashed, and barricades make that take longer, so a bunker is not safe forever.

## Buildings

Every building can be entered through its front door, and some have a back door to the street behind them. Each building has its own seeded exterior, and its inside is a larger copy of it: the same number of floors (up to four) and the same windows on each floor, spaced further apart. Each floor is one continuous space of several rooms, laid out as one row or (in about half of the buildings) two rows, a back row and a front row, so rooms connect sideways and front to back; partition walls have doorways fitted with real doors (a seeded share start open) that work like any other door: stand at one and press E to open or close it, R to barricade it or repair it when broken, X to take a barricade off; a shut door blocks the gap and cannot be closed or barricaded while someone stands in it, zombies bash a shut door in their way and walk through once it breaks (only doors to the street and stairs between floors move you elsewhere), and a staircase in a back wall joins each pair of floors (stand at it and press E to go up or down; the room name shows the floor). A building is empty, lightly infested, ambushed by hidden zombies that wake when searched or approached, or heavily infested. Rooms are furnished to suit their kind of room and building (a living room has a sofa, television and rug, a diner has booths and a counter, a warehouse has racks, pallets and a forklift), mostly with scenery that cannot be searched. Only a few pieces per floor (two to four, at least three per building) can be searched, there is no marker on them, and a search always turns up at least one item. Plain boxes only appear in storage rooms, garages and workshops.

## Manor

The manor is large and hand designed: a walled yard behind a gate on the top street, and a house of six rooms. Players deposit materials in its shared stash and buy upgrades: reinforced and fortified gate, spiked and barricaded walls, watchtower with a sentry, workshop to repair weapons, garden, fire braziers (they light the yard at night).

## Character

The survivor has a male or female body and a chosen skin, hair style and color, headwear, shirt and pants. The first Start walks through character creation; after that the Character button in the main menu and in the pause menu opens the same editor with an animated preview (idle, walk, swing, turn). Changes in game apply at once, are remembered in the settings file and are sent to the other players.

## Dead zombies

A killed zombie lies where it fell for 5 minutes (`ZombieActor.CorpseLifetime`, counted on the host) and then disappears. Bodies are never removed early because their street is far from every player, and every peer sees them until the host removes them.

## Weapons

Players start with only their fists and two bandages: short reach, a single target per punch and little knockback (`Unarmed`). Melee weapons are found as loot and break with use. There is no separate weapon slot: the bag is the toolbar, pressing a slot's number key (or Equip in the inventory) with a weapon in it takes the weapon out, pressing it again puts it away and the player uses fists, and the held slot has a lit border. Dying never gives a free weapon, and a player with none keeps punching. Sprinting burns stamina; running dry leaves the player winded until about a quarter of the stamina is back, so holding the sprint key gives repeated short bursts separated by a few seconds of walking while it recovers (`SprintGate`).

## Light and power

The city has no power, so the only lights are daylight, batteries and fire. A day lasts 12 real minutes and the game starts at 8:00. Streets and yards follow the day: bright by day, warm at dusk, dark blue with stars and a moon at night, with the sky blending between four phases. The host owns the clock and the hour is saved.

Interiors are dark at any hour and almost black at night. Their light comes from windows on outside walls, which let in as much light as it is outside (north windows also cast sun shafts), from the flashlight and from fires. Buildings vary: bedrooms and shopfronts have many windows, storage and bathrooms few, a bank vault none, cells have barred slits, churches stained glass, and ruined buildings have boarded windows.

The flashlight (F, or use it from the inventory) is a tool that burns a battery: one battery is 300 seconds of charge and a new one loads automatically when it runs out. Batteries and flashlights are loot, most common in warehouses, garages and police stations. Burning trash cans in the streets, the manor fireplace and the manor Fire Braziers are the other light sources.
