# People under attack

Every human figure except hostile survivors can be hunted by zombies, fights back or runs, and can die. The pure rules are `NpcRules`, `NpcTargeting` and `NpcKeys` (`Source/Npcs/`).

## Who

- Waiting survivors (`SurvivorActor`) and party members (`PartyActor`): own actors, see `Docs/Components/Survivors.md` and `Docs/Components/Party.md`.
- Everyone else is a `NpcBody` on the host (`GameWorld.Npcs.cs`): the person of a special location and the extra residents of some places (kind `Hand`, `Docs/Components/Places.md`), the trader at a stall, a stranger, the people of a street encounter and recruits at work in the base rooms, yard or roof. The host makes a body for each one in every zone a player is in (`NpcSpecsIn`, once a second) and drops it 10 s after the last player left. Their figures (`SpecialActor`, `TraderActor`, `StrangerActor`, `EncounterFigureNode`, `CrewActor`) idle as before and follow the body only while it is fighting, running, walking back or dead (`NpcLink`). The node stays at the post, so the figures are `IPostedFigure`: the talk reach and the action marker use `FigureSpot` (where the body has gone) and speech bubbles `FigureOffset`.
- Not simulated: wardens (scenery of the base street, no body), dogs and pets, hostile survivors, the raid guards in front of the base (a number, see `Docs/Components/Survivors.md`).
- Hostile survivors and zombies ignore each other, and hostiles do not attack these people either.

## Where they turn up

People and pack mates who arrive while the game runs (the trader, strangers, camp members, the rest of a zombie pack) are put on open ground, never inside a prop; the trader and strangers also stay out from behind tall pieces and off each other (`StandingRoom`).

## Choosing a target

A zombie looks every 0.5 to 1 s (`NpcTargeting.RetargetDelay`) at every human it has noticed in its zone: the players it senses (the usual notice rules, stealth and hiding included), party members, discovered survivors and bodies (range from their noise like a player's, any distance for an aggressive zombie). `NpcTargeting.Pick`: one it can hit without moving is taken first (a player wins a tie, and it keeps the one it hits); otherwise it keeps its last pick while that one is among the nearest (within 170 px of the nearest, at most 6); otherwise it takes the one the fewest other zombies already go after (`GameWorld.CountHunters`), a hash of its id and theirs breaking ties. A player counts as 10 percent closer. About one active horde zombie in three (`NpcTargeting.PassesPlayersBy`, fixed by its id) passes the players by while it can see anyone else: it picks the same way among the party members, survivors and bodies within 420 px along its zone with no shut door between, however much closer a player is, so a horde on a player still falls on the people around too; it still swings at a player who steps into its reach. So a pack splits over a player and the people around them, and a zombie never swings at someone else while a player is in reach. A zombie hunts only people in its own zone and finishes a swing before it looks again.

## Fight or run

Every 0.25 s a person adds up the threat of every zombie within 260 px (`ZombieActor.Threat`, weighted 1 to 0.4 by distance) and compares it with the limit `1.3 x (own power + friends' power)` (`NpcRules.Decide`). Power comes from health, damage taken and weapon (`NpcRules.PowerOf`; a civilian 1.3, a survivor 2.3, a soldier 2.8, a player 2.3); friends are players, party members, survivors and bodies within 220 px, counting less the farther they stand. At or below the limit they swing at the nearest zombie (7 to 12 for a recruit, 4 to 8 for a civilian) and step up to it within 90 px. Above it they run away along the street or room for at least 2.5 s and until the threat is below 70 percent of the limit, keeping each direction for at least a second (`SurvivorDefenseRules.FleeHeading`); one that cannot get farther away for half a second turns and fights for 3 s before trying to run again. They never leave their zone. When the threat is gone they walk back to their post and their figure idles again. A person lying hurt in an encounter neither fights nor runs.

## Waiting poses

Calm people (the person and residents of a place, strangers, traders) do more than stand: `NpcIdleRules.Pick(key, seconds, hour, context)` gives each a slot of 15 to 35 s from their key, about two slots in five stay plain, and the rest take a pose from the ones the context allows: sit (only on a chair, stool, bench or sofa that stands beside or behind the post, `NpcIdleRules.FindSeat`: the figure moves onto it and is lifted by `SeatLift`), lean back, read, look out, stretch, pace (all), hold their hands out to a fire that burns by their post and turn to it (`GameWorld.HeatSpot`, as often as a habit), hammer (those with a bench or tool), stir (cooks) and write (clerks and traders); guards never sit or sleep, and people at home sleep under a blanket from 22:00 to 5:30, but only with a cot, bedroll or bed in the same room section (`NpcIdle.BedIn`, `NpcIdleRules.FindBed`: the nearest within 520 px sideways and 130 px behind the post, only the figure lies there while the body stays at the post): the figure then lies on the bed (`BedLift`) with a faint warm night light so it shows in the dark; leaning needs a side wall within 36 px and faces away from it. `NpcIdle` (`Source/Game/NpcIdle.cs`) applies it to the figure, with the slots run on the day clock (`NpcIdleRules.ClockSeconds`, so every peer sees one pose) and hooked into places, strangers, traders, waiting survivors (`SurvivorActor`) and the idle crew of a base (`CrewActor`), the last two with poses only and no pacing: the poses are painted as 2 to 4 frames per look by `IdleArt` on a worker the first time (`FigureAnimator.IdlePose`, `FigureRenderer.DrawIdleProp` for the book, board, ladle and blanket; the hammer pose holds a claw hammer) and `ActorSprite.SetPose` shows them in place of the standing idle. A talk, a work clip, a fight or flight (`NpcLink.Follow`), a zombie within 240 px or a player closer than 90 px (stays stirred until 140 px) ends the pose at once. Pacing moves only the figure, at most 20 px (`NpcIdleRules.PaceRange`): a stroll at 22 px a second with a stand at each end and a slowed step, and one who stops pacing, or is out strolling when the player opens a conversation, walks back to the post, with rummaging and turning to a player waiting until they are there; the `NpcBody` and its collision never move. Hammering and stirring are done on something (`WorkStand`, `WorkStandArt`: an anvil on a stump, a pot over embers on a crate): someone whose trade or held tool calls for it keeps the piece beside their post, on the side with free floor, and faces it while at work; people at work on the pavement after the beacon bring it out only while they use it. It blocks nothing. Five chores of the quarantine join them (`NpcIdleRules.Allowed(context, hour)`): eating from a bowl at the noon and evening tables (`IsMealHour`), mending a garment by day, cleaning a rifle with a rag (guards most), reading a folded map and rubbing the hands against the cold from 19:30 to 6:30; people reading, mending, writing or studying the map after dark work by a candle, a small warm light at the hands (`NpcIdleRules.NeedsLight`, `NpcIdle.SetCandle`).

## Dying

A figure first seen when its person already lies dead, or has been down for two seconds or more, only lies there, as for someone who joins late or walks in; party members and waiting survivors do the same (`SurvivorDefenseRules.LiesAlready`).

Civilians have 100 health (a trader 110, a recruit 150), take 30 percent less per blow (40 percent for a recruit), are safe for 0.8 s after a blow and heal 0.8 per second after 5 s of calm. A downed party member that is hit again dies (2 s of protection after going down). At 0 health the body lies 20 s and the key goes into `SurvivorRoster` `Fallen` (saved in `SurvivorData.Fallen`, sent in the welcome message and by `RpcSurvivors`; older saves have none). A dead person cannot be talked to, their figure is gone once the body is, and they do not return. Per kind:

- Extra resident of a place: gone for good; the keeper stays. When the keeper and every extra resident are dead the place takes zombies again.
- Person of a place: the place has no one to serve any more. The journal still knows the place; nothing else depends on them.
- Trader: the stall packs up 20 s later; the next trader comes after the usual wait.
- Stranger: gone; their id is skipped when new strangers are made.
- Person of an encounter: the encounter offers nothing any more (`EncounterHasFallen`).
- Recruit at work: leaves the roster, so the role, the outpost they kept and the guard strength they gave are free at once.
- Party member: the same, and the figure disappears.
- Waiting survivor: as in the Survivors doc.
- Specialists (waiting or recruited) are the exception: they are only knocked down for 20 s and get up with half health, so a campaign cannot lose one. A recruited one lying down is saved with the seconds lain (`LyingData.CrewDown`); a waiting one is not.

## Network

The host decides; every 0.1 s `RpcNpcFigures` sends position, clip, facing, health and dead for the bodies that are engaged or dead (unreliable channel 2). Other machines move the figure from it. Calm bodies that are hurt are sent as well, with whether they are engaged, so their wounds show everywhere.

## Check

`-- --auto=npcfight --part=street|flee|place|survivor|crew` (default all) puts people among zombies and prints `NPCFIGHT` lines every second: what the zombies hunt, how the people stand, frame times; `NPCFIGHT FAIL` when every zombie keeps to the player, a runner stands still, someone is not back at their post or a frame takes over 60 ms.

## Weather

People who are not players dress for the sky outdoors (`WeatherWearRules`, `ActorSprite.FollowWeather`): rain gear, hoods or an umbrella in rain and hail, thick coats, wool caps and scarves in a cold snap, sun hats in a heatwave and a cloth over mouth and nose in dust and smoke. Armor and helmets stay on. The choice comes from the look and the synced weather, so every machine dresses a person alike and nothing is saved.
