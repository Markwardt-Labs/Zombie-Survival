# Special locations

Twenty-six shops, clinics and halls that each hold one unique character with a service. They are fixed by the seed, are always peaceful and use the dialogue system for every deal; the counter, the workbench and the services of a place open as panels (`Docs/Components/NpcPanels.md`).

## Data (`Source/Places/`, no engine state)

- `SpecialCatalog` lists the `SpecialLocation`s: id, key, name, district, the building kinds that suit it, the `SpecialService`, a short noun and summary, a `SpecialRule` (the day, contract reputation and trust that open the service; most are open from day 1) and a `SpecialCharacter` (name, role title, personality, tone, look and a `PlaceVoice` of lines and ambient barks). The suburbs hold the Kitchen (cook), Seeds (farmer) and the Round (barkeep); midtown the Arms (gunsmith), the Clinic (doctor), Seams (tailor) and the Reading Room (librarian); downtown Sparks (radio), Charts (cartographer) and the Backroom (fence); the medical district Paws (vet); military the Post (marshal, needs reputation 1) and the Hall (coach); industrial the Salvage yard (mechanic); the waterfront the Ferry (smuggler, trust 1); old town the Sanctuary (chaplain) and the Hollow (oracle, from day 2, at the end of a street). There is none in the manor.
- `SpecialPlanner.Plan(buildings, zones, seed, districtOf, excluded)` gives each location one building of its district with its own `SeededRandom` stream (731, per location), so nothing generated before changes and every peer plans the same. `excluded` holds survivor, specialist, source, safehouse and secret buildings, which are never taken; the manor is skipped. It prefers a free building of an accepted kind at least `PlaceRules.MinGap` (400 px) from another special building on the same street, then any such building, then the same without the spacing. The character stands on the entry floor (`Rooms[0]`) beside a counter, bar, workbench, desk or stove, or on any free spot.
- `PlaceOffers` holds each service's stock, what it buys and its first visit gift. `PlaceRules.Ask` prices a deal from `ItemValues` with the trader margin (25 percent, 10 percent for a friend at trust 3), at most 20 of the payment, and tests check every deal keeps it. Deals have a daily cap and a trust they need.

## In the world (`GameWorld.Places.cs`)

- `SpecialActor` stands still with an idle animation, turns to a player within 200 px and cannot be recruited. Zombies hunt the person like any human; they fight or run and return to their post (`Docs/Components/Npcs.md`), and one who dies is gone for good and the place offers nothing. It is only built while the local player is in its room; the host holds a `NpcBody` for it while any player is. `BarkPlaces` gives it ambient speech bubbles from its voice.
- The building counts as cleared (`IsPlaceBuilding`; `SpecialPlanner.Buildings`) and no zombie lives in or wanders into it while anyone lives there; see Homes and residents.
- The marker shows the talk icon over the person; E starts `StartTalk` with `DialogueKind.Place`, which uses the tree `place.<key>` (`DialogueModules.Place`, `DialogueModules.Services`).
- Services are `Fx` effects (listed in the shop, craft and services panels, run through the same effects) (`Use`, `Cure`, `Repair`, `Mend`, `Mod`, `Rest`, `Buff`, `Wager`, `Care`) on top of give, take and reveal. Daily limits are `DialogueState.Used(key, day)`, host owned like trust. A wager is decided by `PlaceRules.WagerWon` (world, person, day and count), so reloading changes nothing. A buff (`PlaceBuffs`, steady: 15 percent more health, hearty: faster stamina, 5 minutes) is local to the machine, is not saved and has no HUD of its own.
- Services never give campaign progress: no project, source connection or beacon part, and no item from the economy milestones. The marshal turns radio parts into contract reputation once a day; the librarian only gives skill experience and hints already in the game; the oracle only talks about the beacon.

## Homes and residents

- Every place is a fortified home. `PlaceHomes` is a data table from the place key to 8 to 14 pieces (home plus a work station that matches the trade, kept in `WorkOf`), each with a spot hint (`HomeSpot`: back wall, corner, wall, window, floor, flat, beside the door, beside the door on the wall), no two places alike. `PlaceHomeFitter.Fit` adds them after the ordinary dressing from its own stream (6740 per location), so nothing already placed moves and every peer gets the same room. A piece only goes where it covers no blocker, window, gate, doorway, the keeper or the spot of a helper and the floor stays connected from the door to the keeper, the stairs and the doorways; it stands off the wall a little when the wall is full, and a piece with no spot is left out (about eight land per place). Pieces never hold items: the home pieces are not containers and not hiding places, so loot balance is unchanged. Twelve of the pieces are made for homes (`PlaceHomes.NewIds`, painted in `StationDecor`, listed for no ordinary room).
- Inside: a bed, stove or kitchen table, shelves, a lamp, a radio, clothes, boarded windows, a rifle by the door and the work station. Outside (`ZoneView.Homes.cs`, `HomeFront`, `SocialArt.Homes.cs`): boarded or shuttered windows but one with a lit slit at night, planks on the door, a lantern that burns at night, a rain barrel, a crate, sandbags, a cross or a hand-painted mark (no text) by the door and a garden box for growing trades. The front is built with the facade of any lived-in or once lived-in place and draws the same everywhere. Beside the door every lived-in place also hangs an emblem board with the shape of its trade (pot, leaf, bottle, hammer, key, book, horseshoe, fish, bell, spool, gear, paw, cleaver, boot or hive) in one of three paint colors, a pairing no other place shares (`SocialArt.HomeEmblem`).
- Residents: `PlaceHands` gives 17 extra residents in 15 places (arms and the hall have two). Each has a name, role, look, personality, a pose (work, guard or idle; keepers and workers stoop, crouch or reach to what stands in front of them when they rummage) with idle spots next to the work or a window (`PlaceHomeFitter.PlanHands`, stream 6750), and their own tree `place.<key>.<n>` (`DialogueModules.Hand`) with a greeting, what they do, the keeper, advice and chat. They are `NpcBody`s of kind `Hand` with the key `NpcKeys.OfHand`, fight, flee, die and are saved in `SurvivorData.Fallen` like the keeper. Services stay with the keeper and work when only the keeper lives.
- Zombies: `PlaceRules.MayEnter` is the one rule. Nobody lives there when every resident is dead (`GameWorld.PlaceLives`), and then nothing is kept out. Otherwise no zombie is spawned in any floor or the roof of the building (`IsPlaceBuilding`) or in the street within `FrontageClear` (140 px) of its door (`KeepFrontageClear`), and a zombie may go through its doors (`GameWorld.MayCross`, called from `ZombieCross` and the gate approach) only when it hunts a player (not a person of the world) who went in within `FollowSeconds` (20 s) and was within `FollowRange` (300 px) when they did. Any other zombie gives up the way (`ZombieActor.GiveUpAtPlace`) and walks off. The sanctuary is closed to all zombies. Zombies that followed a player in stay while a player is inside; once nobody is in the building, `TickPlaceGuard` removes them like thinned zombies, so the place is clear again.

## Words, habits and goods

- `PlaceChatter` adds to every keeper six more bubble lines, one for the dark and one for rain, two pieces of small talk and a greeting for a known visitor after dark, and five more bubble lines to every extra resident. The words heard after each deal (`hub`, `svc.done`) have three forms per tone.
- `PlaceHabits` gives every keeper a pose their trade returns to (cooks stir, smiths hammer, clerks write), weighted in `NpcIdleRules` with `NpcIdleContext.Habit`.
- Every place has goods of its trade (`SocialArt.HomeGoods`: the kitchen's pot, the farrier's anvil, the net loft's frame). They stand beside the front door past the entrance piece, moved along the front (`HomeGoodsSpot`) to where the pieces of the front, the street props, roof ladders, hanging signs and moving sprites of the front, the signs of subway stairwells, what an encounter sets down (a parked car), the fronts next door and the alleys between hide the fewest of their pixels (a shelf also keeps off the windows and the name board), with a soft shade round them against the boards. Where nothing on the ground is clear they go up on a plank shelf above what stands before them (`HomeGoodsSpot.Place`). Inside they stand against the back wall, or on bare floor near the keeper, where `PlaceDisplay.Spot` finds room free of pieces, wall fittings, windows, doors and people. Both are drawing only: no prop, no blocker, nothing saved.

## Greetings

`PlaceGreetings` gives each place four more lines on top of the voice of its person: another first greeting, another welcome back, and one for trust 2 and one for trust 3 (a friend). They carry a loose story of the old neighbourhood watch, the sirens that failed on the first night and the tower by the river, which the notes of `NoteTexts.Field` echo.

## What a keeper sets out

`PlaceRegard` (pure, from the shared talk state, day and reputation) says what shows beside a keeper, painted by `PlaceStationArt` and refreshed with the stations. A stool holds a wrapped parcel until the welcome gift is taken, a mug from trust 2 and two for a friend (trust 3), a basket of the goods that trust opened and, for a friend, the named weapon of the place until it is handed over. A cloth covers the work station while the service is not open yet (day, reputation or trust). A dead keeper sets out nothing.

## Discovery and journal

A place is hidden until the player is told of it (an NPC rumour of the `special` kind names it with its district), sees the person, or meets them. It is kept as a `HeardRumor` with the label told, seen or met, which never goes back: the Notes page shows `Word is that NAME, a NOUN, is in BUILDING (DISTRICT).`, `Found NAME ...` and `Met CHARACTER at NAME, in ...`. A place is also a location (`Docs/Components/Locations.md`) and can be found by searching papers, a map or an outpost report within the district rule. Each way adds it to the Locations tab (`DiscoveryFlag.SpecialPlace` unlocks the tab) with a Track button, and the first raises `DiscoveryFlag.Locations`; there is no total. Nothing about a place shows in the interface before then.

## Multiplayer and saving

Talk and effects run through `RpcDialogueEffect`, so the host owns costs, items and daily uses and sends `DialogueState` to clients. Uses are in `DialogueData.Uses` (`SaveData.Dialogue`, `WelcomeData`); known places are in `PlayerSave.Heard`. An old save has no uses and no places and loads with defaults.

## Debug

`-- --auto=homes` (`--part=check|chase|shots`, `--count=N`) checks every place (no zombie inside, the front door, gates and every resident reachable and clear of pieces, no piece over the keeper), chases zombies at a place (hunters follow, others stay out) and shoots the front and the room of N places by day and night; it prints `PLACE FAIL` lines.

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

Six places (ids 30 to 35) that sell the new goods: Larkin Loom Works (weaver), Dunmore's Smokehouse, Hollis Cider House, Verrill and Daughter (apothecary), Kessler's Plate Shop (armorer) and Pell's Farrier Yard. Each has a counter, a free daily service or a repair, a gift and four greetings.

- Light: while anyone lives in a place the keeper keeps a lamp lit, so `GameWorld.InteriorBoost` lifts the indoor ambient of a place building by `PlaceLampBoost` (0.2) toward warm lamp light, day and night, and the keeper and residents can be seen at night.

## Ninth wave places

Six places (ids 36 to 41) in the suburbs and midtown, where the street spacing leaves room: greengrocer, outfitter and healer in the suburbs, butcher, cookhouse and rider in midtown. Each has a service, a stock and a gift in `PlaceOffers`, greetings in `PlaceGreetings`, and a service dialogue (`AddNinthService`).

## Stations and wares

A good whose every deal is used up for the day is gone from the tray until the next day (`PlaceWares.SoldOut`, `ZoneView.RefreshStations`). Every place has a work station: the tool of its trade (`PlaceStationArt`, one per `SpecialService`) and a tray with up to three of the goods it deals in (`PlaceWares.ItemsOf`, from `PlaceOffers`). It stands on the counter the keeper is beside (`SpecialPlanner.CounterOf`), shifted along it where a piece in front would hide it, or on a small trestle beside a keeper who stands in the open. It is decoration only and blocks nothing.
