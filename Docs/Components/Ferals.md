# Wild dogs

Packs of feral dogs that hold some streets. They are separate from the friendly dogs (`Docs/Components/Animals.md`) and the pets. Pure rules and data live in `Source/Ferals/`, the art in `Source/Art/Animals/Feral*.cs` and the world glue in `GameWorld.Ferals.cs`.

## Where

`FeralPlanner` picks packs from a random stream of its own per street, so nothing the city generates moves and old saves get the same packs. The starting street and the manor street never have one, and a city has at least two. The share of streets is highest in the Industrial Zone, the Waterfront and Old Town and lowest in the Suburbs and Downtown. A pack has two dogs in most districts and three in the Industrial Zone, the Waterfront, Old Town and the Military Reserve, plus one more at night (two in the Industrial Zone). One dog leads: scarred, with a dark ragged mane off its neck and shoulders, more health and a harder bite.

Each pack has a den on the pavement: a nest of torn blanket and gnawed bones with a dragged home backpack.

## Behavior

- Calm: the dogs lie, stand and nose about near the den without piling on one another (`FeralRules.Crowds`), roaming farther at night, and howl now and then after dark.
- Warning: someone within 130 px (180 at night, 0.6 of that while creeping) makes them drop their heads, bare their teeth, raise their hackles and growl, spreading into a loose half ring. Backing off calms them. Staying close for 2.8 s, or walking into them, ends in a charge.
- Hunting: they gallop in from both sides and snap. They are faster than a walk and slower than a sprint, and give up past 460 px from the den, when the quarry leaves the street or stays hidden. Their barking draws nearby zombies.
- Driven off: a loud noise nearby (gunfire, a firecracker, a whistle, an alarm, igniting fuel) or an open flame near a dog (flare, molotov, burning fuel, campfire, fire patch) sends them running for a while. Silent weapons do not.
- Fed: with a growling or charging dog near, E throws one item of dog food (`DogRules.Food`). The pack eats, then leaves people alone for a while.
- Broken: a pack that loses its leader or half of the dogs that are out runs and does not hunt for a while. Killed dogs never come back.

Dogs also bite zombies that come near, and zombies claw them back. Melee, shots, thrown weapons, burning ground and fuel and party members hurt them; a dog in burning fuel wears flames, jumps clear and will not walk back in. A companion dog barks at a pack that squares up and snaps at a feral beside it, and pets hide from one.

## Traps

Wild dogs set off the traps of the players as zombies do. A bear trap holds a dog by the fore paws (`FeralState.Held`) for as long as it holds a zombie, then leaves it lame; spikes, caltrops and glass lame it, and a fire trap burns it. A lame dog hitches along at under half its pace and drips blood. A tripwire rattles. The trap is spent, salvaged and counted as with a zombie.

## Den

While no dog guards it (dead, run off or eating), E searches the den once: food, scraps and one useful thing (`FeralLoot`), granted through the normal loot path.

## Sync and saving

The host runs the packs and sends the dogs in view as a byte snapshot ten times a second (`RpcFerals`); clients show puppets. Clients ask to throw food (`RpcFeedFerals`) or search a den (`RpcSearchDen`). The dead, searched dens and broken packs travel as json (`RpcFeralData`) on change and to a joining player, and are saved in `SaveData.Ferals`, which also keeps how long a broken pack still stays away; saves without it load with every pack whole.

A pack stays out for 90 s after the last player has left its street.
