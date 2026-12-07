# Survivors

Survivors are NPCs the player recruits. They are not walking characters: once recruited a survivor lives in the base conceptually and only exists as a roster entry with a role.

## Encounters

`SurvivorPlanner` picks from the seed one building in six (rounded, never the manor, source buildings allowed) and puts one survivor in a random room of it, preferring the ground floor and keeping clear of doors and stairs. Each has a seeded look (`SurvivorLook`), a first name from `SurvivorNames` (60 names, unique within a city), a personality line, a trade (Cook, Nurse, Mechanic, Carpenter, Scout, Soldier, Farmer) and a price: nothing (40%), one kind of item (beans, water, bandage or bar, one or two) or two kinds at one each. The plan is computed on every peer from the seed, so nothing about encounters is sent over the network except who was recruited. The id of an encounter is its building id.

`SurvivorActor` draws a waiting survivor with the normal figure art, idling and turning toward a player who comes near; it cowers (hurt pose) while a living zombie holds the building. Figures are made when the local player enters their zone and removed once recruited.

## Recruiting

Standing next to a survivor shows `E  Talk to NAME` (free), `E  Recruit NAME (2 beans)` (priced), `Clear the building first` (a living zombie lives in or stands inside the building) or that the base cannot feed more people (roster full). Pressing E pays from the local bag, shows the personality line and asks the host (`RpcRecruit`). The host checks the player is in the building, the building is clear and the roster has room, then adds the member and broadcasts; when it refuses it gives the payment back.

## Roster

`SurvivorRoster` holds the members (id, name, trade, look string, role, outpost, missed meals) and the ids ever recruited, so dismissed or departed survivors never return. It is saved in `SaveData.Survivors`, sent in the welcome message and broadcast by `RpcSurvivors` on every change.

Capacity is 2, plus 3 with the Food source connected, plus 1 per claimed outpost; it only stops recruiting and never evicts.

Roles: Idle, Guard, Crafter, Medic, Farmer, Engineer, Outpost. Crafter needs the Materials source connected, Medic Medicine, Farmer Food, Engineer Parts, Guard is always open, and Outpost needs a claimed outpost with no keeper (one keeper per outpost; `IsManned(building)`). A role whose source is lost stops working but stays assigned; a keeper whose outpost is given up goes idle. A matching trade (Farmer or Cook as farmer, Nurse as medic, Mechanic as engineer, Carpenter as crafter, Soldier as guard, Scout at an outpost) counts double.

## Effects

The host runs these while a base exists. Each effective farmer adds 1 beans to the manor stash every 90 s. Each effective medic heals every player inside the base building by 1 health per second. `GuardStrength`, `CraftSpeed` and `EngineerLevel` are the effective counts for the raid and crafting systems, and `OutpostWatch(building)` is 1 for a keeper and 2 for a scout.

Every 180 s the roster eats one item per two survivors (rounded up) from the stash in the order beans, bar, soda, water; survivors with the most missed meals eat first. An unfed survivor misses a meal and leaves after 3, with a banner. The timers are not saved.

## People panel

The N key opens `GameHud.People`: capacity, one row per survivor (name, trade, a role button that cycles through open roles, an outpost chooser while on the Outpost role, Dismiss), the reasons locked roles are locked, and the totals above. Role and dismiss requests go to the host (`RpcSurvivorAction`).
