# Mechanic visuals audit

Every mechanic is checked for what the player can see in the world (a sprite, prop, animation, effect, marker, light or figure change) as opposed to only a menu line, number, journal line, sound or invisible rule. The data is `Source/Core/MechanicVisuals.cs`; `MechanicVisualTests` keeps ids unique, Visible entries described and named types real, guards against non-diegetic effects, and holds the Missing count at or under `MechanicVisuals.ExpectedMissingCeiling`. Every entry is Visible.

The game is immersive, so the registry holds only what a person in the fiction could see, apart from the accepted interface (action marker, compass, blood vignette, corner notes, menus). Noise, experience, discovery and standing have no effect of their own in the world: sound, the chime or the journal carries them. Loud ground only throws up what really lies under the foot (splashes, stones, rust, grit).

How state shows:

- Health: wound marks on zombies and people, a stoop on a badly hurt person, drips and a soaked patch while something bleeds.
- Zombies: notice stages, guardians and hunted targets in chain, boss blows telegraphed by the figure, and the health and speed of each campaign group as gnarls of hide and dark veins.
- Raiders without their leader run, waver (sweat and stoop) or rage (flushed, snorting).
- Doors: boards crack and arms reach through them; a bare door splits and breaks open.
- Amounts and deadlines: a request candle burns down (with a sickbed for a medicine request; at the base, at an outpost keeper's post, or on a party member's hip), a candle by the job board for each job with no site marker (and in an escorted walker's lantern), a downed party member's blood, breathing, bandage and slow rise over their 60 seconds (the same course in 20 seconds for a knocked down specialist, and lying, licking and propping up over 40 for a hurt dog), a tripwire hanging slack while it re-arms, a bedroll left rumpled until it rests its owner again, a lab still fills with research, a braced piece of furniture cracks and jumps as its door weakens, and a watch job piles up sandbags while counting jobs are chalked over the job board.
- Reputation is pinned to the job board as ribbons, a snapped lockpick lies in two on the floor, and whoever walks behind a pushed handcart puts their arms to it.
- Things used up: a place's goods whose daily deals are made leave its counter, searched containers, picked forage, stripped wrecks with their parts lying by them, emptied event crates and bags, burnt out flares, campfires burning down to embers, rattled tripwires.
- Carried and temporary strength: rested (sweat band), steady (keepsake on a cord), a medic's dressing, and the weather gear of the bag (poncho, umbrella, winter coat, thermos, canteen) worn while that weather is over the player.
- What a figure is made of (`FigureKit`): carried gear that works while carried (gloves, boots, felt socks, waders, medic's bag, tool roll, whetstone, grip wrap, cook pot, camp stove, recipe cards, hand warmers in a cold snap), one mark per skill from level 3 (its first perk) with a second at level 8, a purple sash for a skill at level 10, the researched serum (a plaster, then dark veins), and gashes and a split helmet once worn armor is nearly through.
- Survivors: one whose trade matches the job works in that trade's clothes, a loyal one wears a gold neckerchief and works faster, and a party member who missed a meal walks hunched and asks for food.
- Specialists: each keeps a piece at the base for what they add to its numbers (a dose rack, a rigged cold box, charges and a plunger, a route map).
- Projects that make goods: what they make waits beside them, more as the stock grows.
- Places: a stool beside the keeper holds the waiting welcome parcel, a mug for trust and two for a friend, the goods trust opened and a named weapon; a cloth covers a service that is not open yet.
- Wild dogs: head, hackles, teeth and a tremble warn before a charge; fear shows as a flat run and loss as bodies in their blood; thrown food lies where it lands with the pack head down over it; a searched den is left with its bag flat and open.
- Hands at work: a throw swings an empty arm and the thing flies in its own shape; a reload feeds the ammunition in and drops the empty magazine or cases; barricading, repairing, taking boards off and building swing a hammer or crowbar; a player by a fire sits on a log, and one who talks stands facing the speaker. A craft that keeps a material leaves the spare piece beside the finished item on the station.
- A blow on a player sprays blood as it does on anyone else.
- Rest and recovery: a figure bends over the bed it rests on; the infirmary leaves litter where someone was patched up and they wear a dressing for a while.
- Places that are yours or change: belongings by the bed or bedroll each player wakes at, open job slips on the board, a trader packing up before leaving.
- Co-op: the above come from state the host syncs (snapshot bits, event and campfire lists, door state) or from each peer's own work byte, so every machine shows them.

Without a figure or prop on purpose:

- Skill levels below the first mark, recipe cards, and weak per level bonuses between the marks.
- A scientist's, scout's and the like effects show as the piece they keep at the base, not at the moment a roll uses them.
- Dropping an item deletes it, so there are no ground item pictures.
- The player has no morale meter. Hunger, thirst, tiredness and warmth have no bars on the HUD: the figure, its voice and the screen edges show them, and the Character page has the meters (`Docs/Components/Survival.md`).
