# Networking

ENet. The host owns zombies, doors, loot and the director. Clients own their own movement and inventory. Players are replicated with unreliable snapshots at 20 Hz and zombies at 15 Hz. All RPCs live on `GameWorld` at a fixed node path. A joining client receives the seed and current state through one welcome RPC (`WelcomeData`: seed, manor, the searched set, doors, cleared buildings and rubble, campaign, survivors, camps, elites, the running event and the event sites with their age, requests, progress, phase, hour and difficulty, and the saved profile of a returning player), then generates the city locally; loot is deterministic from the seed. The searched set also holds opened locks, found hidden stashes (`secret:building`) and emptied supply caches, so it is the only state needed for them. Right behind the welcome come the trader and campfires (`SendTradeState`), the traps and flares (`RpcGadgetState`) and the story (`RpcStoryState`).

A player's look is sent in the join request and the roster. Changing it later goes to the host with `RpcLook`, which relays `RpcLookChanged` to every other peer.

The host sends the hour to clients every 5 seconds with `RpcTime`, and it is also in the welcome message. A player toggles the flashlight with `RpcFlashlight` to the host, which relays `RpcFlashlightChanged`; the roster carries the current state.

## Campaign systems

Everything below is host authoritative: the host applies a change and tells everyone, and a client only asks.

- Campaign: `RpcCampaignAction(action)` (client to host: base, outpost, release, project, research, beacon, crafted, `claimnode:id`, `releasenode:id`) and `RpcCampaign(json)` (host to all: `CampaignData` with base, outposts, lost and blocked ids, projects, powers and counters).
- Survivors: `RpcRecruit(id)` and `RpcSurvivorAction(action, id, argument)` (role, dismiss and the like) go to the host, `RpcSurvivors(json)` returns the roster.
- Party: `RpcPartyHold(hold)` (client to host, the Y key) and `RpcParty(bytes)` (host to all, unreliable on channel 2, about ten times a second) with the figures of every party member.
- Elites: `RpcEliteData(json)` carries the sources whose elite is dead. The elite bit of the kind byte in `RpcZombies` marks a living elite.
- World events: `RpcWorldEvent(kind, left)` for the running event, `RpcEventSite(...)` for a site that appeared, `RpcOpenSite(id)` (client to host) and `RpcSiteOpened(id)` for a search of one.
- Street encounters: `RpcEncounterAct(key, step, payItem, payCount)` (client to host), `RpcEncounterFlag(key)`, `RpcEncounterBark` and `RpcEncounterReveal`; flags live in the searched set.
- Contracts: `RpcContractAction(action, id, payItem, payCount)` (client to host), `RpcContracts(json)` for the board and taken jobs, `RpcEscort` (unreliable) for the escort survivor.
- Hostiles: `RpcHostiles(bytes)` (unreliable on channel 2) holds every hostile survivor, `RpcHostileData(json)` the camps and the outposts lost.
- Defenders: `RpcRaidState(on)` (host to all, reliable, on change and every 2 s while a raid is on) lets clients draw the guard puppets, and `RpcDefenderStrike(zone, position)` (unreliable) plays one kill's slash or shot and blood on clients; the puppets come from the replicated roster.
- Rubble: `RpcClearRubble(id)` to the host, `RpcRubbleCleared(id)` to everyone.
- Hazards: `RpcHazard(...)` draws a patch of gas or fire, `RpcPoison(damage, kind)` and `RpcSlow(seconds)` hit one player's machine.
- Routes: `RpcClearBlock(id)` (client to host) asks to clear a blocked outpost after the 8 second hold; the host checks the player stands at it. The incident timer, ambush spawns, thefts and blockages run on the host only and reach the others through `RpcCampaign` and the normal zombie snapshots. Claiming a station takes its materials from the local bag first, then sends `claimnode`.
- Locations: each player keeps their own `LocationBook` (found locations, pity, tracked one) and saves it with `PlayerSave.Locations`. The host rolls the papers of a search for the searcher on its copy of their book and tells a client its find with `RpcLocationFound`; a client sends its book with its profile (`RpcProfile`) and the host only adds to its copy (`Docs/Components/Locations.md`).
- Illness: water sickness lives on the machine of its player and is saved with that player's `PlayerSave` (`Sick`); the host only keeps what a joining or saved player had. Vehicle speed and fuel are also local: each machine works out the ride of every zone from the shared projects, and only the local player burns fuel.
- Trader, safehouses and campfires: the host owns the trader and the campfires. `RpcTrader(json)` and `RpcCampfires(json)` (host to all, also sent to a joining client right behind the welcome message), `RpcTradeBuy(visit, offer)` and `RpcPlaceCampfire(zone, point)` (client to host, the payment or kit has already left the client's bag and is given back on refusal), `RpcRespawnSet(building)` (client to host, stored for the save) and `RpcCacheRefilled(zone, container)`.
- Searching: `RpcSearch(zone, container)` (client to host, rooms and streets) rolls the loot on the host, `RpcSearched` marks the key on everyone and `RpcLoot` gives the items to the searcher only. A hidden stash is `RpcSecret(building)` to the host and `RpcSecretFound(building)` to everyone. The host puts an emptied supply cache back after 20 minutes with `RpcCacheRefilled`.
- Ranged: `RpcShoot(zone, position, right, item)` goes to the host after the shooter's machine has spent the round and the wear, so ammunition is only ever taken from the shooter's own bag; the host finds the hits once (`HostResolveShot`), hurts zombies and hostiles and broadcasts the tracer with `RpcShotFx`.
- Gadgets: `RpcWhistle`, `RpcThrowGadget(flare)`, `RpcPlaceTrap(kind)` and `RpcPickupTrap(id)` go to the host (the item has already left the bag and is given back when refused); the host answers with `RpcThrown`, `RpcBang`, `RpcFlareLit`, `RpcTrapPlaced`, `RpcTrapSprung` and `RpcTrapRemoved`. Traps only act on the host.
- Animals: `RpcDogAction(action, id, argument)` (client to host: befriend, feed, guard, along, command; the food has already left the bag and is given back on refusal), `RpcDogRoster(json)` (host to all, also sent right behind the welcome) and `RpcDogs(bytes)` (unreliable on channel 2, ten times a second) with the figures of the dogs. Strays are drawn locally from the seeded plan.
- Pets: `RpcPetAction(action, id)` (client to host: tame, home, along) and `RpcPetRoster(json)` (host to all, with the nature state and behind the welcome). Pet figures are simulated locally from the roster and the owner position; nothing else travels.
- Foraging: `RpcForageAct(action, id, point)` (client to host: fish, plant, scrap, barrel, snare_set, snare_check, snare_take) and `RpcForageState(json)` (host to all, also sent right behind the welcome) with picked times, stripped wrecks, barrel water and snares.
- Story: `RpcStoryBeat(id)` to everyone and `RpcStoryState(done, ending)` to a joiner. Speech bubbles, subtitles' timing, the crew and the ending screen are decided locally from replicated state.
- Settings and key bindings are client local and never sent; no host rule reads them.
- Saved players: the host keeps the bag of each client (`remoteBags`, seeded with the saved bag when the client joins and updated by `RpcInventory`) and writes it to the save when the client leaves or the game is saved. Illness and tracking are kept as they were at join.

Co-op scaling: only the host decides populations (`CoopRules.ZombieFactor` of `Players.Count` when a horde, a building, a roof, a lair, an event, a route ambush or a raid is made), and clients receive the zombies through the usual spawn messages, so no count is sent or agreed on.

## Verification

Unit tests: `NetworkSyncTests` (welcome round trip with the searched set, secrets, caches, doors, sites and the returning player's bag, trap snapshot, trader and campfire JSON, shot payload, story id list, kept profile of a leaving client).

Two peer runs (`Source/Debug/AutoPilot.NetSmoke.Sync.cs`, one `xvfb-run godot --path . -- --auto=... --port=N` process per peer): the host `--auto=netsynchost --host`, the client `--auto=netsyncclient --join=127.0.0.1 --name=Other`, then a late client (`netsynclate --name=Late`), a rejoin under the saved name (`netsynclate --name=Other --rejoin`) and a client that joins at the final raid (`netsyncfinale`). Every machine prints a digest (`GameWorld.DebugNetDigest`: campaign, outposts, survivors, requests, searched set hash and count, found stashes, base stash hash, story ids, doors, traps, flares, campfires, trader stock, event sites, party count) at fixed marks and the hosts' digests are compared with the clients' in a 6 second window; hour, director phase, peer count and the bag are machine local and left out.

Verified with two peers: street container, two room containers and a hidden stash searched by the client (host rolled the loot, searched sets and found stashes identical); a stash and a room container searched by the host seen by the client; three pistol shots by the client cost the client three rounds and the host's rooted target about 22 health each, once; three traps placed by the client mirrored on the host, a bear trap springing on the host and shown on the client, the tripwire picked up again; the trader deal paid out of the client's bag with the stock cut on both; a campfire lit by the client at night; a supply crate opened by the client; the safe bed (respawn stored on the host) and the cache refill; a raid with guards, turret and fence plus a storm started by the host while the client stood at the base (the client saw the guards and their strikes); the final raid, the win and the ending screen on the host and a client that joined at the start of the raid; a late joiner and a rejoining player getting a digest identical to the host's, and the rejoining player getting the saved bag, skills and respawn back.

Not verified with two peers: the key rebinding screen (client local by design), hostile camps and scouts, routes (ambush, theft, blockage), illness and vehicles on a client, requests and specialists acting on a client's behalf, three or more clients at once, a poor connection (loss, reordering of the unreliable snapshots) and a host that saves while a client is in a building.


## Fifth wave state

Ammo and thrown-weapon recovery, Marksmanship and Mechanics experience, trap salvage and contract slots are decided on the host and reach clients through item grants, `RpcSkillXp` and the contract mirror. Bleed, stealth factors and the new conditions stay local to each machine and are not saved. The new events and zombie kinds are host-run and ride the existing event, spawn and sound broadcasts; the new counters are saved in the living-world counters.

## Sixth wave

Everything new is derived from shared seeds or from state that already travels: finds come from the shared encounter plan, cues and events are chosen on the host and heard through `BroadcastSound`, built projects travel with the campaign, and the local effects (experience, healing, wear, flashlight, bedroll) read `Campaign.HasProject` on each peer. Night raids, the garrison rank and the specialists are host only.

## Seventh wave

Base days, factions, aftermath raids and the dog tricks run on the host from the seed, the day and counters that already travel. Finds, cues and places come from the shared plans. Clothing and armor are local, so the noise of a remote player's plate is not seen by the host.

## Ninth wave

Everything new is derived on each machine from the seed and the synced rosters: bonds, wedding days, the pack sizes, the finds and the trader specials. The host alone rolls the spoilage and the dawn events, changes the stash and the missed meals, and broadcasts them with the stash and survivor updates and `BroadcastCue`. Counters live in the living data like the older ones.

The player snapshot carries a flags byte (hidden, crouched) and the held weapon style and the weapon code (`WeaponLooks`, the look of the item in hand) so remote players crouch and hold their own weapon with its fitted mods (`ModLook`, 16 bits: item code and mod mask); both snapshots also end with a work byte (`PlayerActor.WorkWire`: the tool of a field use or bench job in the low seven bits, the top bit when the figure bends to it), so remote players show the tool and sparks too; the zombie snapshot carries one tell byte. Condition tells (bleeding, sickness, weather) are local and never sent.

## Visual state of the host

`RpcStatus` (reliable) sends the 8 byte `WorldStatus` on every change and to joiners: base day kind, raid type, raid on, horizon smoke, escalation tier, trader rank, warden rank, ashen rank and freed camps. Clients only read it, so day looks, raid banners, smoke and patrolling wardens match the host. The zombie alert stage (idle, uneasy, noticing) rides in bits 6 and 7 of the snapshot `TellBits`. Nothing abstract is drawn for sounds, experience or deposits, so no message carries a ring, pop or glint; zombies and figures only follow their snapshot.

## Peer parity

What the local player shows, every peer shows of them. `PlayerWire` is the one record of a player in the 20 Hz snapshot (zone, position, facing, clip, flags, weapon and mods, health, work byte) and ends with a tells word: the condition and weather tells of the player (`FigureTellRules.WireMask`, so bleeding, sickness, chill, wet, sweat, shiver, filter, grip and lost breath, never a zombie state) and a top bit for a flashlight in its last seconds, so remote beams dim and flicker too. A client sends the same word in `RpcState` and the host relays it, ORing in the poison it knows. One off tells (armor flakes, a snapped blade, a rattle, a vehicle giving up) go with `RpcPulse` and `RpcPulseShown` (unreliable). The sounds of a player's own deeds (search, locks, hammer, doors, bandages, reloads) go through `PlayOwn`, `RpcOwnSound` and `RpcSound` (`OwnSoundRules` lets only known one shot names through, never to the sender); a landed blow and the cry of a hurt player are shared by the host the same way, and a remote swing plays its whoosh when the attack clip starts. Every machine runs the stride of every player in its zone from their position and clip (`TickPeerStrides`): step sounds, prints in the shared `FootprintTrail`, step dust and cold breath. Blood sprays and stains are seeded from zone, point and kind, so a blow looks the same on every peer. Local by design: the screen edges, the blood vignette, notices and notes, the journal and discovery state, and the clothing noise a host never hears.

Two peer check: `--auto=coopparity` on a host (`--part=host --host --port=N`) and a client (`--part=client --join=127.0.0.1 --port=N --name=Other`), both with the same `--t0=<unix second>` about 45 s ahead and a separate `xvfb-run` and `--audio-driver Dummy` each; both take `cp_ROLE_LABEL.png` of the same moment and print `COOPPARITY` lines (`COOPPARITY FAIL` for a mismatch). Unit tests: `CoopParityTests`.
