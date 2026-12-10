# Party

A player can take up to 3 recruited survivors out of the base as a party, and the Handcar Line and Boatyard projects speed up travel in the tunnels.

## Joining

The party is a survivor role (`SurvivorRole.Party`). It is always open, but one leader holds at most `PartyRules.MaxMembers` (3) and a specialist cannot join. The role button in the People panel cycles to it; the host (`GameWorld.HostSurvivorAction`) stores the name of the player who asked in `SurvivorMember.Leader` and refuses silently when the leader already has 3. Party members are saved and synced with the roster, so membership and leader survive saving and joining. They never count as guards, crafters or other workers while travelling. Cycling the role again sends them back to Idle at the base; nothing returns them on its own except the rules below.

## Figures

`PartyActor` is a walking survivor (its seeded look, a weapon from its trade: Soldier machete, Scout pipe, Cook and Farmer frying pan, the rest a knife). The host (`GameWorld.HostPartyTick`) keeps one figure per party member whose leader is in the game, beside the leader, and thinks for each. Other machines get a puppet from the roster plus the 10 Hz snapshot `RpcParty` (zone, position, clip, facing, health, down and hold flags, on the same unreliable channel as zombies) and draw it the same way. A member has 60 health, regains 0.3 per second (3 per second inside the base building) and has no needs beyond the roster's meals.

Following (`PartyRules`): the members of a party take slots in the order they joined and each trails the leader 40 to 80 px horizontally (slot 0 keeps 40 to 60, slot 2 keeps 60 to 80) on the side they are already on, each on its own lane, walking only when out of their band and faster the farther behind they are. A member more than 900 px behind in the same zone is put back beside the leader. Two who would stand in each other shoulder apart, and one standing by a leader who searches turns the other way to watch (`PartyRules.Watching`). Routes use the same `NavGrid` as zombies. When the leader is in another zone the member walks to the gate toward it (`CityMap.NextGate`), waits 1.1 s plus 0.7 s per slot and crosses, so the party arrives a few seconds after the leader, in streets, rooms, stairs and tunnels alike. With no route a member is brought over after 5 s.

Fighting: every quarter second a member picks the nearest zombie or hostile survivor in its zone within 230 px of itself (46 px while holding) and within 460 px of the leader, walks up and swings every second or so for 8 to 14 damage (`GameWorld.PartyStrike`, up to two targets), taking the three plain blows in turn. Kills count like any other; a hostile killed gives its loot to the leader.

Ailments: a member who missed a meal stands and walks hunched (`PartyRules.Posture`), and one who is hungry, sick from foul water or wounded shows it with a pose, sounds and a bubble line every 45 s while the local player is near, as the crew at the base do (`AilmentShow`, `Docs/Components/Survivors.md`).

Talking: E next to a party member opens a conversation (`Docs/Components/Dialogue.md`) with status, needs and hold, follow and go home orders. Hold and follow: the Y key (`GameInput.Party`) toggles all of the player's party between holding position (they still fight what comes in reach) and following; the host keeps the flag per leader and it is shown in the snapshot.

## Saving

The save keeps each member's health, downed state with the seconds lain and place, and which leaders told their party to hold (`LyingData.Party`, `LyingData.Holding`). One who lies or holds comes back where they were, the others beside the leader; a member whose leader leaves the game comes back as they were when the leader returns.

## Zombies and going down

Zombies hunt a party member like any human near a player (`ZombieActor.Party.cs`, `world.PartyInZone`, `IZombieQuarry`; `Docs/Components/Npcs.md`): detection is the same as for a player, using the noise of the member, and a pack splits over the player and the party. A zombie already in reach of a player hits the player. A hit hurts the member (`GameWorld.HurtParty`, half a second of protection after each). At 0 health the member goes down (2 s of protection) and lies for 60 s, and a zombie that reaches them and hits them kills them: they leave the roster for good (`GameWorld.PartyDied`). One left alone (`PartyRules.Downed`) stands again with 25 health if the leader is alive, in the same zone and within 1500 px, otherwise leaves the party and goes back to the base idle. A member also leaves when the leader lay dead for 20 s. When the leader leaves the game the figures disappear and return when they rejoin. Hostile survivors do not attack party members. The wait shows (`DownedSigns`, `PartyRules.DownStage`, the seconds in the `RpcParty` snapshot): for the first third the member lies in a spreading pool, breathes hard, waves and calls for help; then binds the wound with a torn strip and breathes slower; in the last third they push up on an elbow and then a knee, and rise from there. A knocked down specialist and a hurt dog read the same course scaled to their own wait (`PartyRules.DownCourse`).

## Escort

Players walking together in a street are less likely to be ambushed by a hostile caravan: each member of a party standing with its leader halves the chance (a soldier counts as two, floor one eighth), see `GameWorld.AmbushFactor`.

## HUD

Under the other players at the top right, a name and a health bar per member of the local party, with `(down)` or `(hold)` after the name. Long lists of players or party members take thin rows when the full ones do not fit the height left above the compass (`HudLayout.PlanRows`, measured through the scale of the interface layer), and past that show as many thin rows as fit with a small `+N` line for the rest.

## Handcars and boats

`TransportRules` gives the ride of a zone: a tunnel zone with `AccessType.Subway` gives a handcar once the Handcar Line project is built (speed x1.6) and one with `AccessType.LargeSewer` a boat once the Boatyard is built (speed x1.8); nothing else changes speed. `GameWorld.UpdateTransport` computes this every frame from the zone and the built projects, which every machine knows, so it sets `PlayerActor.SpeedFactor` for the local player and shows a flat handcar or boat sprite (`TransportArt`, `RideMount`) under every player and party member in such a zone, lifting the figure onto the deck. Party members walk with the same factor. There is no cargo change.
