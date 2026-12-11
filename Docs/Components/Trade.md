# Trade, safehouses and campfires

## Wandering trader

There is no money, so the trader barters. A trader (`TradeVisit`, owned by the host) sets up in the street of a player (a random one standing in a street) 6 to 14 minutes after the last one left, so a visit starts every 12 to 20 minutes (`TradeRules.NextWait`), and stays 6 minutes. Nothing announces a trader arriving or leaving: they are simply found in the street. In the last minute (`TradeRules.ClosingSeconds`, `TradeVisit.Closing`, set by the host) the trader stoops over the goods and tied bundles stand at the stall. The trader is a friendly figure that stays at the stall until zombies come (then they fight or run, and can die: the stall packs up 20 s later, `Docs/Components/Npcs.md`) with a wide brimmed hat (`SurvivorLook.Accessory` 5, drawn by `FigureRenderer.DrawTraderAccessory`) at a stall (`TraderArt`: striped awning, shelf, counter drawn in front, big backpack). The stall never stands within 90 px of a door or alley or at the manor, and the host moves it along to ground where no wreck, heap or other prop stands in or before the cart (`StandingRoom.Stall`).

`TradePlan.Offers(seed, visit, district)` makes 6 to 8 deals, one of them the rare one, from the seed. Each deal asks items from the bag for one stack of goods, with stock 1 to 3 (the rare deal 1). `ItemValues.Of` gives every item a value from 1 to 40 (a few set by hand, the rest by kind and by how small its stack is) and the asked items are always worth at least 25 percent more than the goods (`TradePlan.Margin`). Suburbs and Midtown traders sell food, medicine and materials (and the campfire kit) and take materials, food and medicine. Later districts sell that district's items without weapons plus the heavy items (armor, generator parts, turret kit, rail oil) and take materials only. The rare deal gives a weapon of the district, 2 medkits or a research part for a bundle of two or three kinds of item.

E at the stall (within 46 by 26 px, prompt `E  Talk to NAME`) opens a conversation with the trader (`Docs/Components/Dialogue.md`: who they are, the stall, a few fixed swaps, small talk); "Show me your goods" opens the trade panel over the talk (`GameHud.Trade.cs`, `Docs/Components/NpcPanels.md`: goods with prices as item chips on the left, the bag with what each item is worth on the right, the standing and the day's price lean in the foot); closing it goes back to the talk. While a zombie is within 300 px of the stall the marker over the stall shows the trade icon crossed out (prompt "Zombies too close to trade") and buying is refused. Buying pays out of the local bag first (the goods must fit once the payment has left it), then asks the host (`RpcTradeBuy`), which checks the visit, distance, stock and zombies, takes one stock and grants the goods, or gives the payment back with the reason (also for a deal made as the trader left). Visits are not saved.

Special locations (`Docs/Components/Places.md`) barter across a counter in the same way, with their deals worked out from `ItemValues` at the same 25 percent margin (10 percent for friends) and a daily cap on each. Their deals are the choices of the counter nodes of the dialogue and show in the same shop panel (`Docs/Components/NpcPanels.md`).

## Safehouses

`SafehousePlanner` picks from the seed one building in twelve in the suburbs and midtown and one in eight in each later district, never the manor, a source building or a survivor or specialist building. After the city is generated, `GameWorld.InitSafehouses` adds to the ground floor of each (so ordinary furnishing and its random stream are untouched) a safe bed (`safe_bed`, a flat camp bed) and a supply cache (`supply_cache`, a blocking searchable crate). Nothing marks them.

E at the bed ("Rest here (set respawn)", refused while zombies hold the building) heals and refills the player, makes the building their respawn point and saves the game on the host. `RespawnLocal` then puts the player beside the bed instead of the start or the manor yard (a base infirmary still wins, raising the player where they fell and leaving a `FieldDressing` there). The respawn building is stored in `PlayerSave.Respawn`; for a client the host keeps it after `RpcRespawnSet`. Each player who will wake at a safehouse bed or their bedroll has their belongings beside it (`RestKit`: a rucksack in their shirt colour, boots, a photograph and a lantern; players sharing a bed take turns left and right of it). The host sends who wakes where (`RpcRestMarks`, also to a joining client) and every machine lays them out.

The cache gives a bandage or two, some food and often a little more. The host puts it back 20 minutes after it was searched (`HostCacheTick` takes the key out of the searched set and sends `RpcCacheRefilled`); after loading, an emptied cache starts a new 20 minute wait.

## Campfires

The campfire kit (`ItemCatalogTrade`, made at a base from 3 planks, 2 cloth and 1 fuel can, or bought) is used from the bag in an open street (not a room, tunnel or the yard) between 19:30 and 6:00, at least 120 px from another fire, at most 8 burning (`CampfireRules.PlaceBlocker`). The pit goes just ahead of the builder, or to the nearest spot within reach where nothing standing in the street is drawn over it, and never in the water of a pond (`CampfireRules.PlaceSpot`). The kit is spent first and the host (`RpcPlaceCampfire`) lights the fire or gives the kit back. A fire burns 6 minutes, in its last 90 seconds low over charred logs and in its last 30 as embers in ash with less light (`CampfireRules.Stage`, counted down on every machine), lights its surroundings (`FireLight`), heals players within 80 px by 1 health per 2 seconds, and wandering zombies do not walk within 140 px of it (`CampfireRules.Deflect`, used by `ZombieActor.Wander`; chasing zombies ignore it). E within 60 px sits by the fire on a log, facing it, on every machine (E again or any movement gets up): stamina comes back fast and healing is a little better. The host owns the list (`RpcCampfires`); fires are kept in the save with the time they have left.

### Cooking over a campfire

A fire cooks raw food with no kitchen (`CookRules`, `CookArt`, `GameWorld.Cooking.cs`). Beside it E puts on the first thing in the bag that can go on, and the number key of a raw food puts that one on instead of eating it; R then sits.

- Spit: fish, small game, pigeon, eel (Roast Eel, only from a fire), raw bacon and mushrooms.
- Embers: potatoes, two apples, sweetcorn and eggs.
- Pot (needs a cooking pot in the bag, one per fire, with the same ingredients as the kitchen recipe): mushroom stew, boiled crayfish, nettle soup, pumpkin soup and tomato soup.

A fire holds three dishes, in sight of everyone: on a stick between two forked posts, in the ash at the front, or in the pot. Each goes from raw through browning to done (golden, steaming, a sizzle or a simmer), catches (darker, gray smoke, a hiss) and burns (black, thick smoke). E takes off what is done or burnt, the one nearest burning first; what is not done yet can be taken back with R. A spit takes 24 s and keeps 30 s more, embers 30 and 40, a pot 36 and 50; a low fire cooks at 0.7 of that pace and embers at 0.45. Burnt food gives charred scraps. A fire that goes out leaves what was on it in a bundle where it burned. Anyone may take any dish.

Cooking players take from their own bag and ask the host (`RpcPutOnFire`, `RpcTakeFood`), which gives the food back when there is no room. The dishes ride in the campfire list, saved with each fire and resent every 3 s while something cooks.

## Moving prices and standing

`TradeMarket` reprices every visit's offers (`GameWorld.PricedOffers`, after the contract discount): a daily wobble per item of at most 10 percent either way (fixed by the world seed and the day), up to 10 percent more when the players bought the item lately and up to 10 percent off what is asked when they sold it lately (`MarketMemory`, which fades one unit a day), 5 percent off a deal of three goods or more, the standing cut, and the stock rotated by one up or down inside 1 to 4 (the rare offer is exempt). The factor stays in 0.8 to 1.25 and a deal never asks for less than the goods are worth. `Standing` (reputation, survivors, guardians killed, raids repelled, outposts held, five tiers) cuts prices by up to a tenth, makes traders and place keepers greet the players more warmly and sets the dialogue flags `standing.*` and `deed.*`. The journal keeps the last 60 deals of the local player (`BarterLog`: day, who, what was got and what was paid, nothing about what was not bought).

## Regional specials

`TraderStock` gives each district three goods of its region. `TradePlan.Offers(seed, visit, district, day, chance)` appends one of them as a regular deal (never twice, never the rare deal) with the chance `TraderStock.Chance` (45 percent, 20 more with a trade board, 15 more with a scout); the good turns over every two days. The host prices it with the rest (`GameWorld.PricedOffers`), so all machines see the same list.

## Stall dressing

`TraderActor` dresses the stall from what the world knows (`SocialVisualRules`, `SocialArt`), redone every two seconds: a chalkboard by the stall with an arrow up or down when the day's prices are dear or kind (`TradeMarket.DayMood`, `SocialVisualRules.Lean`; nothing floats over the stall), bunting then a flower pot then a banner for the standing tiers (`StallTier`), a string of rank pennants over the awning for the trader rank, a stack of crates that follows the mean stock (one more for a glut of what is asked, one fewer when goods were bought up lately, a tipped empty crate when scarce, sacks for a glut), the regional special set out on the counter, up to two kinds of goods the last buyer paid (`TradeVisit.LastOffer`, `Deals`, sent with the visit so every machine sees them; the stall reads the current visit object because a client replaces it on each broadcast), and an awning tint per district. All of it is cosmetic and derived from the visit, the market memory and the standing, so every machine draws the same.

## Trader mood

`TradeMarket.DayMood` gives the average price wobble of a trader's goods for a day: an arrow over the trader up when dear, down when kind, and a heart from the second rank on.

The line over the day's deals is one of six greetings, taken by the number of the visit (`TradePlan.Greeting`).
