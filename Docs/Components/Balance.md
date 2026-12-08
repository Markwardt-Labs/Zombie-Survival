# Balance

`Source/Balance` is a headless audit of the economy and the pacing, with no world and no random state of its own. `--auto=balance` (run it with `xvfb-run`, `--out=<dir>`) prints the whole report and saves it as `balance.txt`; `BalanceTests` asserts the invariants on a smaller survey.

## Supply

`LootSurvey` generates sample cities (seeds 12345, 7 and 99, 14000 rolls for the report and 9000 for the tests; a single city is too uneven to pace against, seed 7 alone is short of wire and fittings) and rolls the real `LootTable` for every district, building kind and container kind that occurs, in proportion to how often it occurs, then averages the items per search of each district (`DistrictSupply`, which also keeps the containers, buildings, street strips, walking distances and zombies per building). Street containers count with the building type of the manor, which boosts nothing. A city holds about 1100 containers: 336 in the Suburbs, 307 in Midtown and 63 to 92 in each later district, so a looter who opens 80 percent of them (`RouteModel.Thoroughness`) finds only a few thousand items in the whole game. Loot is finite, so what the campaign asks for must be a fraction of that.

## Route and income

`RouteModel` turns a district into minutes: 0.95 s to search, the walk to the next container and the next door at 100 px per second, 5 s at a door twice per building, 4.5 s per zombie (scaled by the group's zombie count and health), a street prop at 6 s, and the round trips home when a 16 slot bag fills (45 items, 70 s of round trip per group). That gives 13.5 s per search in the Suburbs and 32 s in Old Town. Only 40 percent of play time goes into the route (`Focus`; the rest is the base, healing, elites, outposts and the night), so a player opens about 1.8 containers a minute in the Suburbs and empties them in 150 minutes, and all eight districts in about 11 hours. The report lists the minutes to empty each district and the income per minute of the key materials in each.

## Campaign

`EconomyPlan` lists everything the base pays for in buying order: every project in the group of its source (later when it needs a specialist, found once communications are connected, or another project), the eight researches after the Laboratory, and the barricades of the outposts claimed on the way (4 planks, 4 nails and 2 scrap each, one in group 1 and two in each later group). Crafted parts (generator parts, the turret kit, rail oil) are broken down to what they are made of. The groups are connected at minutes 45, 95, 165, 255 and 540. These are assumptions about clearing source buildings and killing their guardians, chosen to match the pacing targets; the economy is judged by how little it holds a purchase back after it opens.

`EconomyModel` plays the campaign minute by minute: the looter searches the open district that gives the most of what is still missing (a player who knows where things are), supply crates add 0.06 loot events a minute, raids add scrap, 20 percent of everything found goes to other uses, planks and wire are crafted from scrap and nails when short, and a purchase is paid as soon as the storage holds it. At the default focus the first three projects are paid at minute 45 (target 45 to 75), every group 1 project at 85 (105), group 2 at 112 (150), group 3 at 213 (240), group 4 and the research at 319 (360) and the beacon parts at 540 (540 to 720). At focus 0.3 groups 1 to 4 run late (123, 147, 292 and 371) and the beacon parts still hold at 540; at 0.5 everything is earlier. The test survey (the same three cities with 9000 rolls) gives group 1 at 81, group 2 at 136, group 3 at 210 and group 4 at 321, and the beacon parts at 540. A few purchases of a group wait up to 45 minutes on planks, chemicals, wire or gears, and none longer.

`SupplyCheck` compares the total cost of every item with the containers and crates that give it (the load: need over supply after the 20 percent of other use). The campaign is paid for by loot alone. Sheet is the tightest at 0.91, then bricks, gears, wire and electronics at 0.75 to 0.84; the limit is 0.85 (the test allows 0.97). Sheet sits above it with or without the new loot. No item asked for is unobtainable, and none needs more than three dedicated hours of searching: the hardest are the sledge at 542 minutes (also crafted or traded), charcoal at 165 (crafted at the kitchen too, and a rare dumpster find) and glass at 117. Waterfilter, found in the Waterfront and crafted at the purifier, is the only loot nothing consumes.

The second content wave (field items, three optional projects, repair, kennel and bunk room) was placed by replacing loot weights: every new item takes weight from an older, minor entry of the same container (`ItemCatalogField.Swaps`), so container totals and the materials the campaign is paid with are unchanged, and the new optional projects stay out of the pacing. Rush orders, hold and sweep jobs and the dog pack, power outage and caravan events add no campaign items. The only measured shift is group 1 to 3, which came out 5 to 15 minutes earlier at the default focus.

## Food

`UpkeepModel` runs the real `SurvivorRoster` (harvests every 90 s, meals every 180 s, one item per two survivors, a survivor leaves after three missed meals) with farmers, the Garden Beds project and a steady flow of food loot, for every way trades can line up with the places in the roster, and reports the worst. A full roster of 15 (11 regular and 4 specialists) eats 2.7 items a minute, a farmer brings in 0.67 (1.33 with a farmer or cook trade, two trades in seven), and the garden 0.33, so 4 farmers with the garden feed it with room to spare and 3 are needed on average. A third of the regular survivors farming therefore always feeds everyone. With no farmer a full roster eats the 12 item starting stash in two meals and misses meals from minute 6 even with a quarter of the search time going to food, and a roster of five lasts about half an hour: unfarmed rosters drain, the small ones slowly.

## Special locations

Special location deals (`Docs/Components/Places.md`) keep the trader margin, are capped per day, give no project, source or beacon part, and only turn loot into other loot or short buffs, so the economy model is unchanged; their price, margin and item checks are in `PlaceTests`.

## Raids

`RaidModel` plays one raid with the real rules: `RaidPlan.Count` raiders, `RaidPlan.Kills` per 6 s tick for 100 s. The reasonable build (guards on half the survivors, a soldier counting double, half the projects built in buying order) holds every raid from group 1 to 5, with nobody at the base and with players there at half rate, with at least a 10 percent margin at the weakest point and about 2.7 times capacity late. The bare build, with every project that adds no defense and no guards, never holds. The final raid is played tick by tick with `BeaconPlan`: waves every 30 s, the defense of projects, guards, 2 per source and 1 per manned outpost, and the time limit. A fully developed base (defense 77, 160 zombies) wins at 270 s with nobody at the base and 400 s with players, a base with only the beacon parts and every source (defense 34, 134 zombies) loses with 26 and 80 zombies left at 540 s.

## Co-op scaling

`CoopRules.ZombieFactor(players)` is the one rule: 1 + 0.5 per player past the first, so 1.0, 1.5, 2.0 and 2.5 for one to four players, and 2.5 at most (the performance ceiling). `CoopRules.Scale(count, players)` rounds to nearest (halves up) and never goes below the count; `CoopRules.ScaleCap` scales a cap the same way, and `ZombieRoster.Scale(count, group, cap, district, players)` multiplies the group density and the cap by the factor, so one player is exactly the old result. The player count is `Players.Count` on the host when a count is decided. The report, `RaidModel`, `RouteModel` and `EconomyModel` model one player and do not apply it; a base raid or the final raid with more players is harder for the same defense.

## Tuning

Project costs, recipe and research costs and loot weights are tuned for the loot alone, with no objective rewards, so the numbers to change are in `BaseProjects`, `Recipes`, `ZombiePowers` and `LootTable`; `BalanceTests` and the report say whether the pacing targets and the supply limit still hold. Containers per building and items per search are fixed by the interior generator. The final raid has a 10 s defense tick and kills a twelfth of the defense per tick. The Garden Beds project adds half a bean to every harvest.

## Not modelled

Floor size does not change the loot: interiors are bigger (floors of 900 to 2100 px, up to three rows of rooms) but a building holds about 4.4 to 4.6 containers as before, because `ChooseSearchables` picks about a quarter of a room per floor. Zombies per building follow the floor area through `InfestationRules.Crowd` (between 1 and 1.8 times the plain 2 to 5), which `LootSurvey` applies to its zombie count too.

Safehouse caches, secret stashes, hostile drops, trader barter and survivor request pay are extra supply the model ignores. Elite fights, outposts and the group connection times are inputs, not results, and the group connection times are a guess. Players present in a raid kill zombies themselves; only the defenders are counted. Multiplayer shortens every time, since each player searches.

## Added content

The 41 items of `ItemCatalogExpanded` enter the loot without changing any container's total weight: `ItemCatalogExpanded.Swaps` and `DistrictSwaps` move weight from older, non-critical entries (never planks, scrap, nails, cloth, sheet, bricks, gears, springs, fittings, electronics, wire, fuel, chemicals or medical staples) to the new ones, through `LootTable.Swapped`. Optional base projects are left out of `EconomyPlan` and cost between 25 and 79 in `ItemValues`, like the existing ones. Copper goes into the submachine gun; the water filter remains the only loot nothing consumes.
