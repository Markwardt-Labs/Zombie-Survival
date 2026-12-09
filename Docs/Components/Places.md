# Special locations

Twenty-six shops, clinics and halls that each hold one unique character with a service. They are fixed by the seed, are always peaceful and use the dialogue system for every deal; the counter, the workbench and the services of a place open as panels (`Docs/Components/NpcPanels.md`).

## Data (`Source/Places/`, no engine state)

- `SpecialCatalog` lists the `SpecialLocation`s: id, key, name, district, the building kinds that suit it, the `SpecialService`, a short noun and summary, a `SpecialRule` (the day, contract reputation and trust that open the service; most are open from day 1) and a `SpecialCharacter` (name, role title, personality, tone, look and a `PlaceVoice` of lines and ambient barks). The suburbs hold the Kitchen (cook), Seeds (farmer) and the Round (barkeep); midtown the Arms (gunsmith), the Clinic (doctor), Seams (tailor) and the Reading Room (librarian); downtown Sparks (radio), Charts (cartographer) and the Backroom (fence); the medical district Paws (vet); military the Post (marshal, needs reputation 1) and the Hall (coach); industrial the Salvage yard (mechanic); the waterfront the Ferry (smuggler, trust 1); old town the Sanctuary (chaplain) and the Hollow (oracle, from day 2, at the end of a street). There is none in the manor.
- `SpecialPlanner.Plan(buildings, zones, seed, districtOf, excluded)` gives each location one building of its district with its own `SeededRandom` stream (731, per location), so nothing generated before changes and every peer plans the same. `excluded` holds survivor, specialist, source, safehouse and secret buildings, which are never taken; the manor is skipped. It prefers a free building of an accepted kind at least `PlaceRules.MinGap` (400 px) from another special building on the same street, then any such building, then the same without the spacing. The character stands on the entry floor (`Rooms[0]`) beside a counter, bar, workbench, desk or stove, or on any free spot.
- `PlaceOffers` holds each service's stock, what it buys and its first visit gift. `PlaceRules.Ask` prices a deal from `ItemValues` with the trader margin (25 percent, 10 percent for a friend at trust 3), at most 20 of the payment, and tests check every deal keeps it. Deals have a daily cap and a trust they need.

## In the world (`GameWorld.Places.cs`)

- `SpecialActor` stands still with an idle animation, turns to a player within 200 px and cannot be recruited. Zombies hunt the person like any human; they fight or run and return to their post (`Docs/Components/Npcs.md`), and one who dies is gone for good and the place offers nothing. It is only built while the local player is in its room; the host holds a `NpcBody` for it while any player is. `BarkPlaces` gives it ambient speech bubbles from its voice.
- The building spawns no zombies and counts as cleared (`IsPlaceBuilding`; `SpecialPlanner.Buildings`).
- The marker shows the talk icon over the person; E starts `StartTalk` with `DialogueKind.Place`, which uses the tree `place.<key>` (`DialogueModules.Place`, `DialogueModules.Services`).
- Services are `Fx` effects (listed in the shop, craft and services panels, run through the same effects) (`Use`, `Cure`, `Repair`, `Mend`, `Mod`, `Rest`, `Buff`, `Wager`, `Care`) on top of give, take and reveal. Daily limits are `DialogueState.Used(key, day)`, host owned like trust. A wager is decided by `PlaceRules.WagerWon` (world, person, day and count), so reloading changes nothing. A buff (`PlaceBuffs`, steady: 15 percent more health, hearty: faster stamina, 5 minutes) is local to the machine, is not saved and has no HUD of its own.
- Services never give campaign progress: no project, source connection or beacon part, and no item from the economy milestones. The marshal turns radio parts into contract reputation once a day; the librarian only gives skill experience and hints already in the game; the oracle only talks about the beacon.

## Greetings

`PlaceGreetings` gives each place four more lines on top of the voice of its person: another first greeting, another welcome back, and one for trust 2 and one for trust 3 (a friend). They carry a loose story of the old neighbourhood watch, the sirens that failed on the first night and the tower by the river, which the notes of `NoteTexts.Field` echo.

## Discovery and journal

A place is hidden until the player is told of it (an NPC rumour of the `special` kind names it with its district), sees the person, or meets them. It is kept as a `HeardRumor` with the label told, seen or met, which never goes back: the Notes page shows `Word is that NAME, a NOUN, is in BUILDING (DISTRICT).`, `Found NAME ...` and `Met CHARACTER at NAME, in ...`. A place is also a location (`Docs/Components/Locations.md`) and can be found by searching papers, a map or an outpost report within the district rule. Each way adds it to the Locations tab (`DiscoveryFlag.SpecialPlace` unlocks the tab) with a Track button, and the first raises `DiscoveryFlag.Locations`; there is no total. Nothing about a place shows in the interface before then.

## Multiplayer and saving

Talk and effects run through `RpcDialogueEffect`, so the host owns costs, items and daily uses and sends `DialogueState` to clients. Uses are in `DialogueData.Uses` (`SaveData.Dialogue`, `WelcomeData`); known places are in `PlayerSave.Heard`. An old save has no uses and no places and loads with defaults.

## Debug

`-- --auto=places` visits three locations, logs the zombies in each building (none), opens the dialogue and a service and shoots the room, the talk, the service and the Locations tab.

The 17 place characters use the garment vests and accessories of `SurvivorLook` (apron, lab coat, cardigan, robe, uniform, trench coat, shawl, hood, headset and so on).

## Named weapons

Eleven named weapons (`ItemCatalogLegendary`, `LegendaryRules`) are found only in five keepers' gifts (The Marshal's Revolver at the post, Dolores at the hall, Calloway's Deer Rifle at the arms dealer, Odessa's Cleaver at the kitchen, Ferryman's Hook at the ferry), in a hidden stash of Downtown or Old Town (half the time, once per world), or as the drop of a guardian brute, soldier, warden or revenant (once per world, `LivingData.Legendary`). They are better than the plain weapon they grew from by a little and are not in loot or trade.

## Fifth wave

Four more places (ids 22 to 25, 26 in all, each with its own `SpecialService` appended after the earlier ones): Dunn's Surplus (military, quartermaster: rations, a canteen, gloves, boots for a friend, and a hot ration for a can of beans twice a day that heals a little and keeps the wind up), Harlow Chandlery (waterfront, chandler: rope, a tarp, a lantern, fuel, waders for a friend), Pim's Keys and Locks (midtown, locksmith: picks, a driver, wire, and burrs filed off a weapon twice a day for scrap and wire) and Marrow Lamp and Oil (old town, lamplighter: lamps, oil, bottles, and a chair by the flame once a day that heals a little and steadies). They reuse building kinds, interior rooms and the garment vests of the earlier places. `DialogueModules.AddFifthService` holds their counters, `PlaceGreetings` their extra lines; planner stream, margins and daily caps are the same.

## Fourth wave

Five more places (ids 17 to 21, 22 in all, each with its own `SpecialService`): Wren's Fletching Shed (suburbs, bowyer: arrows, throwing knives, a bow for a friend, mends weapons with rope), Odalys Bitterleaf Apothecary (medical, herbalist: a cup against sickness for two herbs once a day, teas, iodine, clotting powder for a friend), Ferro and Daughter Cutlery (industrial, cutler: knives, a whetstone, three repairs a day), The Warm Cup (midtown, tea seller: a hot cup for a water, heals a little and steadies the hands, cocoa and soup to go) and The Net Loft (waterfront, trapper: bolas, glass traps, snares, caltrops for a friend). `DialogueModules.AddFourthService` holds their counters; they use the same planner stream, greetings, margins and daily caps as the others.

## Sixth wave places

Four places: Rook's Apiary (Suburbs, honey and a daily spoon), Tully's Boot Repair (Old Town, boots and a daily resole for cloth), Nell's Granary (Industrial, oats and a daily bowl for scrap) and Tinsley's Tin Shop (Medical, canteens, helms and a repair for sheet), ids 26 to 29.

## Seventh wave places

Six places (ids 30 to 35) that sell the new goods: Calloway Loom Works (weaver), Dunmore's Smokehouse, Hollis Cider House, Verrill and Daughter (apothecary), Kessler's Plate Shop (armorer) and Pell's Farrier Yard. Each has a counter, a free daily service or a repair, a gift and four greetings.

## Ninth wave places

Six places (ids 36 to 41) in the suburbs and midtown, where the street spacing leaves room: greengrocer, outfitter and healer in the suburbs, butcher, cookhouse and rider in midtown. Each has a service, a stock and a gift in `PlaceOffers`, greetings in `PlaceGreetings`, and a service dialogue (`AddNinthService`).
