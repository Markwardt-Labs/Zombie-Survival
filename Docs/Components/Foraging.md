# Foraging

Activities for food, scrap and water in the streets. Pure rules and data live in `Source/Foraging/`, the art in `Source/Art/Animals/ForageArt.cs`, and the world glue in `GameWorld.Foraging.cs`.

## Sites

`ForagePlan` seeds the sites of every street (`ForageSite`, numbered from one, the same on every machine so only their state is sent): ponds (three at the Waterfront and none anywhere else), plant sites (berry bushes, herb patches and mushroom logs along the sidewalk, weighted by district), rain barrels along the back of the street and up to five car wrecks per street taken from the existing car props. A second pass, from its own stream so no older site or id moves, adds wild plants (wild onion beds, young apple trees and nettle stands; up to three a street, fewer Downtown and in Military, as many as find clear ground). They keep clear of doors, props, encounter pieces and spots, and the first three placed in a city are one of each. A pond, plant site or barrel that would stand hidden behind a parked vehicle, stall, sign or encounter piece such as a stopped bus (`ForagePlan.Hidden`) moves along the street to the nearest free spot in view, without changing any other site.

## Actions

- Fishing: with a fishing rod in the bag, hold E at the near edge of a pond. A bobber drops in the water and a line runs from the rod; after 6 to 14 seconds something bites, 30 percent sooner in rain and again with a feather lure in the bag (the bobber then carries its feathers). `ForageRules.RollCatch` gives a perch, carp, trout, catfish or the rare pike (fresh fish; more trout, catfish and pike at the Waterfront), a crayfish (likelier in rain), an eel (only at night) or junk (about one cast in five, less with the lure: a boot, can, bottle, line, sealed jar, tin of nails, radio or lunch tin). The catch lies on the bank for 4 s where every player in the zone sees it, live ones flopping (`CatchNode`). Walking away cancels the cast. Peers draw the bobber and line of another player who stands at a pond with the rod out.
- A picked plant shows bare (leaves without fruit, stalks, stumps) until it regrows, and a rain barrel shows its water in the mouth and as four gauge pips (`ForageLook`, `ForageNode.Refresh` reads the synced `ForageState`); a pond looks the same whatever was fished. Plant beds and rain barrels block movement (`ForageRules.Block`). A picked plant shows green growth over the last 40 percent of the wait (`ForageLook.PlantStage`). While anyone holds a basket under it the plant sways and a few leaves drift down; drawing water dips a tin bucket, and a barrel with water has a bucket beside it, a downpipe over its mouth and a drip falling into it while it rains (`ForageNode.Tend`, from the work byte of every player in the zone).
- Plants: hold E for 2.5 s (shorter with Scavenging) to pick 2 to 4 berries, herbs, unknown mushrooms, onions, apples or nettles, now and then some herbs or berries besides. Nettles sting bare hands for 3 health (the figure flinches) unless work gloves or cloth are in the bag. A picked site regrows after one game day (720 s of `PlayedSeconds`).
- Wrecks: R strips a wreck for scrap, nails and sometimes springs and gears, once per wreck; a stripped one has a wheel, bricks, a panel, wiring and bolts lying at its foot on every machine. A crowbar, tire iron or halligan makes it take 3 s instead of 6.5 s. E still searches the car's glove box where there is one.
- Rain barrels: a storm adds one unit every 20 s (13 s with the Purifier) up to 4. Holding E empties a barrel into clean water, or purified water with the Purifier.
- Snares: a snare (3 stack) is set from the bag at the edge of a street, away from other snares, up to 3 per player. Left for at least 2 minutes it may hold a rabbit, rat or squirrel (small game) or a wood pigeon (the bird and some feathers), and shows which one; the likelihood grows with time and the outcome is a function of the seeded roll and the elapsed time, so every machine draws the same "caught" snare. Only the owner checks it (E) or takes it back (R).

Eating an item raw can make the eater sick through the existing illness rules (`ForageRules.SicknessChance`: unknown mushrooms 60 percent, small game and pigeon 50, crayfish 45, eel 40, fish 35). Cooking at the base (recipes `cookedfish`, `cookedrabbit`, `roastpigeon`; `mushroomstew`, `boiledcrayfish`, `bakedapple` and `nettlesoup` at the Kitchen; `smokedeel` at the Smokehouse) removes the risk. The harvest dishes are hot food and are eaten from a plate. Fish, small game and cooked food are also dog food.

## Papers in the streets

Mailboxes, kiosks, vehicles and the other street containers that can hold papers roll a chance to name a location when searched, like furniture does (`Docs/Components/Secrets.md`, `Docs/Components/Locations.md`).

## Items

Ten items in `ItemCatalogForage`: fishing rod, snare, berries, herbs, unknown mushroom, fresh fish, grilled fish, small game, roast rabbit and mushroom stew. The rod and snare turn up in tool, trunk and crate loot. Thirteen more in `ItemCatalogHarvest`: onion, apple, nettle tops, eel, crayfish, pigeon, feathers, the feather lure (3 feathers and a wire) and the five new dishes. Survivors may ask for apples, onions or fish.

## Authority and saving

Actions go to the host (`RpcForageAct`) with the cost already taken from the actor's bag and refunded on refusal. The host rolls loot, updates `ForageState` and broadcasts it (`RpcForageState`, also sent to a joining client), and tells everyone what came out of the water (`RpcForageCatch`) and whose line carries a lure (`RpcForageLure`). `SaveData.Forage` stores picked times, stripped wrecks, barrel water, snares and the fish count. A catch grants Scavenging xp and counts for the achievements Gone Fishing, Forager and Man's Best Friend (`PlayStat.FishCaught`, `Gathered`, `DogsBefriended`).
