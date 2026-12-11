# Hostile survivors

One organized rival group of human survivors, separate from the zombies. Zombies ignore them and they ignore zombies (they do not hunt or fight the other people of the world either, `Docs/Components/Npcs.md`). They are drawn with the normal figure art (`HostileArt`) in their own gear: a dark jacket, maroon trousers and a maroon beanie, and for a leader a dark red jacket and a cap under a shaggy fur collar, a spiked shoulder plate and a red rag (`FigureLook.Chief`, worn over any gang or district gear), each with a bat, pipe, machete or crowbar in hand (`HostileStats.WeaponItem`). `HostileArt.Gear` adds vests, masks, packs and helmets per district and variant, leaders keep their cap and dark red jacket.

## Ranks and stats

`HostileStats` is the one table to tune: scout (38 health), raider (55) and leader (120, shrugs off 60 percent of knockback), with speed, damage, swing cooldown, reach, detection radius and door damage. Health grows with the group as zombie health does. Hostiles walk, chase players in the same street, swing at them (hurting through `GameWorld.HurtPlayer`) and never enter buildings or climb to roofs (a player on a roof counts as inside the building for outposts and raids). Players hit them with the same melee resolution as zombies (`HostResolveAttack`); a body lies 5 minutes and fades out in its last 6 seconds. A scout or raider that is not a leader or camp member runs away once half dead (most of the time). When a leader falls, the members of its band that hold no post and whose crew ever runs break and flee (`GameWorld.BreakBand`), so taking the leader first ends a caravan fight; camp guards, toll crews, wardens, burners and the chain gang fight on. A kill drops one to three stacks of food, medicine or materials, and sometimes the weapon, straight into the killer's bag (`HostileDrops`); leaders carry better things. Which of the plain swings a hostile's last blow was travels in the snapshot, so every machine sees the same one.

## Bands

`HostileBand` groups hostiles with one purpose, and a hostile that finds a player calls the rest of its band within 520 px.

- Scouts: from group 3, while there is a claimed outpost, every 6 to 10 minutes (12 percent shorter per group past 3, `HostilePlan.ScoutInterval`) two or three scouts appear in the outpost's street 420 to 800 px from its door; nothing announces them. They walk to the door and bash it like zombies do, and chase any player who comes near.
- Taking an outpost: when a scout reaches the door and no player is within 700 px (or inside the building) the fight is settled at once by a roll; otherwise it is played out. An outpost with no keeper is taken once its door breaks or after 25 seconds of bashing. A manned one holds against the roll `HostilePlan.HoldChance` (15 percent, plus 20 per watch point of the keeper, plus 12 per barricade on the door, minus 6 per scout past two, at most 90) when the door breaks or the fight is settled. At a held outpost the keeper shoots the scouts down where they stand, with muzzle flashes on every machine; a lost one is given up (`LoseOutpost`) and must be claimed again. Taking an outpost sometimes (15 percent) also carries off 8 percent of every item in the base storage.
- Ambush: from group 3, when two or more players are in the same street within 500 px of each other, with a 10 minute cooldown (the first after 5 minutes) and a 30 percent chance on each check every 5 seconds, a leader and three or four raiders appear 400 to 520 px ahead of the party and go for them.
- Camps: the enemy holds the Industrial Zone (from group 4) and Old Town (from group 5). `HostilePlanner` puts three to five camp members (the first a leader) around the building of the first source of each district from the seed. They stand guard, attack players within about 220 px of the post, chase no further than 380 px from it and walk back. They are placed when a player is within 1100 px in the street and removed again when nobody is within 1800 px; killed ones are never placed again.

Hostile survivors, camps, ambushes and raiders do not scale with the number of players; only zombies do (`Docs/Components/Balance.md`).

## Control

`HostileRoster.Control(district)` is true while any camp member of the district lives. `CampaignState.HeldByHostiles` is set to it, so `IsConnected` (and group completion) treats the sources of a held district as not connected. Killing every camp member frees the district. The killed camp ids and the count of lost outposts are saved in `SaveData.Hostiles`, sent in the welcome message and broadcast by `RpcHostileData` when a district is freed or an outpost lost. Districts the city does not have get no camp. Bands and timers are not saved.

## Network

The host runs all of it (`GameWorld.HostHostileTick`). Hostiles are sent to the other machines 15 times a second on the zombie channel (`RpcHostiles`: id, rank, look, zone, position, state, facing, health or corpse fade), and clients show them as puppets.

A band dresses after the district it roams (`HostileArt.Look` with a district: bandanas and leather in Midtown, glasses Downtown, scrubs and hockey masks in the Medical District, surplus in the Military Reserve, hi-vis in the Industrial Zone, waistcoats on the Waterfront, hooded coats in Old Town; the Suburbs stay plain). Variant numbers and stats are unchanged.

## Looter bands

The Looter band world event (group 3, Midtown on) leaves a wrecked vehicle and a cargo crate with a leader and two to four raiders (a `HostileBandKind.Caravan` band) that fight anyone who walks up; they are ordinary hostiles on the network.

## Howler and Ripper

Zombie kinds 18 and 19 reuse the Screamer and Walker figures with a tint and an outfit (`ZombieRoster.LookKind`, `Tint`, `OutfitOf`). The Howler keeps its distance (standoff 170) and howls again and again while it sees a player; each howl calls the zombies around it (`ZombieActor`). The Howler appears in Downtown and Old Town, rarely, and as a hunt target. The Ripper (Waterfront and Old Town, rarely) is fast, wears an apron and its blows leave a bleed (80 percent). Both are counted by `PlayStat.HowlersKilled` and `RippersKilled` and join the complete collection feat.

## Prowler and Sludge

Zombie kinds 20 and 21 reuse the Runner and Walker figures with a tint and an outfit. The Prowler (health 30, speed 112, detect 250, group 3 and later in Downtown, Waterfront and Old Town) sees much farther at night, when its eyes shine green (`FigureTell.Eyeshine`), and is dull by day, and its claws bleed. The Sludge (health 84, speed 46, 40 percent resist, group 3 and later in Medical and Industrial) poisons like the Drowned and leaves an acid puddle when it dies.

Behaviours that apply to every kind (`ZombieBehaviorRules`): zombies lured by a noise pull in neighbours within 110 px (pack follow, 55 percent each); they shy from fires within 90 px while wandering; they wander more and faster at night; a player below 40 percent health is noticed up to 35 percent farther (wound scent), and a zombie that catches the smell raises its nose and snorts (`FigureTell.Scenting`, synced in the tell bits) with a sniffing sound that each machine plays from the tell, one at a time for a crowd; a hammered door alerts the dead within 240 px for 6 s (at most once in 4 s); and each kind has its own notice factor (`KindNotice`).

## Lurker, rotter and mauler

Lurker (40 health, fast, waits motionless in the dark until a player comes close), rotter (58 health, slow, its blows leave sickness) and mauler (105 health, hard slow swings, resists half). They are appended to `ZombieKind` and join the district pools (Downtown, Waterfront and Old Town lurkers, Medical and Industrial rotters, Military and Industrial maulers). Kills count in `PlayStat` for the achievements.

## Swarmer, miasma and juggernaut

Swarmer (16 health, fast, comes in a pack of three or four around its lead, `ZombieRoster.PackSize`), miasma (76 health, slow, leaves a gas cloud where it dies) and juggernaut (190 health, slow, resists 80 percent, armored, breaks doors at 8). They unlock with groups 3, 4 and 5 and join the district pools (swarmers downtown and on the waterfront, miasmas in the medical and industrial districts, juggernauts in the military and industrial districts). `GameWorld.SpawnPack` adds the pack and is called wherever skirmish and horde zombies spawn. They draw as the runner, bloater and brute and are tinted apart.

## Camp dressing

While a camp holds its district (`HostileRoster.Control`) and its group is reached, `ZoneView.RefreshCamps` stands a tent, a red skull flag and a fire (`FireLight` on cold stones) at the camp. When the camp is freed the tent and flag fade out and the cold stones stay.

## Notice stages and worn gear

`ZombieAlertRules` turns the distance to the player against the shrunk detect range (fog, storm, crouch) and noises into stages that are synced in the snapshot: a zombie just outside its notice halts, turns and sways; one following a noise sweeps its head; one that lost its quarry slumps. `HostileArt.WearTier` dresses hostile bands in worn, patched gear as camps are freed and elites fall.

## Decay looks

Six outfits after the ordinary ones (`ZombieOutfits.Total`, 32 to 37) change only the look of walkers, runners, crawlers and brutes: charred black, waterlogged blue grey with kelp hair, frozen white with scarf and bobble hat, irradiated glowing green in a hazmat hood, a quarryman and a bride in a veil. `ZombieOutfits.Roll` swaps about one ordinary looking zombie in eight for one of them, from the fraction of the roll, by district (burnt downtown and old town, waterlogged on the waterfront, frozen in the military and old town, irradiated in the medical, military and industrial districts). Stats, sounds and behaviour are those of the kind.

## Gangs

Eight crews (`HostileGang`: toll crew, poachers, burners, rogue wardens, butchers, wreckers, chain gang, harvesters) ride in the high bits of the variant of a hostile, so they reach every machine with no new field (`HostileGangs.Join`, `Of`, `Plain`). Camps are held by the same crew every time (burners in the Industrial Zone, poachers in Old Town); other bands are a gang of their district (`HostileGangs.Of`) for 45 in 100 of the bands from a stable roll of the world seed and the band, scouts never.

Each crew has its own clothes (`HostileArt`, `FigureRenderer.Gangs`: hard hats, leather and packs, gas cans, riot helmets, blood stained aprons and hockey masks, oilskins and sou'westers, orange prison uniforms, sacking smocks and sack hoods), its own three weapons in hand and in what it drops (`HostileGangs.Arms`), its own shouts (`BarkPlan.GangTaunts`, most of its taunts) and a thing a member carries half the time besides the usual drop (`HostileGangs.Keepsake`).

They also fight their own way (`HostileGangs.Scale`): toll crews and wardens hold their post, poachers are quick and thin and run at 65 in 100 health, butchers hit hardest and run late, burners hit hard, wreckers reach further, the chain gang is quick and hard to shove, harvesters notice from further off, and burners, wardens and the chain gang never run. Wardens shout down the street when hit.

When the leader of a band dies each of the others takes it by `HostileGangs.OnLeaderLost`: burners and the chain gang rage (flushed, leaning in and snorting, `FigureTell.Enraged`; a fifth faster, blows 30 percent sooner, and they go for the killer) with a yell; anyone holding a post (camp guards, toll crews, wardens) falters (stands shaken for 1.8 s, then sweats and stoops, a quarter slower with 40 percent longer between blows); the rest run. The mood is a byte of the hostile snapshot and is not saved.

A camp that holds its district also has the gear of its crew beside the tent (`SocialArt.GangGear`: scorched fuel drums for burners, a hide and bird rack for poachers).

## Elites, bosses and zombie behaviour

Four kinds were appended to `ZombieKind`: pitcher (lobs a brick, `GameWorld.HostThrowBrick`, an arc with a shadow that lands where the target stood, `ThrownDebris`; keeps a 200 px standoff), bellringer (swings a bell for 1.6 s every 7 s and lures the idle dead within 460 px for 5 s), shroud (plastic sheeting that rustles; drawn at 42 percent at night) and gnawer (buried under a `RubbleMound` with a claw out, scrapes now and then, bursts out when someone is within 58 px; never rolled into hordes). Pools: pitcher in Industrial and Military, bellringer in Downtown and OldTown, shroud in Medical and Military, gnawer in Industrial and Waterfront. District rolls change, city generation does not.

`ZombieTellRules` holds the pure rules. Heavy blows (brute, mauler, grinder, sapper, warden, juggernaut, riot, soldier, hive mother, revenant, pitcher, angler) wind up through the figure (`FigureTell.Winding`: a raised fist, a lean back or a crouch) over the first part of the attack, then lunge; each has a windup sound.

Zombies of later campaign groups carry what their extra health and speed look like (`CampaignHideRules`, `HideGrowthArt`): one growth per group past the first, gnarls of hide out of the back and dark veins, drawn as small sprites snapped to the body like wounds and hidden while the body falls and lies. The count follows the group of the machine that makes the figure. The bell shows as `FigureTell.Tolling` and flames as `FigureTell.Burning`. Mutations 10 to 14 (`FigureRenderer.Bosses`) draw the new kinds and the welded juggernaut plates. A hive mother sits in a `NestDressing` of stain, egg sacs and veins.

Unhunting zombies pick an idle (`ZombieTellRules.PickIdle`, every few seconds on the shared day clock): sway, face a wall low headed, paw at it, kneel over a body or stand round a fire. Death has three styles (pitch forward, sag to the knees, thrown back; heavy kinds always sag with a thud). A zombie standing in fire burns for 2.5 s and lies charred. Every zombie has its own gait phase and pace, and chasers faster than a walking player use the Run clip. Burning, bell and charred ride a second snapshot byte (`ActBits`).

Murmur: outdoors a bed of low groaning (`bed_murmur`, `AmbiencePlan.CrowdLevel`) swells from four to about twenty four awake dead within 600 px of the player.

## Lairs, gnawer sites and the district kinds

Three street props (`lair_pen`, `lair_cage`, `lair_nest`, painted by `StreetLairProps`, placed by `StreetSetPieces.ApplyLairs` from a seeded stream of its own after every older pass, so city generation changes but earlier draws do not move) are the lairs of the big dead: a pen of chain posts on bloodied bare road with a heap of bones (military and industrial streets, a juggernaut, a grinder on the waterfront), an iron cage with bent bars (industrial streets, a mauler; Old Town, a revenant) and a crater of flesh with egg sacs (industrial streets, a hive mother). The pen and the nest are flat decals that are walked over; the cage blocks. `LairPlan.Sites` turns the finished street into sites (the guard of each lair prop, and up to two gnawers per Medical, Industrial or Waterfront street beside the rubble heaps and rubble props, on open ground with nothing tall in front). A lair prop and its guard must stand where no tall prop or vehicle hides them (`LairPlan.Hides`, checked in `StreetSetPieces.TryPlace` and `DistrictStreetProps`, so a lair is never put behind one and nothing tall is put in front of one later). `GameWorld.HostTickLairSites` fills a site once its kind has unlocked and a player is within `LairPlan.WakeRange`; a guard wanders no further than `LairPlan.Leash` from its lair until it hunts (`ZombieActor.Tether`), a zombie removed for being far is replaced when someone returns, and one that died (or a gnawer that burst out) is spent for good.

`BarricadeArms` sits over the planks of every door visual: while the dead hammer at a barricaded door (`DoorState.Press` on the host's bash and on a client when the door health drops) grey arms reach out between the boards, two at first and more as the blows go on (`BarricadeArmRules`), and withdraw 1.8 s after the last blow; the planks crack, splinter and hang as the door health falls through four stages. A door without planks shows no arms: it splits, splinters and breaks a ragged hole through the same four health stages (the manor gate has its own damage art). The back doors drawn as a patch of paving (arms reach up) or of room wall (arms reach down) get the same arms over their planks (`BarricadeArmRules.PatchBoards`), and the bars of the manor gate show them while the dead bash it (`GateRails`, fed by a gate `DoorState` that every machine presses on a blow or a health drop); zombies never attack windows, so windows are not boarded.

Welder (Industrial and Military from group 4: mask, apron, gas bottle and a blue flame torch, door damage 22, torch sputter), angler (Waterfront from group 3: waders, sou'wester, creel and a boat hook, reach 36, a wind-up swish) and orderly (Medical from group 3: smock, cap and an IV stand, heals itself when left alone, drip tick) are appended to `ZombieKind` as 32 to 34 and drawn as the walker with mutations 15 to 17.

A client that was told of a burning molotov patch remembers it (`GameWorld.FirePoints`), so the dead it sees huddle round fires too; campfires (already sent to every machine) count as fires for the huddle (`GameWorld.HuddlePoints`, `ZombieBehaviorRules.HuddleAt`).
