# Hazards

## Streets

Some things in the street punish carelessness and reward a plan: cars whose alarm is still wired, puddles of leaked fuel and patches of broken glass. Rules and state live in `Source/Hazards/`, the art in `Source/Art/Hazards/`, the nodes in `Source/Game/` (`LiveCarNode`, `FuelSpillNode`, `GlassNode`) and the world glue in `GameWorld.StreetHazards.cs`.

### Placing

`StreetHazardPlanner` works from the city and a random stream of its own per street, so nothing the city generates moves and old saves get the same hazards. It runs as the last step of generating the city (`CityMap.StreetHazards`), before any handcart or heap stands in a street, so every machine and every load plans on the same ground. Each street gets at least two live cars (parked vehicles, never wrecks), one fuel leak and two patches of glass, more on long streets, with an early car near the start. Leaks tend to lie beside a live car. Nothing is placed on a gate, an encounter, a blocked spot or behind a prop that would hide it. Buildings, roofs and tunnels have none.

### Live cars

A red dash light blinks on an armed car (steady with reduced flashing). A swing that reaches it, a shot that meets it, a thrown molotov or firecracker beside it, burning fuel next to it, running into it head on, or now and then a chasing zombie blundering into it sets it off. The Car Alarm world event trips one near the players. For 22 seconds the car wails and honks, shudders and flashes its amber lamps, and calls the wandering dead from 640 px to itself, so it works as a lure. E beside a wailing car rips out the horn wire. A car goes off once.

### Fuel leaks

A rainbow film on the road with a jerry can tipped in it. Gunfire (not a silent weapon), a molotov, firecracker or flare, or any open flame lying in it (fire patch, campfire) lights it. The flash is heard from 700 px and the fire burns for 14 seconds (rain, snow and hail shorten it), hurting whoever stands in it: players, zombies, party members, hostile survivors, waiting survivors, the other people of the city and dogs, tame or wild. Everyone in it wears the flames of a burning figure. People, dogs and pets jump to the nearest clear ground and will not walk back in (a downed party member cannot move and is spared; pets take no damage; a blow can still throw a raider into the fire); wandering zombies shy from it like other fire. Kills of zombies and raiders count for whoever shot it. It burns once and leaves a scorch. E at the can drains one fuel from a leak that has not burnt.

### Broken glass

A strip of shards and a bent window frame. Walking over it crunches and draws zombies from 260 px, running from 380 px, and crouching makes no sound. Zombies crunch on it too, which gives away one coming up behind.

### Telling the player

The first sight of each kind is a line the survivor says aloud and unlocks its hint (`HintPlan.Hazards.cs`).

### Authority and saving

The host decides every touch, alarm and fire and tells the others (`RpcCarAlarm`, `RpcSpillFire`, `RpcSpillDrained`, the whole state to a joining player). Clients ask to silence a car or drain a can. `SaveData.StreetHazards` keeps spent cars, burnt leaks and drained cans; a save made during an alarm or a fire loads with it over.

## Indoors

Rooms of buildings away from the starting street can hold rotten floorboards and sagging ceilings, more often the more ruined the building. Rules, planner and state are in `Source/Hazards/` (`IndoorHazard*`), the art in `Source/Art/Hazards/IndoorHazardArt.cs`, the node in `IndoorHazardNode` and the world glue in `GameWorld.IndoorHazards.cs`.

`IndoorHazardPlanner` runs after every other room planner, with a random stream of its own per floor, so nothing the city generates moves and old saves get the same hazards. A floor has at most one of each. The ground all round a hazard is walkable and clear of doorways, gates, containers and furniture, so it never blocks a way and can always be walked around, and none lies where furniture standing in front would hide much of it. The manor, the starting street, special places, safehouses, secrets and buildings with a waiting survivor have none. The base and its outposts count as repaired.

Only players and the dead set them off. Party members, tamed dogs and pets mind their feet: they walk round rotten boards and the holes they leave (a bird on the wing flies over).

**Rotten floorboards** are a dark sagging patch with a split board. Creeping across is safe. A walking step makes them creak and crack, which draws the dead from 140 px; staying half a second more, or running on them, breaks them: a crash heard from 420 px, a little damage and a twisted ankle (half pace for 8 s). Walking into the hole later is a short stumble. A chasing or lured zombie goes straight through and is held by the legs (7 s from whole boards, 4 s in a hole); idle ones do not trigger them.

**Sagging ceilings** hang from the top of the back wall of a back room, drip, trickle dust over a ring of flakes and now and then groan. A loud noise (a gunshot, firecracker, whistle, alarm trap or breaking floor) within 260 px shakes one loose, though a silenced or silent weapon does not; it falls 0.9 s later and leaves a heap and a hole. It hurts whoever is under it: players for 16 damage (and holds them), the dead for 45 (and holds them), and party members, other people, raiders and tame dogs for 16. A downed party member is spared and pets take no damage.

The first sight of each is a spoken line and a hint. The host decides every step and fall (`RpcIndoorHazard`, the whole state to a joining player) and `SaveData.IndoorHazards` keeps cracked and broken floors and fallen ceilings.
