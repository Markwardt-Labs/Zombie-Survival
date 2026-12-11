# Survivors

Survivors are NPCs the player recruits; specialists are a separate kind (below). Once recruited a survivor lives in the base conceptually and only exists as a roster entry with a role, except one with the Party role, who walks with a player as a figure.

## Encounters

`SurvivorPlanner` picks from the seed one building in six (rounded, never the manor, source buildings allowed) and puts one survivor in a random room of it, preferring the ground floor and keeping clear of doors and stairs. Each has a seeded look (`SurvivorLook`), a first name from `SurvivorNames` (60 names, unique within a city), a personality line, a trade (Cook, Nurse, Mechanic, Carpenter, Scout, Soldier, Farmer) and a price: nothing (40%), one kind of item (beans, water, bandage or bar, one or two) or two kinds at one each. The plan is computed on every peer from the seed, so nothing about encounters is sent over the network except who was recruited. The id of an encounter is its building id.

`SurvivorActor` draws a waiting survivor with the normal figure art (armed like a party member of their trade), idling and turning toward a player who comes near; it cowers (hurt pose) while a living zombie holds the building. The 17 special location characters (`Docs/Components/Places.md`) are separate: they sit in buildings the survivor, specialist, source, safehouse and secret planners did not take and cannot be recruited. Figures are made when the local player enters their zone (on the host for every zone with a player) and removed once recruited or dead.

## Stories and belongings

Everyone who waits has a personal story (`SurvivorStories`, 36 of them): how they ended up there, one thing they carried out (`Belonging`), a small favour and what they give back, two lines they mutter and, for their trade, one of five accounts of their old work. All of it follows from the seed and the ids (`SurvivorStories.Assign`), so no two waiting people of a city share a story, peers and saves agree and nothing extra is saved. A passing stranger takes one from the far end of the same order.

The belonging stands beside them (`BelongingSpot`, `BelongingView`, painted by `BelongingArt`; it does not block) and leaves with them. Some stories give the waiting person tinkering, cooking or paper poses. Asking about the thing opens the favour (`story` node): handing over the item raises trust by 2, gives the story's items and a little experience in one skill, drops the joining price to nothing and sets the flag `story.ID`, which changes the picture (a lit lamp, a taped photograph, a filled pot and so on). The favour can still be done after they join.

## Defending themselves

Rules and numbers are in `SurvivorDefenseRules`; the host decides everything (`SurvivorActor.HostThink`, `GameWorld.HostSurvivorFigureTick`).

Discovery: a waiting survivor is inert until a living player in the same zone has them in view (within 300 px sideways and 170 px up or down). Until then zombies ignore them (no noise, no target) and they neither fight nor run. Once discovered, zombies go after them like after a party member or a player (`IZombieQuarry`, `ZombieActor.Party.cs`; the pack splits over the humans around, a player in reach is hit first, see `Docs/Components/Npcs.md`), by their noise: 70 standing, 110 moving, 240 swinging. They stay discovered while any player is within 560 px sideways; when every player has been farther than that, or in another zone, for 8 s they are undiscovered again (zombies drop them, they walk back to their post) until a player sees them. This state is not saved.

Fight or flee: every quarter second a discovered survivor adds up the threat of every zombie within 260 px (`ZombieActor.Threat`: health over 60 plus damage per second over 8, so a runner is 1.3, a brute 4.1, a grinder 6.2 and elites count their larger health). Up to their strength (3, a soldier 3.6, plus 1.3 times the power of friends within 220 px: players, party members and other people) they fight: face the nearest zombie, step up when it is within 90 px and swing for 7 to 12 every 1.1 s (`GameWorld.SurvivorStrike`). Above it they run away from the zombies along the room at 100 px/s and keep running until the threat falls below 70% of their strength, keeping each direction for at least a second; one that is cornered for half a second stands and fights for 3 s before trying to run again. A calm survivor cowers or idles as before. A cowering survivor with a zombie close by fights or runs like any other.

Dying: 150 health (a party member has 60), 40% less damage from every blow (at least 1) and 0.8 s of protection after each hit, so a brute needs about 11 hits. They regain 0.8 health per second after 5 s without a threat. At 0 health a regular survivor dies: the body lies 8 s, the id goes into the roster's `Lost` list (`SurvivorRoster.Lose`, saved in `SurvivorData.Lost`, synced with `RpcSurvivors`), they never return, cannot be recruited and are no longer the target of map notes. A specialist is only knocked down for 20 s (zombies leave them alone) and stands up with half health, so a campaign cannot lose one. A figure with no player in its zone and no discovery is dropped, so the survivor is at full health again when found, except a knocked down specialist, whose place and seconds lain are kept, saved (`LyingData.WaitingDown`) and picked up again.

Multiplayer: other machines draw a puppet fed by the 10 Hz snapshot `RpcSurvivorFigures` (position, clip, facing, health, down) and learn deaths from the roster.


## Recruiting

Standing next to a survivor shows `E  Talk to NAME`, or `Clear the building first` while a living zombie lives in or stands inside the building. E opens a conversation (`Docs/Components/Dialogue.md`); the refusals (building held, roster full, specialist radio not connected, already recruited) are said there as dialogue and the join option is dimmed with the price. Choosing it pays from the local bag and asks the host (`RpcRecruit`). The host checks the player is in the building, the building is clear and the roster has room, then adds the member and broadcasts; when it refuses it gives the payment back.

## Roster

`SurvivorRoster` holds the members (id, name, trade, look string, role, outpost, missed meals), the ids ever recruited, so dismissed or departed survivors never return, and the ids of waiting survivors that died. It is saved in `SaveData.Survivors`, sent in the welcome message and broadcast by `RpcSurvivors` on every change.

Capacity is 2, plus 3 with the Food source connected, plus 1 per claimed outpost; it only stops recruiting and never evicts.

Roles: Idle, Guard, Crafter, Medic, Farmer, Engineer, Outpost, Party (a leader takes up to 3 out with them, see `Docs/Components/Party.md`). Crafter needs the Materials source connected, Medic Medicine, Farmer Food, Engineer Parts, Guard is always open, and Outpost needs a claimed outpost with no keeper (one keeper per outpost; `IsManned(building)`). A role whose source is lost stops working but stays assigned; a keeper whose outpost is given up goes idle. A keeper is at their outpost and not at the base (`GameWorld.KeepsOutpost`): a `CrewActor` standing watch with a rifle at `MarkerGround.KeeperSpot` at every hour, in their own look, with the same talk, requests, fighting and death as the crew at the base. They still count for meals, upkeep and the roster, but take no bunk, work station, friendship stance or scuffle there. A knocked down specialist shows `DownedSigns` for the 20 seconds (see Party). A matching trade (Farmer or Cook as farmer, Nurse as medic, Mechanic as engineer, Carpenter as crafter, Soldier as guard, Scout at an outpost) counts double, and shows: with the base or a party the recruit wears the clothes of the job (`FigureKitRules.AtWork`). One whose request was met wears a gold neckerchief and works at `RequestRules.LoyalPace` strikes.

## Effects

The host runs these while a base exists. Each effective farmer adds 1 beans to the manor stash every 90 s, and the Garden Beds project adds half a bean to every harvest (`SurvivorRoster.GardenBeans`, counted in `FarmYieldExact`). Each effective medic heals every player inside the base building by 1 health per second. `GuardStrength`, `CraftSpeed` and `EngineerLevel` are the effective counts for the raid and crafting systems, and `OutpostWatch(building)` is 1 for a keeper and 2 for a scout.

Every 180 s the roster eats one item per two survivors (rounded up) from the stash in the order beans, bar, soda, water; survivors with the most missed meals eat first. An unfed survivor misses a meal and leaves after 3. The timers are not saved. A fed survivor misses the meal anyway when foul water makes them sick (`SurvivorMember.Sick`, saved and sent with the roster).

What ails a crew or party member shows on the figure (`AilmentRules`, `AilmentShow`), each with its own bubble lines: a hungry one stoops over an empty bowl and their stomach growls; a sick one is green, doubled over the stomach and retching in bouts, does no station work and has a pail beside them at the base; one under 65% health wears a bandage, cradles an arm and winces. The painted poses show while a figure stands with nothing else to do; a walking party member keeps the tint and posture. The People panel says `sick` or `hungry`.

## People tab

The N key opens the People tab of the game menu (`PeoplePage`, unlocked by meeting a survivor): one row per recruited survivor (name, trade, a role button that cycles through open roles, an outpost chooser while on the Outpost role, Dismiss), the capacity only once a base is set, the reasons locked roles are locked for roles whose source is known, and the effects above zero (`PeopleText`). Role and dismiss requests go to the host (`RpcSurvivorAction`).

## Specialists

Four specialists (`Specialist`: Scientist, Engineer, Demolitions, Scout) wait in four different buildings in the suburbs, midtown and downtown (`SpecialistPlanner`, spread over the districts that exist, seeded, clear of regular survivor buildings). Each has a fixed name from `SpecialistCatalog`, a personality line, an outfit and a distinct accessory (goggles, hard hat, helmet, bandana; `SurvivorLook.Accessory`, drawn by `FigureRenderer.DrawAccessory`) and costs 2 to 3 items, sometimes including a medkit or adrenaline shot. Their encounter id is `SpecialistCatalog.IdBase` plus the kind and `SurvivorEncounter.Building` is where they wait. They are not shown and refuse to join until the Communications source is connected (`CampaignState.SpecialistsKnown`); nothing announces when they can be found. Their homes are locations (`Docs/Components/Locations.md`): once Communications is connected a player finds one by searching papers, a map, entering the building or seeing the person, and the Locations tab lists it with a Track button; a regular survivor in hiding is listed after a map note, a rumour, or seeing them. Recruiting works like a regular survivor but ignores the capacity. They are `SurvivorMember`s with `Specialist` set, are saved and synced with the roster, eat like everyone and leave after 3 missed meals.

A specialist has a fixed job and no role: the scientist runs the labs, the engineer counts as engineer level 2 and is needed for the Handcar Line and Boatyard, demolitions clears rubble and the scout leads through catacombs (the last two are exposed through `GameWorld.HasSpecialist` for the district stages). The People page lists the recruited ones in their own section below the survivors, with no total of how many exist. `Count` is everyone on the roster, `RegularCount` is what the capacity limits and the Survivors counter of the stats count.

An outpost keeper keeps the route alive: see Network in the Campaign doc. The infirmary doubles `MedicHealing`.

Each specialist on the roster also keeps a small standing piece in the base (`BaseCatalog.RigOf`): the scientist a rack of labelled doses, the engineer a rigged cold box, the demolitions expert charges and a plunger box, the scout a route map. The pieces are placed after every project prop and its decor, and are dropped quietly when no floor is free.

## Daily routine

`RoutinePlan` gives every survivor an hour by hour activity from their id, role and trade: cooks at the stove at dawn, farmers, crafters and medics at work through the morning, a meal at noon, an evening of rest and talk, and bed from 21:00 to 5:30 (only half the guards stay up, the others sleep). `GameWorld.RoutineRoom` puts a survivor in the base room of their activity and nobody in a room while they sleep, so the figures in a base room change with the hour. Working figures move their arms to the job (see Base props), or rummage where they stand if they have none, with a work sound now and then (hammering, sewing, cooking, a pail, chopping) while the player is within 360 px. One at work stays on the job when a player comes near, and looks up only to talk. Barks follow the hour (`BarkSituation.Morning`, `Meal`, `Evening`, `NightWatch`) and, from standing Known, the deeds of the players (`Deeds`).

## Temperaments

`TemperamentRules.Of(personality)` gives every survivor a stable leaning from their personality line: early riser (works before seven), night owl (talks into the evening), social (idle chat, speaks 1.6 times as often, forgives two missed meals at a morale moment) and loner (rests, speaks half as often). Sleep hours and guard shifts never change.

## Bonds and base events

Pairs of survivors are friends (about 12 percent, more for two social ones) or rivals (about 8 percent, more for a social and a loner), from `RelationRules.Between(seed, ids, temperaments)`. See the Campaign doc for the dawn events. Specialists add effects: a scientist slows spoilage, an engineer rigs a cold box, a demolitions expert calms fights and a scout makes regional trader specials likelier (`SpecialistEffects`).

## Signs of people in the base

Nobody of the crew stands inside furniture, in a doorway or inside another: those sharing a station take free places beside it, with more room for a guard's beat or a swung tool (`BaseCrewRules.Apart` and `RoomOf`), friends and rivals included.

A recruit wears a cloth armband in the colour of their role (`SocialVisualRules.BandOf`, drawn by `ActorSprite.ShowBand` on crew figures and party members; specialists wear none). A specialist works beside a prop of their job (`SocialArt.Tool`: lab bench, tool box, fuse crate, map table). A survivor with an open request says it out loud in a speech bubble (`SocialVisualRules.RequestLine`, through `GameWorld.Say` so the barks setting, the bubble cap and the speaker cooldown apply), only while the local player is within `SocialVisualRules.BubbleRange` and the goal is not reached, and again after `RequestRepeat` seconds (`CrewActor.Social`); there is no icon over their head. Beside a survivor with a request stands what they want (`CrewActor.Deliverable`, `DeliverableArt`): a chalk card of the item with an empty crate, or a slate for a task, on their other side when somebody stands on theirs (`RequestDisplay.Side`). An outpost keeper has the same candle, crate and sickbed beside their post at the outpost, and a party member carries the candle in a lantern on the hip, with a red cross rag under it for medicine (`CarriedCandle`). Beside it a candle burns down with the time the request has left (`AmountShowRules.CandleStage`, `AmountArt`), and a medicine request has the sick person lying on a pallet at the other side. Once done a full crate tied with a ribbon, or a ticked slate, stands there until their next request (`RequestState.Delivered`, saved and synced).

In the base rooms friends stand a gap apart facing each other and leaning in, rivals keep to the rival gap facing away, loners face away from the others and a resting survivor sits (`SocialStanceRules`, `GameWorld.SettleCrew`, `CrewActor.SetStance`).

## Wardens and base state

`WardenPatrolRules` and `WardenActor` put one warden figure on patrol in the base street from warden rank 3 and two from rank 4 (two on every inspection day, holding a board). Farm and project deposits go straight into the base storage with no pop or icon. `ProjectStage.Of` gives the five visible stages (hidden, staked, stocked, built, working) of a project for the base art.

## People variety (round eleven)

`PeopleOutfits` holds twenty complete civilians (an old fisherman, a knitting granny, skater and varsity teens, a patient, a farmer, a lumberjack, a monk, a sundress, a deckhand, a skier, a surgical nurse, a canteen worker, a birthday kid, a widow, a tall watchman, a busker, a baker's helper, a sailor and a colonel). Elders are stooped (`SurvivorLook.Build` 4, grey hair), teens small (5). `SurvivorLook.Build` is appended last to the saved look and reaches `FigureRenderer` for survivors as it always did for zombies. `PeopleOutfits.Vary` dresses about one stranger or recruitable survivor in five from the list, from a stream of its own. Garments 41 to 51 (fisherman's sweater, denim jacket, hospital gown, overalls, slicker, flannel, habit, varsity jacket, sundress, puffer, shawl) and hats 27 to 32 (bobble hat, bucket hat, sailor's cap, hair net, surgical cap, paper crown) are drawn in `FigureRenderer.Eleventh`. No two place residents (keepers and hands) share a look (`EleventhPeopleTests`).
