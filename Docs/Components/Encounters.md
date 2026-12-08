# Street encounters

Small repeatable vignettes on the sidewalks of the streets. Each kind is a stateless class in `Source/Encounters/` implementing `IEncounter` (plan, interact, act, tick, draw, animate), listed in `EncounterRegistry`. State is only flags in the shared searched set, so saves and late joiners work without extra data.

## Planning

`EncounterPlanner.Plan(city)` is pure and seeded. For every street zone it lays about one encounter per 1200 px, between 460 px from either end and, on the main street, short of the manor. A slot tries up to 24 x positions, each with a weighted kind (`IEncounter.Weight(district)`, kinds already used in the zone count 0.3 and kinds not yet seen in the city count 6 times, so every kind turns up) and up to 6 layouts. Kinds with vehicles (Traveler, Roadblock, Radio, Looters, Soldier) stand on the near edge of the road above the lane, the others on the sidewalk. Every piece that is a blocking prop, and every painted piece with a contact shadow except the dog, blocks (`EncounterBlockers`, applied by `GameWorld.RefreshEncounterBlocks` whenever the state changes), and a layout is refused when a blocker covers a spot or a gate arrival. `EncounterSite.Accepts` keeps every piece on the floor above the lane (never in the lane band), clear of blocking street props, the anchor and spots 44 px from building doors and gates and 110 px from rubble, and every interaction spot standable (`CanStand`, so reachable by the NavGrid). It also builds a navigation grid with the blockers of the closed and the opened state added and refuses the layout when the spots and the door standing points no longer lie in one region, so no state of the encounter shuts a door into a pocket. Tests check the plans are the same for a seed, never block the lane and every kind appears.

## State and sync

Keys are `enc:zone:index` (done) and `enc:zone:index:flag` (steps such as `open` or `sealed`), stored in `searchedSet` next to container searches; `EncounterKeys` builds and parses them and `PlayStat.Searched` ignores them. The host applies every step (`HostEncounterAct`): clients send `RpcEncounterAct`, the host checks and pays out, then broadcasts `RpcEncounterFlag` (and `RpcEncounterBark`, `RpcEncounterReveal`). Items an action asks for leave the bag first and are given back if the host refuses. `EncounterView` redraws a zone's pieces when the state version changes; hazards (gas cloud, live cable) are applied locally by each machine from the shared clock.

## Kinds

- Traveler: asks for 2 medicine or a can of food, pays with a map fragment (reveals a source) or a stash.
- Roadblock: car barricade with a dead fuse box; throw the breaker crate 180 to 240 px away, then open the barricade for a cache.
- Dog in a pen: hold E 4 s at the latch for food and a flavour stack, with barks while a player is near.
- Looters: a bait crate with loot, then 2 to 4 raiders jump out of hiding.
- Radio: hold E 4 s to tune it, which points the compass at the nearest unconnected source.
- Shrine: an offering (cloth, fruit, tea, bottle or bar) lifts morale; candles flicker.
- Soldier: wounded soldier trades ammo and armor for a bandage or medkit.
- Gas Leak: 36 s cycle with 24 s of thick gas (3 damage per tick) unless masked (riot helmet, hockey mask, riot gear, gas mask or a held cloth); a wrench or tire iron seals the valve; a crate lies inside.
- Power Line: a live cable (6 damage) is cut with an axe or hatchet, or insulated with 2 tape (waders are immune); loot lies beneath.
- Shutter: a shuttered storefront opens in 4 s with a crowbar, halligan or tire iron, 9 s bare handed, drops zombies and then gives 12 loot rolls.

District flavour comes from the weights (Military and Industrial favour Soldier, Roadblock and Gas Leak, Old Town the Shrine, Suburbs the Dog) and from `EncounterLoot`. Art is painted at run time in `Source/Art/Encounters/`.

`-- --auto=encounters` visits one of each kind and plays several through, with screenshots.
