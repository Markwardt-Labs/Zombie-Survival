# Gadgets, locks and traps

## Bag gadgets

Pressing the slot key of a gadget uses it (`GameWorld.UseGadget`, rules in `GadgetRules`). All lures run on the host and the effects are broadcast.

- Whistle: shrill blast that draws every awake wandering non-elite zombie within 700 px of the zone to the blower's spot (`ZombieActor.Lure`: walk there, wait a moment, wander again). Zombies that are chasing keep chasing. 2.5 second cooldown, not used up.
- Thrown gadgets leave the hand with the same overhand throw as thrown weapons and take effect when they come down (`ThrowRules.ReleaseSeconds` plus the flight).
- Firecracker: thrown 160 px ahead (an arc, backing off from walls). On landing the bang draws wanderers within 500 px to the bang, not to the player.
- Flare: thrown the same way, burns 25 seconds as a bright red light (`FlareLight`) in streets, rooms and tunnels. Zombies within 160 px lose track of players (`GameWorld.Floodlit` also counts flare glare, so their detection range shrinks and chasers are dropped); stalkers, awake or lying in wait, within 480 px are drawn to the light instead. At most 12 burn at once. A zombie blinded by a flare or standing in a smoke cloud shows a forearm across its eyes (`FigureTell.Blinded`, worked out on every machine from the flares and patches it holds).
- Molotov: thrown like a flare, it burns 7 s on the ground in a 46 px patch (`GroundPatch`, `PatchVisual`, `GameWorld.Patches.cs`), 7 damage to each zombie in it every half second, and draws wanderers. Flames stand over the whole patch, behind and in front of whoever is in it (`GroundFireRules`).
- Smoke bomb: a 110 px cloud for 14 s in which zombies lose track of players every half second, drawn as a heap of puffs as wide as what it does.
- Caltrops: a trap (`TrapKind.Caltrops`) placed like the others; the zombie that steps on them is held 2.5 s and takes 6 damage. Laid flat traps (bedroll, caltrops, glass) sort a little behind their spot (`TrapVisual.SortLift`), so a figure on them is drawn over them.
- Flashbang: thrown like a firecracker. The white flash leaves every zombie and hostile survivor within 95 px reeling for 4 s (elites and gang leaders a third of that, hive mothers not at all, a runner keeps running) and the dead forget who they were after; blows during the daze do not end it, and the dazzled hold a forearm across their eyes (`FigureTell.Blinded`). The bang draws wanderers within 360 px.
- Pipe bomb: thrown, lies 2.8 s with its fuse spitting (`LitBomb`, a ground patch of its throw kind) and draws wanderers within 240 px, then blows (`BlastEffect`, `GameWorld.Blasts.cs`): 120 damage at the middle falling to 45 at 85 px to zombies and hostile survivors, 45 to wild dogs, fuel spills catch and noise carries 600 px. Like all player traps and throws it spares players, the party and their dogs. The thrower gets the kills. A save made while a thrown thing is still flying, or a bomb still sputtering, keeps it as a bundle where it lands, so it is not lost.
- Map fragment and parchment map: name one location (now and then two) the player has not found yet and the tier allows, from the pool and weights of a search of papers, and are used up; with none left to name they are kept (`GameWorld.ReadMap`, `Docs/Components/Locations.md`). A rumour of untouched rooms still names the nearest building with 6 or more unsearched containers (`GadgetRules.NearestRich`).
- Radio parts, keys, lockpicks and armor (worn from the inventory panel, see `Docs/Components/Combat.md`) have no bag use (radio parts are an ingredient of the field radio, which a marshal takes once a day as evidence for 3 reputation).

Flares are replicated with their remaining seconds and each machine counts them down; players joining get the current flares and traps in `RpcGadgetState`.

## Locks

`LockPlan` decides from the world seed which containers are locked, so nothing is sent: about 12 percent of lockable containers in the planned districts and 6 percent in Suburbs and Midtown (open furniture such as fridges, shelves, bookcases and counters is never locked). Opening is the search itself and so part of the searched set. `LockRules` picks the method: the old key (used up), the lockpick set (5 second hold, 25 percent to snap, and the two halves then drop to the floor on every machine), or forcing with a crowbar, hammer, screwdriver, tire iron or halligan in hand (8 second hold, 20 durability). A locked container gives the best of three loot rolls. Safes always need the key whose id the plan gives (`key_a` brass or `key_b` iron); `KeyPlan.PlanAll` hides each needed key in an ordinary unlocked container of the same district and the host adds it to that container's loot.

A container that can still be searched wins over a staircase prompt where their reach overlaps (`ContainerReach.BeatsStairs`); once searched the stairs show again.

## Field items

`ItemCatalogField` (22 items, 18 recipes, `FieldRules`, `GameWorld.FieldItems.cs`): a repair kit mends the held weapon by 45 percent of its full condition (more at a Repair Rack) and an armor patch kit does the same for worn armor; binoculars report roughly how many of the dead stand at each end of the street and a compass the bearing of the tracked place, both as a speech bubble with no HUD; a bedroll is rolled out as a deployable (`TrapKind.Bedroll`, `BedrollRules`, one per player, saved in `PlayerSave.Bedroll`, synced like traps) in a street or room where nothing awake is near: E rests on it (35 percent health and stamina, once every 3 minutes; until then the bedroll lies rumpled for every player, the owner's wait being kept on the host as the bedroll's `TrapState.Timer`) and makes it the place the player wakes after dying, R rolls it up, and an awake zombie within 60 px tears it apart. The wait left is kept with the player in the save (`PlayerSave.BedrollWait`) and given back on load or rejoin. A cooking pot makes hot food heal more, a thermos eases the cold snap, a whetstone saves weapon wear, a poultice heals 34 and a tonic cures sickness, and a dog biscuit is the cheapest dog food. New loot replaces weights in minor entries of the same table (`ItemCatalogField.Swaps`), so container totals do not change.

## Traps

Bear trap, spike trap, wind-up alarm and tripwire are placed at the player's feet from the bag in streets and rooms, six per player (`TrapRules`, `TrapRoster`). The host owns the roster, tells every machine on placement, spring and removal, and sends it to joining players. Armed traps are kept in the save (`SaveData.Lying`, `LyingData`) under the name of the player who set them, with an alarm's remaining ring and a struck tripwire's remaining wait; spent ones are gone. A restored or left-behind trap belongs to nobody until a player of that name is in the game (`TrapRoster.Claim`, `RpcTrapOwner`): it still goes off, without experience or salvage. They only affect zombies and wild dogs (`Docs/Components/Ferals.md`). A bear trap roots the zombie for 5 seconds and bites for 25, then is spent; a spike trap deals 40 once and breaks; the alarm rings 20 seconds and draws wanderers within 450 px every 2.5 seconds; a tripwire clatters when anything walks over it, its tin cans hopping on the wire (`RpcTrapRattled` for peers), and rearms after 8 seconds, hanging slack with its cans on the ground and then half drawn up until it is ready (`TrapVisual.Slack`). The owner picks an unsprung trap up with E.

## Prewarm

`ArtPrewarm` has the zombie sprite sheets (every kind and look), the survivor sheets per weapon style and the views of nearby zones ready after the loading screen is gone. The sheets and the art of a room are painted on worker threads, three pieces at a time (`PrewarmQueue`); the main thread only makes textures and builds views, within 4 ms per frame, and leaves a frame alone when the last one was over 50 ms. Actors that need a sheet that is not ready (`ActorSprite.ShowSurvivor`, `ShowZombie`, `ShowHostile`) paint it in the background and show it when it arrives instead of stalling a frame. Beyond that first set, `GameWorld.UpdateZoneWarm` starts painting the art behind every door, gate and stairs within 320 px of the local player (a room's props, walls and floors, or the chunks of a street) on the worker threads, two zones at once, so walking through a door only makes textures; it makes no nodes. `--noprewarm` turns both off and `-- --auto=prewarm` prints the worst frame times with and without it (`--part=door` walks up to the front doors of buildings and goes in, printing the worst frame of each entry).

## Set lantern

An oil lantern used from the bag is set down lit (`TrapKind.Lantern`): it counts as a trap for the limit, saving, joining and picking up, is never stepped on or spent, throws a warm light of 150 px (`TrapVisual`) and every 3 s draws wanderers within 200 px to it.

## Fourth wave traps

Glass trap (kind 6: 8 damage, holds a zombie 1.5 s and leaves a cut that bleeds 2.5 a second for 6 s) and fire trap (kind 7: a jar of fuel breaks into a short fire patch, shorter in rain). The Trap Shed project raises the limit from six to eight traps per player (`ProjectGoods.TrapLimit`).

## Fifth wave

The Trap Shed limit is now enforced on the host as well as the client (`TrapRoster.Place(..., shed, extra)`), and Mechanics (Spare Wire) adds one more. Sprung traps give Mechanics experience, hold longer with Tight Springs and may give back scrap.

## Sixth wave gear

Medic's bag (medicine heals 15 percent more while carried) and tool roll (crafting keeps materials 5 percent more often) are bag gear in `GearRules`. Twelve foods and remedies start `VitalState` conditions through `ItemCatalogSixth.Vitals`.
