# Street encounters

Small repeatable vignettes on the sidewalks of the streets. Each kind is a stateless class in `Source/Encounters/` implementing `IEncounter` (plan, interact, act, tick, draw, animate), listed in `EncounterRegistry`. State is only flags in the shared searched set, so saves and late joiners work without extra data.

## Planning

Encounter weights follow the same district rules as street props: a find whose prop is not allowed in a district by `StreetPropContext` has weight 0 there, and the flooded underpass (boat hull) stands only on the Waterfront, the well only in Old Town, and the kids' fort, bee boxes, garden shed, picnic blanket, bake sale and soup cart only in the districts where a table, a tent or a cart makes sense (the soup cart and bake sale never in Military or Industrial).

`EncounterPlanner.Plan(city)` is pure and seeded. For every street zone it lays about one encounter per 1200 px, between 460 px from either end and, on the main street, short of the manor. A slot tries up to 24 x positions, each with a weighted kind (`IEncounter.Weight(district)`, kinds already used in the zone count 0.3 and kinds not yet seen in the city count 6 times, so every kind turns up) and up to 6 layouts. Kinds with vehicles (Traveler, Roadblock, Radio, Looters, Soldier) stand on the near edge of the road above the lane, the others on the sidewalk. Every piece that is a blocking prop, and every painted piece with a contact shadow except the dog, blocks (`EncounterBlockers`, applied by `GameWorld.RefreshEncounterBlocks` whenever the state changes), and a layout is refused when a blocker covers a spot or a gate arrival. `EncounterSite.Accepts` keeps every piece on the floor above the lane (never in the lane band), clear of blocking street props, the anchor and spots 44 px from building doors and gates and 110 px from rubble, and every interaction spot standable (`CanStand`, so reachable by the NavGrid). It also builds a navigation grid with the blockers of the closed and the opened state added and refuses the layout when the spots and the door standing points no longer lie in one region, so no state of the encounter shuts a door into a pocket. Only the spots must share one region; a gate counts only when it stood in the spots' region before the layout, so a street cut by rubble heaps (Medical) still plans encounters. The city keeps the plan as `CityMap.PlannedEncounters`. Tests check the plans are the same for a seed, never block the lane and every kind appears.

A layout is only checked against the foot of each prop, so `StagedGround` (worked out from the finished city, the same on every machine, renumbering nothing) settles what is drawn through a staged piece. Small clutter a piece stands on or in front of (a bush under a bus, a bollard through a jeep) is not drawn and its blocker goes, as does a middling piece (a row of queue posts) that a wider one covers all but whole; containers, live cars, wrecks, lamps, fires, loop sources, lairs and hiding places always stay. A container a piece would swallow, and a small piece that would vanish behind a prop that stays, are sorted forward so both are seen.

## State and sync

Keys are `enc:zone:index` (done) and `enc:zone:index:flag` (steps such as `open` or `sealed`), stored in `searchedSet` next to container searches; `EncounterKeys` builds and parses them and `PlayStat.Searched` ignores them. The host applies every step (`HostEncounterAct`): clients send `RpcEncounterAct`, the host checks and pays out, then broadcasts `RpcEncounterFlag` (and `RpcEncounterBark`, `RpcEncounterReveal`). Items an action asks for leave the bag first and are given back if the host refuses. `EncounterView` redraws a zone's pieces when the state version changes; hazards (gas cloud, live cable) are applied locally by each machine from the shared clock.

## Kinds

- Traveler: asks for 2 medicine or a can of food, pays with a map fragment (reveals a source) or a stash.
- Roadblock: car barricade with a dead fuse box; throw the breaker crate 180 to 240 px away, then open the barricade for a cache.
- Dog in a pen: hold E 4 s at the latch for food and a flavour stack, with barks while a player is near.
- Looters: a bait crate with loot, then 2 to 4 raiders jump out of hiding. A game saved between the two springs the trap, once, when somebody is near the crate again (the `armed` and `sprung` flags). The raiders are saved with the world event guards (`GameWorld.Guards.cs`) for as long as they live and stay, with no loot condition, and go after the nearest player when put down again.
- Radio: hold E 4 s to tune it, which points the compass at the nearest unconnected source.
- Shrine: an offering (cloth, fruit, tea, bottle or bar) lifts morale; candles flicker.
- Soldier: wounded soldier trades ammo and armor for a bandage or medkit.
- Gas Leak: 36 s cycle with 24 s of thick gas (3 damage per tick) unless masked (riot helmet, hockey mask, riot gear, gas mask or a held cloth); a wrench or tire iron seals the valve; a crate lies inside.
- Power Line: a live cable (6 damage) is cut with an axe or hatchet, or insulated with 2 tape (waders are immune); loot lies beneath.
- Shutter: a shuttered storefront opens in 4 s with a crowbar, halligan or tire iron, 9 s bare handed, drops zombies and then gives 12 loot rolls.

- Courier: a dead courier's satchel (3 s) gives a map fragment and the goods of the district.
- Hunter's camp: tent and cold fire, search 3 s for jerky, rope, a small supply and sometimes a spear.
- Checkpoint: a locked army crate behind sandbags on the road; a lockpick opens it in 5 s, a prying tool in hand in 3.5 s but loudly with two zombies; gives ammo and rich loot.
- Stuck survivor: hold E 4 s to pull a jammed car door, the survivor pays with loot and zombies come.
- Campfire: share one food item with two travelers for the location of an unconnected source and a better mood at the base.
- Graffiti: read it for 1.5 s to point at the nearest unconnected source.
- Shopkeeper: barricaded on the road, swaps one fixed trade (such as 4 scrap for 3 gauze) once.
- Flooded underpass (Waterfront, Industrial): a boat hull in standing water; unbolting the engine part takes 4 s on a rope and 8 s without, gives fittings, fuel and scrap and draws a few zombies.
- School bus (Suburbs): a painted yellow bus (`EncounterPaint.SchoolBus`); searching 3.5 s gives a children's drawing note (the first notes of `NoteTexts.Field`), snacks, bandages and cloth.
- Musician (towns): a bench player who plays for a bite (a can or bar); a song lifts the mood of the base, points at a source (like a radio signal) and gives a small stack.
- Mechanic under a car: pinned on the road; levering with a bar takes 3.5 s (8 s by hand), pays a repair kit and parts, and draws a zombie or two.
- Bake sale (towns): a table that swaps one fixed trade (such as 3 nails for 2 porridge) once.

The simple finds share `OneShotEncounter` (one spot, one held action, one reward and a done flag). The planner always checks that spots and doors stay connected once the pieces are placed.

District flavour comes from the weights (Military and Industrial favour Soldier, Roadblock and Gas Leak, Old Town the Shrine, Suburbs the Dog) and from `EncounterLoot`. Art is painted at run time in `Source/Art/Encounters/`.

`-- --auto=encounters` visits one of each kind and plays several through, with screenshots.

## How a find was left

Every data built find (`FoundEncounter`) is also left in one of four ways (`FindCircumstances`, its own roll from the plan seed, so planning and old saves are unchanged): plain (two in five), left in haste (a tipped bag; one stack of the district's goods more), marked (a chalk survivor sign; one chalk more) or after a struggle (blood and a dropped glove; one bandage more, and one zombie comes when it is taken). The clue lies on the pavement (`EncounterPaint.Clue`) and stays, without its loose goods, once the find is taken.

## Fourth wave

Six more kinds (ids 22 to 27, all `OneShotEncounter`s on existing street props): Archer's Blind (arrows and maybe a throwing knife; at night the rummaging draws the dead), Well (fills an empty bottle with two waters), Soup Cart (swaps goods for hot food by day, shuttered at night), Cyclist's Saddlebag (tape, a quick patch, a chain or rope), Night Watcher (a barrel fire; a hot cup buys a source reveal, only at night) and Bleeding Traveler (needs a dressing or tourniquet; pays with district loot and morale, the blood draws the dead at night). `EncounterWho.Night` and `IEncounterHost.Night` carry the time of day.

## Fifth wave

Six one-shot encounters, built from data in `FoundEncounter`: forge cart, seamstress trunk, kids' fort, dead drop (needs a tool), fisherman's bucket and herbalist cart. They reuse existing prop sprites and give items by weight.

## Sixth wave finds

Eight one shot finds in `FoundEncounter.Sixth`: scrapper's handcart, torn medic bag, drying rack, bee boxes, garden shed, coal bin, radio crate (needs a prying tool) and picnic blanket. Each is planned from the shared seeded plan, so every peer sees the same ones, and loot is rolled with the opener's skills.

## Seventh wave finds

Ten one shot finds in `FoundEncounter.Seventh` (`EncounterKind` 42 to 51): wool bale, cider crate, bundle of poles, salt barrel, apothecary crate, pemmican tin, cloak rack, farmhand's wagon, warden cache and cartwright's bench. Each has half the weight of an older find and a night variant (`FoundNight`): the hold takes a second longer, one more stack is found and the dead of the street hear.

## Ninth wave finds

Ten finds (egg basket, potato sack, butcher crate, miller barrel, abandoned tent, hunter cache, boat locker, saddle bags, cook cart, healer basket) with a night variant each. They are planned in a second pass (`EncounterPlanner.PlanNinth`, stream 961, three times the older density, clearance 170 px between finds) after the older finds so no older plan key moves.

## Tenth wave finds

Ten finds (moving boxes, yard sale, garden shed, picnic basket, well stash, garage toolbox, bike basket, patio cooler, school bench, harbor locker, kinds 62 to 71) are planned in their own stream (9610) after the ninth round, so no older find moves. Each has a night variant, modest loot of the new jars, biscuits, cordial, chalk and mirrors, and one of the sounds `boxrip`, `latchclack`, `wellbucket` or `lockerclang`. `tenthfinds` counts them.

## Twelfth wave vignettes

Ten vignettes (kinds 72 to 81): a quarantined family behind a fence, a tipped ambulance with a medic, a refugee bus with a driver, a keypad drop crate whose three button stands must be pressed in the order the stencil plate shows (`KeypadDropEncounter.Order`, a wrong button rings the alarm and draws a straggler), a shuttered shop whose keeper swaps goods through a hatch (`WindowShopEncounter.OfferOf`, two swaps, the sign goes dark when both are done), a dog under rubble, a loudspeaker truck whose message draws the dead until it is switched off, a burning car that needs two water to douse and burns anyone close to it, a sniper perch and a memorial wall. They are planned in their own stream (9620) after the tenth round, at most one to a street and about one street in two, so no older plan moves; `EncounterBase.WhenAllowed` keeps the ones that need a prop out of districts that do not allow it. Rewards come from the existing loot weights or are story only. Painters are in `EncounterPaint.Twelfth.cs`; `DebugStageEncounter` stages one for the `encounters2` scenario.

## Seventeenth wave vignettes

Ten vignettes (kinds 82 to 91), each with a choice or a short chain, visible before, during and after: a triage tent (donate medicine to the nurse or rifle the supply crate), a rope basket from a rooftop (send food, wait for the haul, take what comes down), a drinks machine (a coin for two sodas or smash it and draw the dead), a stalled car (siphon it or push for the parent beside it), a pigeon loft cart (feed the birds for a place on the map or take the eggs), a rain tarp (one jug or all three), a pedal charger (two spells, then the batteries), a ferry deck (fuel for the crossing, a stash left behind), a disinfection arch (water for a wash, a stash after) and a postman's cart (letters or parcels). Spots with one choice of two build on `ChoiceEncounter`. They are planned in their own stream (9630) after the twelfth round, at most one to a street, only while the city holds fewer than `EncounterPlanner.VignetteCeiling` encounters per 1000 pixels of street, on streets taken in a seeded order (stream 9631), and prefer a spot where no container or tall prop hides them (`EncounterSite.Roomy`). Then, so a city draws from the whole pool, vignettes it does not have yet trade places with encounters that stand more than once in it (streams 9632 to 9635), at most one vignette to a street, anywhere along that street, under the old index plus `EncounterPlanner.SwappedIndex` (500) so a save's flags do not carry over; road kinds are never traded and every kind still turns up. `Plan` can report what was traded, and the coverage pass keeps that ground free of props too, so planning the finished city gives the same list. Painters are in `EncounterPaint.Seventeenth.cs`; the `encounters3` scenario shoots them.

## Daily happenings

Besides the lasting encounters above, a street may hold one happening that is only there for a day. Each is a `DailyEncounter` (kinds 92 to 103): loose hens by their crate (feed them for the eggs, or snatch some and wake the dead), a netted catch the gulls are at (fish while it is fresh), a downed delivery drone that chirps the dead in until its battery is pulled, a field phone ringing until it is answered or the caller gives up, a medicine cooler on its last ice, a dropped bundle of leaflets that mark a place, a charging trolley that arcs until it is unplugged, a stew pot left on the coals, a kite tangled on a pole, a cat stranded on a post (lure it down with food, or grab it and get scratched), a fallen wild hive (smoke it out with cloth or wait until the bees sleep; grabbing at it raises a loud swarm) and a work lamp left burning, which after 19:00 draws the dead and throws real light (`EncounterPicture.Light`). The cooler and the catch are poorer after 13:00, the pot has burned and smokes the dead in after 16:30.

`DailyPlanner.Sites` keeps up to five places per street, worked out once while loading from what was generated only (doors and their prompts, gates, rubble, containers, hazards, lasting encounters, foraging, job spots, dog dens and props including live cables, never blockers added during play); a street too crowded for that takes places closer to things. `DailyPlanner.Plan(city, sites, day)` fills at most one per street on about four days in five (always the start street on day 1), going round the kinds of the district (`Weight`, the signature kind twice as often) so a street does not repeat the next day. It uses its own random streams (9980 to 9982), so no generated or saved thing moves. The pieces block nothing, since they appear while players are about, and a new day's piece is only drawn once its place is out of sight (`DailyPlanner.InSight`, which allows for the camera stopping at street ends); the past day's goes the same way, and meanwhile its phone, trolley and drone are still (`DailyEncounter.MovesPastItsDay`). One whose place has a planter box or a parked handcart on it is not drawn either, and the host runs nothing of it (`DailyPlanner.Covered`, worked out alike on every machine from the synced garden and carts). Until it is drawn it cannot hurt anyone, and the host holds back its sounds, noise and timers while anyone who stood near at dawn is still near. The beeping drone, the ringing phone and the arcing trolley sound on the beat of the clock their lamps and sparks follow (`DailyEncounter.OnBeat`).

The index is 10000 plus the day, so the flag keys differ each day, are saved in `searchedSet` like any encounter's and never carry over. Every machine plans the same day from the seed and `DayNumber` (the host sends progress at once at dawn); only the flags travel. `EncounterBook.LiveIn` adds today's happening to a zone's encounters, while `Plans`, `InZone` and `DoneCount` leave happenings out, so contracts, homes and counts are unchanged. The one hint ("Here today") and a first remark appear when a player first comes across one. Painters are in `EncounterPaint.Daily.cs`, sounds in `SoundBank.Daily.cs`. The three later ones are painted in `EncounterPaint.Nature.cs`; what must show in the dark is lifted against the night tint (`EncounterEffect.Lift`).
