# Outpost works

Each claimed outpost (building or route node, never the manor or the base) holds one thing the players build there. Rules and state live in `Source/Outposts/`, the art in `Source/Art/Outposts/` and the world glue in `GameWorld.OutpostWorks.cs`.

## The site

On the outpost's own front, at the spot where the least scenery covers it (`OutpostWorkSite`, from the plan of the city only, clear of doors, solid props, search spots, the flag and the keeper), a stack of timber and a chalked slate mark the site. E opens the choice of four works with their cost, paid from the bag, and a few seconds of hammering put one up. R at a built work, held, pulls it down for half the materials and whatever it held.

## The works

- Rain cistern (3 planks, 2 scrap, 2 nails): gathers a bottle of clean water every 160 s, every 40 s in rain, up to 6. E draws it all off.
- Salvage bench (3 planks, 3 nails): a material turns up every 170 s, up to 8, mostly scrap, nails and planks with now and then gears, springs, wire or tape. E clears it.
- Watch fire (3 scrap, 2 planks): E feeds it a plank for 6 minutes of flame, stoked to 18 at most. While it burns the outpost counts 2 more watch against route risk.
- Field cot (2 planks, 3 cloth): E rests, heals and makes it the respawn point, not with the dead close by. A fallen player comes back a step in front of it.

A keeper at the outpost makes the cistern and the bench fill 1.6 times as fast.

## Looks

The timber stack becomes the work: bottles stand by the cistern and the water rises in the slot of its barrel, finds heap up on the bench, the planks beside the brazier count down as the flame sinks, and the cot has a lantern lit after dark and the pack of the player who calls it theirs. A built work is solid. The Base page names the work of each outpost.

## Losing an outpost

While the enemy holds a lost outpost its work is not shown, and its stock and flame are gone; retaking it brings the work back. Giving an outpost up, or moving the base into it, removes the work.

## Authority and saving

Clients pay from their own bag and ask the host (`RpcOutpostWork`), which gives the materials back on refusal. The host ticks the works once a second and sends `OutpostWorkData` (`RpcOutpostWorks`, also to a joining player) when a work looks different. `SaveData.OutpostWorks` stores them; the respawn point of a cot is `OutpostWorkRules.RespawnMarker` in the player's save, ignored when the cot or outpost is gone.
