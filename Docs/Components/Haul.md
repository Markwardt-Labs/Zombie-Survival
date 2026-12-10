# Handcarts and salvage

Goods too big for any bag lie in the streets and are wheeled home on a handcart. Rules and state live in `Source/Haul/`, the art in `Source/Art/Haul/` and the world glue in `GameWorld.Haul.cs`.

## Setting out

Each street gets one handcart and two salvage piles where there is room (`HaulPlanner`, a random stream of its own, so nothing the city generates moves), the starting street close to where the players begin. Piles are lumber, bricks and sandbags, scrap iron, tinned stores, medical stores or machine parts, weighted by district. The host sets them out once; a save from before them has them set out on loading.

## Wheeling

E takes the handles of a standing cart; one cart per pair of hands. The cart rolls ahead of its holder, who walks slower with every load (84 percent of a walk empty, 60 percent full), cannot sprint and cannot run the cart into walls or props. Another survivor or a party member close by lends a shoulder, which gives back much of the speed and shortens heaving. A rolling cart rattles: it is heard farther than a footstep, farther when full, and wandering zombies come to look. A blow, an attack, a tool, a hiding place or any other action puts the handles down.

Alleys, the manor gate and the rubble edge let a cart through. Doors, stairs and ladders do not: going through one leaves it behind.

## Loading and bringing home

A cart takes three loads. E at a pile with a cart beside it heaves the load on (3 s); the bare pallet stays and goods gather on it again after three game days. At the base door, an outpost door or in the manor yard once the manor is reached, E carries all the loads in and their materials go to the base storage. Elsewhere, R at a standing cart prises the top load open and gives half of it to the bag (what does not fit lies at the feet).

## Looks

The holder leans into the cart with both arms out (`PushArt`), the wheel turns as it rolls, the cart swings round when its holder turns and every load is drawn roped onto the bed (`HaulArt`). Carts and piles are the same on every machine.

## Authority and saving

A client takes or sets down the handles at once and asks the host (`RpcHaulAct`), which checks the ask and tells everyone the whole state (`RpcHaulState`, also to a joining player). A held cart's place follows its holder on every machine, so nothing is sent while it rolls. `SaveData.Haul` keeps carts, their loads and the piles. A player who leaves lets go of their cart.
