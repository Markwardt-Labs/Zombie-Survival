# Signal pistol

A player calls the supply plane. Rules live in `Source/Signal/`, the art in `Source/Art/Signal/` and the world glue in `GameWorld.Signal.cs`.

## The call

The signal pistol (item `signalpistol`) lies in safes, armories, military crates, cargo, lockers and car boots, or is made from 3 scrap, 1 spring and 1 pipe fitting. Its number key fires one flare from the bag under open sky (street, yard, roof). The figure holds the pistol over its head and a red flare climbs, hangs for 20 s lighting the street and sinks (`SkyFlare`), also for whoever comes into the zone or joins while it burns; the dead within 800 px walk to the place it was fired from. 7 s later the plane crosses and drops one of the four airdrop crates (`Docs/Components/Events.md`) 70 to 320 px away, clear of every player, planter box and way out. When it lands in a street a few more of the dead come to the noise.

The plane flies once per game day (720 s of `PlayedSeconds`) for all players together. A call made too soon gives the flare back and the caller says so.

## Falling crates

Every crate a plane drops, called or from the random airdrop, comes down the same way (`DropVisual`, driven by the age of the event site): the plane crosses with blinking lamps, the crate swings under a striped parachute over a growing shadow, lands in a puff of dust and leaves the chute lying beside it. It cannot be opened, and is in nobody's way, until it has landed (`EventSite.Falling`, 8 s). Calls have two achievements of their own.

## Authority and saving

The host decides (`RpcSignalAsk`) and tells everyone to show the shot (`RpcSignalShot`); the crate is an ordinary event site. `SaveData.Signal` keeps when the plane flies again and a flare it has yet to answer.
