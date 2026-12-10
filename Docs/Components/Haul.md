# Handcarts and salvage

Goods too big for any bag lie in the streets and are wheeled home on a handcart. Rules and state live in `Source/Haul/`, the art in `Source/Art/Haul/` and the world glue in `GameWorld.Haul.cs`.

## Setting out

Each street gets one handcart and two salvage piles where there is room (`HaulPlanner`, a random stream of its own, so nothing the city generates moves), the starting street close to where the players begin. They keep off container search spots, dog dens, lairs, stray dogs and job spots (`HaulPlanner.ClearOfFixed`). Piles are lumber, bricks and sandbags, scrap iron, tinned stores, medical stores or machine parts, weighted by district. The host sets them out once; a save from before them has them set out on loading.

## Wheeling

E takes the handles of a standing cart; one cart per pair of hands. The cart rolls ahead of its holder, who walks slower with every load (84 percent of a walk empty, 60 percent full), cannot sprint and cannot run or swing the cart into walls or props. Another survivor or a party member close by lends a shoulder, which gives back much of the speed and shortens heaving; one who walks behind the cart and faces its way is seen putting their arms to it (`HaulRules.LendsShoulder`). A rolling cart rattles: it is heard farther than a footstep, farther when full, and wandering zombies come to look. A blow, an attack, a tool, a hiding place or any other action puts the handles down.

Alleys, the manor gate and the rubble edge let a cart through. Doors, stairs, ladders and manholes do not: going through one leaves it behind. A cart standing at such a way is taken with R, or with E when it is nearer than a door that has a use for R. Nobody wheels and drives at once: base vehicles are left aside while the handles are held.

A standing cart and a heaped pallet stop people, the dead and their sight like other large props (`HaulBodies`), except in front of a door, alley or stairs, and both turn see-through when something stands behind them.

## Loading and bringing home

A cart takes three loads. E at a pile with a cart beside it heaves the load on (3 s); the bare pallet stays and goods gather on it again after three game days. At the base door, an outpost door or in the manor yard once the manor is reached, E carries all the loads in and their materials go to the base storage. Districts that no alley joins to the manor also have the way underground that leads back: there E passes the loads down to be carried home, three seconds a load, once there is a manor or base to take them. Elsewhere, R at a standing cart prises the top load open and gives half of it to the bag (what does not fit lies at the feet).

## Looks

The holder leans into the cart with both arms out (`PushArt`), the wheel turns as it rolls, the cart swings round when its holder turns and every load is drawn roped onto the bed (`HaulArt`). Carts and piles are the same on every machine.

## Authority and saving

A client takes or sets down the handles at once and asks the host (`RpcHaulAct`), which checks the ask and tells everyone the whole state (`RpcHaulState`, also to a joining player). A held cart's place follows its holder on every machine, so nothing is sent while it rolls. `SaveData.Haul` keeps carts, their loads and the piles. The host takes a client's word on where a cart was set down only near where that player or the cart is known to be. A player who leaves lets go of their cart. Taking a first cart adds the two hauling pages to the journal's hints, and Stats counts the loads brought home.
