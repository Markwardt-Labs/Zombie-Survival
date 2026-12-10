# Garden

Planter boxes the players set down, sow, water and harvest. Rules and state live in `Source/Garden/`, the art in `Source/Art/Garden/` and the world glue in `GameWorld.Garden.cs`.

## Boxes

A planter box (item `planterbox`) is made from 2 planks and 1 scrap, found with tools and in crates and car boots, or bartered from the farmer. Its number key sets it down ahead of the player in a street, a yard or on a roof (never under a roof or underground), clear of doors, scenery and other boxes; each player has up to 4 out. An empty box is picked up again with E (or R when the bag holds seed). Boxes block nobody.

## Growing

Five crops: tomatoes, sweetcorn, pumpkins, onions and herbs, each from its own seed item. E sows the first seed packet in the bag (a number key on a packet sows that one). A box grows only while its soil is damp: a watering (any water bottle, E, cheapest water first) lasts 300 s and can be repeated once less than half is left, and rain keeps every box soaked. Ripening takes 420 to 780 s of damp soil, a little under or over a game day. Dry plants wait, drooping and yellow; nothing dies. A ripe box is harvested with a hold for 2 to 5 of the produce and 1 or 2 seed, and left as damp or dry bare soil. R digs up a crop that is not ripe. Anyone may sow, water, harvest and take up any box.

Seed is found in kitchen drawers, cabinets, shelves, sheds, crates and mailboxes, comes now and then from the wild beds (`Docs/Components/Foraging.md`) and is made by hand from the produce.

## Looks

The box is a plank crate whose soil is dark when damp and pale when dry. A painted stake names the crop; mounds, shoots, leaves, flowers and fruit show the stage. Hands show through the work byte, so peers see them: a seed packet over the soil, a tin can with drops falling and a basket under a ripe crop (`PlanterNode`).

## Authority and saving

Clients take what they put in from their own bag and ask the host (`RpcGardenAct`), which gives it back on refusal. The host grows the crops once a second and sends `GardenData` (`RpcGardenState`, also to a joining player) only when a box looks or reads differently. `SaveData.Garden` stores every box. A harvest counts as gathering for the achievements.
