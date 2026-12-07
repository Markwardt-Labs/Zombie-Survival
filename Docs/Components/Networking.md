# Networking

ENet. The host owns zombies, doors, loot and the director. Clients own their own movement and inventory. Players are replicated with unreliable snapshots at 20 Hz and zombies at 15 Hz. All RPCs live on `GameWorld` at a fixed node path. A joining client receives the seed and current state through one welcome RPC, then generates the city locally; loot is deterministic from the seed.

A player's look is sent in the join request and the roster. Changing it later goes to the host with `RpcLook`, which relays `RpcLookChanged` to every other peer.

The host sends the hour to clients every 5 seconds with `RpcTime`, and it is also in the welcome message. A player toggles the flashlight with `RpcFlashlight` to the host, which relays `RpcFlashlightChanged`; the roster carries the current state.

## Campaign systems

Everything below is host authoritative: the host applies a change and tells everyone, and a client only asks.

- Campaign: `RpcCampaignAction(action)` (client to host: base, outpost, release, project, research, beacon, crafted, `claimnode:id`, `releasenode:id`) and `RpcCampaign(json)` (host to all: `CampaignData` with base, outposts, lost and blocked ids, projects, powers and counters). `RpcNotice(text)` shows a long message, and `RpcBanner` a banner, on one or every machine.
- Survivors: `RpcRecruit(id)` and `RpcSurvivorAction(action, id, argument)` (role, dismiss and the like) go to the host, `RpcSurvivors(json)` returns the roster.
- Party: `RpcPartyHold(hold)` (client to host, the Y key) and `RpcParty(bytes)` (host to all, unreliable on channel 2, about ten times a second) with the figures of every party member.
- Elites: `RpcEliteData(json)` carries the sources whose elite is dead. The elite bit of the kind byte in `RpcZombies` marks a living elite.
- World events: `RpcWorldEvent(kind, left)` for the running event, `RpcEventSite(...)` for a site that appeared, `RpcOpenSite(id)` (client to host) and `RpcSiteOpened(id)` for a search of one.
- Hostiles: `RpcHostiles(bytes)` (unreliable on channel 2) holds every hostile survivor, `RpcHostileData(json)` the camps and the outposts lost.
- Defenders: `RpcRaidState(on)` (host to all, reliable, on change and every 2 s while a raid is on) lets clients draw the guard puppets, and `RpcDefenderStrike(zone, position)` (unreliable) plays one kill's slash or shot and blood on clients; the puppets come from the replicated roster.
- Rubble: `RpcClearRubble(id)` to the host, `RpcRubbleCleared(id)` to everyone.
- Hazards: `RpcHazard(...)` draws a patch of gas or fire, `RpcPoison(damage, kind)` and `RpcSlow(seconds)` hit one player's machine.
- Routes: `RpcClearBlock(id)` (client to host) asks to clear a blocked outpost after the 8 second hold; the host checks the player stands at it. The incident timer, ambush spawns, thefts and blockages run on the host only and reach the others through `RpcCampaign`, `RpcBanner` (sent to the players inside the district for an ambush warning) and the normal zombie snapshots. Claiming a station takes its materials from the local bag first, then sends `claimnode`.
- Illness: `RpcInfect()` (host to one player) after a zombie hit rolled an infection. The illness itself lives on the machine of its player and is saved with that player's `PlayerSave` (`Infected`, `Sick`); the host only keeps what a joining or saved player had. Vehicle speed and fuel are also local: each machine works out the ride of every zone from the shared projects, and only the local player burns fuel.
- Trader, safehouses and campfires: the host owns the trader and the campfires. `RpcTrader(json)` and `RpcCampfires(json)` (host to all, also sent to a joining client right behind the welcome message), `RpcTradeBuy(visit, offer)` and `RpcPlaceCampfire(zone, point)` (client to host, the payment or kit has already left the client's bag and is given back on refusal), `RpcRespawnSet(building)` (client to host, stored for the save) and `RpcCacheRefilled(zone, container)`.
