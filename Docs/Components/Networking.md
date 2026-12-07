# Networking

ENet. The host owns zombies, doors, loot and the director. Clients own their own movement and inventory. Players are replicated with unreliable snapshots at 20 Hz and zombies at 15 Hz. All RPCs live on `GameWorld` at a fixed node path. A joining client receives the seed and current state through one welcome RPC, then generates the city locally; loot is deterministic from the seed.

A player's look is sent in the join request and the roster. Changing it later goes to the host with `RpcLook`, which relays `RpcLookChanged` to every other peer.

The host sends the hour to clients every 5 seconds with `RpcTime`, and it is also in the welcome message. A player toggles the flashlight with `RpcFlashlight` to the host, which relays `RpcFlashlightChanged`; the roster carries the current state.
