# Contracts

A contract board offers three jobs a day for reputation, materials, ammo and medicine. `ContractState` (host owned, mirrored on every machine) holds the board, taken jobs, reputation and counters; `ContractPlan` writes the board from `SeededRandom.From(seed, 970, day)`, so every machine gets the same jobs for the same seed, day, campaign group and difficulty.

## Boards

A board hangs on the back wall of the base building's first room once a Radio Room or Watch Post is built, and on about half of the safehouses (seeded). `ContractBoards.FindX` picks a wall spot that can be stood on, away from doors and furniture. E at the board opens the panel (`GameHud.Contracts.cs`, a `ModalPanel`). The board refreshes every in-game day (720 s); jobs not taken vanish, taken jobs stay. Up to three pay crates stand at the foot of the board, one for each of the last jobs handed in (`ContractRules.PayoutCrates` from the mirrored `ContractState.Completed`). A ribbon is pinned to the bottom rail for each reputation level above the first, gold where the pay rose (`ContractBoardView.ShowRank`). Up to two notes are pinned to the board for the taken jobs that ask for goods (`ContractBoardView.ShowWanted`). While a counting job (not one that carries goods) has been started, a slate over the board carries a chalk row of up to ten strokes for it (`ContractBoardView.ShowTally`). Each taken job with no marker at a site (`ContractRules.TimeOnlyOnBoard`) has a candle on a shelf beside the board that burns down with its time, and an escorted walker carries one in a lantern. A hold job piles sandbags beside its nest a third of the time at a time, with a lamp on the full stack (`AmountShowRules.WatchPile`). A cord over the board holds a paper slip for each job still open and a bare peg for each of the others (`ContractBoardView.ShowOpen`).

## Jobs

Up to 3 jobs can be active, each lasting 2 days (3 for a defense). Kinds that the world cannot place are not offered.

- Clear: put down N zombies anywhere in a district (host counts kills in `HostContractKill`).
- Fetch: bring N items; they are paid out of the bag at hand in.
- Deliver: the parcel goes in the bag when taken; hand it over inside a claimed outpost.
- Escort: a survivor follows you (`GameWorld.Escort.cs`, through doors) to the door of a source building.
- Hunt: a marked, boosted brute walks the district's streets (`ZombieActor.MakeHunted`).
- Survey: walk to 3 flagged street spots (`ContractSites`, away from doors, gates, rubble, encounters and dog dens).
- Defend: the next raid on the base ends without a breach (`HostContractRaidHeld`).
- Salvage: hold E 4 s (7 s without a tool) at a wreck.
- Recover: hold E 2 s at a flagged spot to pick up a lost satchel (a few bandages or cloth on the spot).
- Hold: stand within about 90 px of a flagged spot for 30 to 90 s (the count is kept when leaving); the dead are lured every 12 s.
- Sweep: put down N zombies inside the buildings of a district (`HostContractKill`, room zones only).
- Rush: a fetch (medicine, food or water) with a deadline of three quarters of a day instead of two days.

Finished jobs are handed in at any board. Rewards scale with the campaign group and difficulty and go to the player who hands in. Time that runs out fails the job.

## Reputation

Levels 1 to 10 at 0, 30, 80, 150, 240, 350, 480, 640, 830 and 1050 points, with titles Drifter, Errand Runner, Courier, Scavenger, Fixer, Trusted Hand, Road Warden, Pathfinder, Veteran and Legend of the Board. Perks: traders ask 5 percent less per 3 levels (`ContractRules.Discount`, applied when a trader visit is made, never below the value of what is given), jobs pay 10 percent more from level 5 and 20 percent from level 10.

## UI, saving and sync

The HUD shows one tracker line for the first taken job, and the Journal has a Jobs tab with the level, title, perks and counters. `ContractData` is in `SaveData.Contracts` and the welcome message; changes broadcast with `RpcContracts`, and clients ask with `RpcContractAction` (accept, abandon, turnin, deliver, salvage). Escort positions stream over `RpcEscort`. A delivery not made when it is given up or runs out of time takes back what is left of its parcels from the bag of the player who took it (`Contract.Holder`), also one who has left the game.

`-- --auto=contracts` builds a base with a board and screenshots the panel, tracker and a hand in.

Each kind of job that sends the player to a spot has its own thing standing there (`ContractMarkers.LookOf`, painted by `ContractSiteArt`): a flag (survey), spyglass (scout), beat post with a lantern (patrol), chalked board (canvass), cold cook pot (kitchen canvass), duffel (recover), dug slab and spade (cache), roped tarp (reclaim), crate of jars (pantry), sandbag nest (hold), stool and binoculars (stakeout), candles round a picture (vigil) and crate seat with a thermos (quiet watch). The three waiting looks show the progress (tins, lit candles, mugs). The picture steps sideways from a tree, forage plant, rain barrel or other tall prop that would hide it (`ContractMarkers.ClearShift`); the spot and its reach do not move.

## Fourth wave

A hunt can mark a howler (group 3 and later) or a ripper (group 4 and later) instead of a brute: `ContractPlan.HuntTarget` picks from the job seed, so the board stays the same on every peer, and the kind rides in `Contract.Item` (empty means a brute). Fetch and rush jobs and parcels can now name arrows, quick patches, pressure dressings, iodine, tourniquets, chicken soup and hot cocoa.

## Fifth wave

Five kinds reuse old mechanics through `ContractRules.Mechanic`: Scout (survey, group 1 with two or more sites), Nest (sweep, group 2), Strip (salvage), Medevac (deliver, short clock, needs an outpost) and Chaperone (escort, group 2 with a destination). All runtime code compares `Contract.Mechanic`, so the world markers, journal entries and sync of the old kinds apply unchanged. The Courier Post project adds a job slot (`ProjectGoods.JobSlots`, `ContractState.Slots`) and a day on the clock (`ContractContext.ExtraDays`).

## Sixth wave jobs

Patrol, Bounty, Resupply, Stakeout and Cache play by the survey, hunt, fetch, hold and recover rules through `ContractRules.Mechanic`, with their own text and markers.

## Seventh wave jobs

Six more kinds that play by older rules (`ContractRules.Mechanic`): Canvass (three street spots, a survey), Cull (a large count in a district, a clearing), Haul (a big stack of building stock to a board, a fetch), Vigil (a long watch at a flagged spot, a hold), Courier (a parcel to an outpost within a day, a delivery) and Reclaim (a looter's stash, a recovery). They count as `PlayStat.SeventhJobs` when handed in.

## Ninth wave jobs

Eight job kinds (ration run, supper run, pantry reclaim, quiet watch, kitchen canvass, swarm bounty, gas bounty, plate bounty) map onto the existing fetch, deliver, recover, hold, survey and hunt mechanics (`ContractRules.Mechanic`) and open with the groups (supper, pantry and canvass at 2, swarm at 3, gas at 4, plate at 5). A swarm bounty's marked swarmer comes with its pack. The text is in `ContractTextNinth`; turn-ins count for `ninthjobs`.

An offered job carries a note from whoever pinned it, under its title (`ContractClients`, a pool per mechanic, picked by job id and kind so every machine reads the same one). A taken job drops the note.
