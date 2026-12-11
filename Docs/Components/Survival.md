# Survival

Each player has a body to keep going: food, water, rest, warmth and wet clothes, plus fever and festering wounds. Rules live in `Source/Survival/` (`SurvivalState`, `SurvivalRules`, `ClimateRules`, `NutritionRules`), the world glue in `GameWorld.Survival.cs` and the poses in `PlayerActor.Body.cs`. The short water sickness (`IllnessState`) and the short effects of food and medicine (`VitalState`) work beside it.

## Needs

Food, water and rest run from 100 down to 0. On Normal an idle survivor empties water in 25 minutes, food in 35 and rest in 48; sprinting, walking, night (rest), cold (food), heat and fever (water) speed them up. Easy runs at 0.6, Hard at 1.3 and Nightmare at 1.6 of that.

- Food and drink restore needs as well as health and stamina (`NutritionRules`): every food feeds or waters, soups and juicy food do both, coffee and stimulants give rest. The inventory shows what an item gives. It can be taken at full health when a need or ailment wants it or it starts a condition.
- Rest comes back from sleep: a safehouse bed, the base, an outpost cot or a place's bed restore it all, dry and warm the sleeper and halve a fever; a bedroll gives 60; sitting by a fire gives it slowly. The sleeper lies down under a blanket for a moment (`TellPulse.Nap`, so peers see it).
- The base table serves one dish to the hungry or hurt and one drink to the thirsty from storage, nothing else (`TableRules`); the plate or cup shows in the hands only when something was served.
- A counter service that serves food or a drink feeds and waters (`PlaceRules.Serving`); a warm at the outfitter's stove also dries and warms. A drill, a darn or a resoled boot feeds nobody.

## Water in the city

Sinks, bathroom basins, water coolers, hydrants, drinking fountains, ornamental fountains, troughs and wells already placed in rooms and streets, and the fountain before the manor, can be drunk from (`WaterRules`, `WaterArt`, `GameWorld.Water.cs`). The marker shows to anyone below 90 water, too hot or carrying an empty bottle: one key drinks (35 water), the other fills the bottle with Clean Water or, from foul water, a Water Bottle. Someone who wants no drink fills with the first key. At a cupboard still to be searched the water takes the second key. A clear drink counts as safe water drunk.

- A tap holds 2 drinks, a hydrant 4, a drinking fountain 3 and a cooler what its jug shows (3, 1 or none); a quarter of taps and fountains are already dry. Standing water, wells and the manor fountain never run out. While the water works is connected the pipes have pressure and nothing drawn is counted against them. A thirsty survivor at a dry source is told so when there is nothing else to do there.
- Standing water in fountains is green (except the blue look of the plaza fountain), and so are most troughs; some pipes run rusty. A drink of foul water makes the drinker sick 35 percent of the time. Safe base water runs the pipes clear. The manor yard fountain stands green and does not spray until the base has safe water.
- Drips, the jug level, a rag on a drained spout, weed and flies show each state. The host counts the draws, which are saved (`SaveData.WaterDrawn`), and tells someone whose draw it turns down (the last of it just taken, or the bottle gone).

## Cold, heat and wet

Body temperature runs from -100 over 0 (comfortable) to 100 and drifts toward the air (`ClimateRules.Target`): the hour, the weather (cold snap, rain, hail, wind, heat wave), the place (a room lets in a third, tunnels are cool, roofs colder), wet clothes, what is worn and carried (winter coat, thermos, hand warmers, hot drinks against cold; heavy plate adds heat, a sun hat and canteen cool), sprinting, and any fire close by (`GameWorld.HeatSpot`: campfire, fire barrel, barrel camp, camp fire by a tent, hearth, brazier, patio heater while there is power, burning fuel, the base stove at meals and a base forge or foundry at work or indoors). Candles, lanterns and torches only give light. Rain without rain gear and wading soak the clothes; they dry indoors and fast by a fire.

## Ailments

- Fever: 45 seconds of freezing, or twice as long wet and cold, brings 240 seconds of it. Fever brew, willow bark tea, chicken soup, elderberry cordial, tonic, aspirin, ibuprofen, antibiotics or a medkit break it.
- Festering wound: a bleed left to stop by itself festers 35 percent of the time (less with Medicine skill, more on hard games) for 300 seconds. Antiseptic, iodine, salves, honey, antibiotics or a medkit clean it; a medic at the base speeds it away. This is ordinary infection, not the plague, which survivors are immune to.

A service that cures sickness also breaks a fever and cleans a wound.

## What it costs

Each sign slows stamina recovery (never below 40 percent in all), and exhaustion, parching, freezing and fever slow walking a little. A well fed, watered and rested survivor recovers stamina 10 percent faster. Empty food or water, a temperature beyond 85 either way and a festering wound drain health down to a floor of 35, 20 or 10 percent by difficulty; on Nightmare they can kill. Dying ends what was wrong: the survivor wakes with at least 60 food and water and 80 rest and nothing else, so a save made while they lie dead is not lethal either.

## What shows

There are no bars on the HUD. The figure hunches, slumps, flushes or turns blue, drips and sweats, and standing still shows what is wrong: holding the stomach, a hand at the throat, a yawn, hugging the arms with chattering teeth, wiping the brow, nursing a bad arm with flies about it. The survivor mutters about it in a speech bubble, the screen edges frost over, glow orange or turn a dull red, the Character page has the meters and a card per trouble, and the Journal gets a hint for each. By a fire a standing survivor holds their hands out to it, a sitter does so in turns, and wet clothes steam; each machine works these out for every player. Calm people with a fire by their post warm their hands at it too. Somebody hidden is out of the rain.

## Authority and saving

Needs belong to the machine of their player, like sickness. `PlayerSave.Survival` stores them (a save without it loads fed and rested), clients report them to the host with their profile, and other players see the signs through a needs byte in the player snapshot (`FigureTellRules.NeedsToWire`) and the shared tells for cold, sweat and wet.
