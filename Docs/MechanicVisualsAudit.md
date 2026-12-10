# Mechanic visuals audit

Every mechanic is checked for what the player can see in the world (a sprite, prop, animation, effect, marker, light or figure change) as opposed to only a menu line, number, journal line, sound or invisible rule. The data is `Source/Core/MechanicVisuals.cs`; `MechanicVisualTests` keeps ids unique, Visible entries described and named types real, guards against non-diegetic effects, and holds the Missing count at or under `MechanicVisuals.ExpectedMissingCeiling`. Every entry is Visible.

The game is immersive, so the registry holds only what a person in the fiction could see, apart from the accepted interface (action marker, compass, blood vignette, corner notes, menus). Noise, experience, discovery and standing have no effect of their own in the world: sound, the chime or the journal carries them.

How state shows:

- Health: wound marks on zombies and people, a stoop on a badly hurt person, drips and a soaked patch while something bleeds.
- Zombies: notice stages, guardians and hunted targets in chain, boss blows telegraphed by the figure.
- Doors: boards crack and arms reach through them; a bare door splits and breaks open.
- Things used up: searched containers, picked forage, stripped wrecks with their parts lying by them, emptied event crates and bags, burnt out flares, campfires burning down to embers, rattled tripwires.
- Carried and temporary strength: rested (sweat band), steady (keepsake on a cord), a medic's dressing, and the weather gear of the bag (poncho, umbrella, winter coat, thermos, canteen) worn while that weather is over the player.
- Places that are yours or change: belongings by the bed or bedroll each player wakes at, open job slips on the board, a trader packing up before leaving.
- Co-op: the above come from state the host syncs (snapshot bits, event and campfire lists, door state) or from each peer's own work byte, so every machine shows them.

Without a figure or prop on purpose:

- Researched zombie powers show as specimen jars over the lab bench, skills only through what they let a player do.
- Passive bag gear that has nothing to do with weather (gloves, boots, medic's bag, tool roll, whetstone) is not drawn on the figure.
- Dropping an item deletes it, so there are no ground item pictures.
- The player has no hunger, thirst, fatigue or morale meter.
