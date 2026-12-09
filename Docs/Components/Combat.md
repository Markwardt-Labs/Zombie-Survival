# Combat

Ranged weapons, ammunition, worn armor and weapon mods. The pure rules live in `Source/Combat` (`RangedRules`, `ArmorRules`, `ModRules`) and the game and UI code only apply them.

## Weapon looks

Every weapon item looks its own in the hand. `WeaponLooks.Of(itemId)` works out a `WeaponLook` from the item alone: head and handle colours sampled from its item icon, a length (0.8 up to a style limit that keeps the swing inside the frame) and thickness spread over the weapons of its style by reach and damage, extra parts (tape, wire, bandage, nails, brass, scope, suppressor, long magazine, sling, cylinder) and, for the eleven named weapons, details of their own. `FigureWeaponArt.Draw` paints it into the in-hand sprite of the style, so the swing arcs, the wear chips and the muzzle flash are unchanged. The look travels as the weapon code (`WeaponLooks.Code`: the position of the item id among all weapon ids in order, nine bits on the wire) with the fitted mods beside it (`ModLook`: a seven bit mask in the order of `ModRules.All`, 16 wire bits in all, `ModLook.ToWire` and `FromWire`), appended to the weapon style in both player snapshots, so remote players and hostile survivors show it too. A fitted mod paints its piece onto the held weapon (`WeaponParts`: scope, muzzle can, long magazine, whetted edge, lead weight, riveted straps, studs through the grip, and a brass collar that marks a bench fitted scope, can or magazine even on a gun that has one) and onto the item icon (`ItemIcons.WithMods`, `ArtLibrary.ItemIcon(stack)`); a mod a weapon cannot carry paints nothing. The claw hammer is a real hammer head (`WeaponParts.ClawHead`), not the crowbar shape. `ArtLibrary.Survivor(look, style, code)` caches one sheet per weapon (the last 40 are kept).

## Ranged weapons

`RangedRules.All` lists six weapons, each a normal weapon item with a `RangedSpec`:

- Crossbow: silent, 40 damage, range 300, ammo `bolt`, one shot per load.
- Pistol: 22 damage, range 240, 10 rounds, `ammo_9mm`.
- Revolver: 38 damage, range 260, 6 rounds, `ammo_9mm`.
- Hunting rifle: 60 damage, range 360, 5 rounds, `ammo_rifle`; the bullet goes through one zombie and keeps 70 percent of its damage.
- Shotgun: 6 pellets of 8 damage, range 150, 6 shells, `ammo_shell`; the pellets leave in a cone, each hits the first target on its line, at most 3 different targets per shot, and damage falls off steeply with distance.
- Assault rifle: 20 damage, range 330, 30 rounds, fires every 0.11 seconds, `ammo_rifle`.
- Pistol crossbow: 28 damage, range 220, one bolt, silent.
- Sawed-off shotgun: 5 pellets of 9, wide cone, two shells, range 140.
- Submachine gun: 13 damage, fires every 0.08 seconds, 25 rounds of `ammo_9mm`.

The attack key fires a hitscan along the lane: a bullet hits targets up to 22 px off the player's line within range, with mild falloff past half the range. The shot is resolved on the host (`GameWorld.HostResolveShot`, called by the client through `RpcShoot`, rate limited per peer) over zombies and hostile humans, then `RpcShotFx` shows the tracer, muzzle flash and ejected casing (`ShotEffect`) on every machine. Each shot wears the weapon by one.

The magazine is stored in `ItemStack.Loaded` and shown on the slot. T (`GameInput.Reload`) or the Reload button in the item panel reloads from the bag with the crouch animation and a progress bar, moving as many rounds as fit and are held. An empty weapon clicks and starts a reload when the bag holds ammo. Other actions cancel a reload.

Noise: a gunshot is heard 300 to 420 px away and draws wandering zombies within 1.5 times that (at most 600 px) toward the shooter for 12 seconds (`LureZombies`). The crossbow makes none. A suppressor brings any shot down to 120.

Guns are found rarely in police stations, safes, lockers and trunks, and in the Military district, where the assault rifle appears. Recipes need the Armory (light guns, pistol rounds) or Heavy Armory (shotgun, assault rifle, shell and rifle rounds) and the matching weapons source (`Recipe.Source`). The crossbow and bolts need only the base. Melee skill and powers do not boost guns.

## Armor

Five more pieces reuse existing looks: hard hat (10 percent), gas mask (7), army helmet (16), high visibility vest (6) and hazmat suit (14). A worn gas mask or hazmat suit halves gas, fire and poison damage (`GearRules.GasProtection`, applied in `ApplyLocalPoison`).

Two slots, head and body (`Inventory.Worn`, saved with the inventory). Wear and Take off are in the inventory panel, which shows the worn pieces next to a figure preview. Reductions add up to at most 55 percent (`ArmorRules.Total`). Armor that cannot be worn (waders) still works from the bag, up to 25 percent. Each hit wears every worn piece by about its share of the damage and a piece that reaches zero breaks with a sound. Worn armor is kept on death.

Head: bike helmet 8, hockey mask 12, riot helmet 20 percent. Body: leather jacket 10, body armor 15, motorcycle jacket 18, flak vest 20, riot gear 20, steel plate 25, plate carrier 28.

The figure draws the worn helmet and vest (`FigureLook.Helmet`, `Vest`). They travel to other players inside `SurvivorLook.Encode` and are not saved as the player's chosen appearance.

## Weapon mods

The Modify tab of the Base panel fits mods to the held weapon, paid from the bag. A weapon carries at most 2 mods (`ItemStack.Mods`, a comma separated list) and mods cannot be removed.

- Sharpened: melee damage +15 percent. Spiked grip: melee damage +10 percent. Weighted: melee knockback +40 percent.
- Reinforced: durability +40 percent, any weapon.
- Suppressor (Armory): shot noise 120. Extended magazine (Armory): magazine +50 percent. Scope (Workbench): range +30 percent.

Melee mods travel with an attack as `bat+sharpened` (`ModRules.Encode`).

## Sound and art

`SoundBank.Combat` holds a shot for each weapon, the dry click and the three reload sounds. Gun looks (pistol, rifle, shotgun, crossbow) are drawn by `FigureWeaponArt.Ranged` with an aim and recoil clip (`FigureAnimator.Ranged`). Remote players are not drawn holding weapons.

## Tests

`RangedTests`, `ArmorTests` and `ModTests`. The `ranged` auto scenario (`--auto=ranged`) fires every weapon, checks armor and mods and writes screenshots.

## Fourth wave

- Bows: Bow (26 damage, range 280, one arrow per load, silent) and Compound Bow (34 damage, range 330, pierces one more). Ammo is `arrow`. Both use `RangedRules`.
- Thrown weapons (`ThrowRules`, `GameWorld.HostThrowWeapon`): throwing knife (18, bleeds), throwing axe (36, staggers), javelin (32, range 280, pierces one) and bolas (3, roots up to two for 3.5 s). They are used from the bag, fly down the lane, are quiet and are spent.
- Melee effects (`WeaponEffectRules`): boning knife and bicycle chain cut (the zombie bleeds, sometimes to death), quarterstaff and iron mace stagger (less often for tough zombies, half as long for an elite, never for a hive mother). A cut and a bleed stack by the stronger rate and the longer time, at most 4 a second.
- Bleeding (`VitalState`, `VitalRules`): rippers, stalkers and a few others leave a bleed on the player (1.4 a second for 7 s, 4 percent shorter per Medicine level). A bandage, gauze, pressure dressing, tourniquet, iodine or medkit stops it, clotting powder keeps a wound from starting one for 90 s. Hot cocoa warms, chicken soup and moonshine steady (12 percent less damage), willow tea mends, salt tablets and glucose give a second wind. Conditions of the body show on the figure through `FigureTell` (see Figure tells below); there is no status text. The state is local to a machine and not saved.
- Kits: quick patch, repair kit and master kit repair weapons by 20, the usual and 80 percent; patch kit and tailor kit mend armor (`FieldRules.KitShare`).

## Fifth wave

- Recovery: after a hit an arrow, bolt, sling stone or thrown blade can return to the shooter's bag (`ThrowRules.RecoveryChance`, `RangedRules.RecoveryChance`; knife 50 percent, axe 60, javelin 45, darts 35, arrow 40, bolt 30, stone 50, plus Marksmanship). The host grants it with the usual item grant, so it is the same on every peer.
- Slingshot (11 damage, range 190, silent, one stone, ammo `slingstone`), darts (7, bleed) and cast net (roots up to two for 3 s) join the ranged and thrown lists.
- Melee: billhook (bleeds), stun prod (staggers, "zap"), sap (short stagger), falchion (bleeds), felling axe (staggers). Armor: quilted coat, welding mask (head), scrap cuirass and fire coat (body). Warpick, stun prod, scrap cuirass and slingstone are made at the base only.
- Stealth by night (`StealthRules`, `GameWorld.StealthFactor`): the range the dead notice a player scales by crouching (0.6), standing still (0.9), outdoor darkness (0.9), a lit flashlight (1.25) and a fire or lamp (1.15).
- Thinning after a hide (`ThinOutRules`, `ThinOutState`, `GameWorld.ThinOut`, host only, transient, never saved): the host notes every 0.5 s which zombies pursue each player and remembers them for 120 s. When a player hides and some chased them within that time, the crowd is those zombies plus the awake ones of the zone within 600 px (not elites, bosses (hive mother, warden, juggernaut, grinder), horde zombies, sleepers or ones already leaving). While hidden, the seconds count: the crowd of N falls steadily to a quarter (at least 4 for N over 3) at 180 s and to 3 at 420 s (a crowd of 3 or fewer is left alone). Each look sends at most 3 zombies away, the farthest first in bands of 80 px and by a seeded order inside a band (`ThinOutRules.Order`), skipping those attacking or hunting someone, those a player in the open can see, and those with no street left to walk out of every view. A sent zombie waits 0.4 to 4 s, then walks away from the hiding place at its leaving pace (`ZombieActor.SendAway`, without turning back) and is removed with `RemoveZombie` once no player in its zone could see it (camera of the player plus 80 px, at most 420 by 240 px from the camera centre); no body, loot, kill count or noise, and clients lose it with the next snapshot. A zombie that notices someone, attacks or has not left view after 60 s is left alone. Leaving the hiding place pauses the count, and 120 s out of hiding forgets the crowd. The HUD note "The zombies sound quieter." shows once when a quarter remains (a skull icon, no chime) and "It is very quiet." once when a few remain, on the machine of the hiding player (`RpcQuiet` for a client); both follow the Notices setting and wait for open panels. There is no ambient zombie loop to lower: fewer zombies already means fewer groans.

## Sixth wave kit

Scythe (wide, slow, bleeding), pick handle (quick, staggers) and bolt cutters (open locks faster than a crowbar) as melee kit; leather apron (body 0.11), pot helm (head 0.13) and ring vest (body 0.21) as armor. A Whetstone Bench spares melee wear and an Armor Rack scales armor wear through `ArmorRules.Absorb`.

## Seventh wave kit

`ItemCatalogSeventh` adds ten melee weapons with distinct niches: pitchfork (reach, bleeds), tonfa (quick, short stagger), war hammer (heavy, staggers, loud), poker (bleeds), rolling pin and weighted cane (the quietest swings, `ModRules.AttackNoise` floors at 150 for them), trench knife (bleeds), mallet (staggers, loud), pike pole (longest reach) and hedge shears (deepest cut, breaks soonest). Ten armor and clothing pieces in `ArmorRules` trade protection against weather and noise through `ClothingRules`: wool cap, sun hat, leather hood, sallet, oilskin, wool coat, hunting cloak (quiet), concealed vest, brigandine and tire plate (loud). Every `ClothingTrait` carries warm, hot, cool, rain and noise; `ClothingRules.NoiseFactor` scales footstep noise (0.8 to 1.5), `WeatherFactor` scales breath recovery in a cold snap, a heat wave and a rain, and a storm without rain gear (oilskin or a poncho in the bag) costs 8 percent. Plate of noise 1.15 or more plays "armorclank" when worn. Fifteen foods, teas and remedies start the conditions Numb (a sixth less damage), Jittery (breath faster, then a 45 second Drowsy crash), Drowsy (breath slower, ended by smelling salts), Mending, Clotted, Steady, Warm and Rested through `ItemCatalogSeventh.Vitals`; a scientist at the base shortens the crash by a quarter.

## Ninth wave

Eight new melee weapons (bayonet, cudgel, meathook, skillet, tent pole, gaff hook, bush knife, lug wrench) and six armor pieces (moto helmet, bandana, balaclava, bomber jacket, life vest, padded vest) sit inside the bounds `CombatSheet` and `ThreatModel` hold every weapon and armor piece to; the meat hook, skillet, gaff hook and bush knife have `WeaponEffectRules` entries (bleeds, stagger, hook). Bandana and balaclava keep a little gas off, the padded vest absorbs the most and rings the least of the heavy pieces. Felt socks cut step noise, a grip wrap slows wear, recipe cards save materials, hand warmers soften a cold snap and an umbrella counts as rain gear (`GearRules`). The three new zombie kinds appear in the zombie rows of the sheet.

## Figure tells

`FigureTells` is a small bounded node (at most 40 square particles, awake only while a tell is on) child of every player and zombie. `FigureTell` flags pick what shows and `FigureTellRules.Posture` turns them into a squash, lean, shake, animation rate and tint that `ActorSprite.SetPosture` eases in (the wound marks and body follow the pose; `ActorSprite.Kick` gives a quick head snap).

- Player conditions come from `GameWorld.ConditionTells` on the player's own machine: bleeding (blood drips, red vignette beat once a second), warm (a slightly warm tint and no cold breath), clotted (bandage patch), numb (grey figure and edges), jittery (shake, motion lines), drowsy (slump, Z puffs, slow dark blink), sick (green tint, slump, retching), a grip (dust drag, half rate), poison (green droplets, sent to every machine as a flag of the player snapshot), cold snap (breath, and a shiver unless the worn clothes are warm), heatwave (sweat), rain without rain gear (darker, dripping), winded (bent, breath puffs). The buffs mending, rested and steady and the researched zombie powers have no look: the game shows no glow, sparkle or dot for an abstract state. `GameHud.SetConditionScreen` drives the screen edge tint through the vignette shader; with reduced flashing the pulses are held steady.
- Crouch: the `crouch` key (hold, Ctrl by default) lowers the figure to 0.78 height, walks at 0.55 speed, cannot sprint, halves step noise (`StealthRules.StepNoise`), lowers the flashlight and feeds `StealthRules.Crouched` into `GameWorld.StealthFactor` for the host. The crouch bit and the held weapon style travel in the player snapshot.
- More tells: a crouch in the dark with no light on is `Shadowed` (dim figure, shade under it, from `FigureTellRules.InShade` and `GameWorld.StealthFactor`); a gas mask or hazmat shows its own look (`ArmorRules` helmet 4 and vest 30) and a filter canister on the face (`Filtered`); a zombie crying out throws its head back (`Howling`), a drowned or swimmer in sewer water leaves ripples (`Wading`), caltrops make it limp with red drops (`Pricked`, synced in `TellBits`), and a hidden stalker near the player glints pale eyes (`DarkEyes`, a blink of 2.6 s). A grinder's death kicks up dust with a flash, a boom and a shake, a hit arrow, bolt, stone or blade stands in the ground and lifts to the shooter if recovered or snaps if lost (`StuckAmmo`, `FxKind.AmmoKept`, `AmmoLost`), and a player gets up from a respawn with the rise clip.
- Noise: sounds carry as far as the noise rules say and the dead turn to them, but nothing is drawn for a noise: no rings or waves on the ground. A far gunshot flickers at the screen edge (`GameHud.EdgeFlicker`, at most twice a second, off with reduced flashing). A car alarm or alarm trap shows `AlarmLamp` blinking twice a second (steady with reduced flashing).
- Flashlight: below 20 seconds of charge the beam dims to 30 percent and dips at most twice a second (only dims with reduced flashing); it clicks off with a spark.
- Gear: a worn weapon throws chips at each blow (more as it wears, `FigureTellRules.WearStage`) and snaps with a burst; worn armor throws flakes at each hit; heavy plate sparks at each step.
- Zombies: a zombie that notices someone snaps its head back, hops, flares red eyes and kicks up dust; one that gives up lowers its head and sighs; doubt stage 2 or 3 keeps the head low; a lured zombie turns to the noise and pauses 0.45 s before it walks; a hurt state wobbles with the head thrown back; a rooted zombie is wrapped in rope and struggles; a crippled revenant sags. The host sends one byte per zombie in the snapshot (doubt stage, lured, rooted, crippled, howl, spikes, alert stage) so every peer draws the same.

## Hordes

`PacingDirector` decides when (a quiet spell ends in a horde with the `ChancePerCycle` of the profile, never before `FirstHordeSeconds` of director time or cycle `MinCycle`, always after `ForceAfterSeconds` without one); the world rolls what it is (`HordeSpecs.Roll`, `GameWorld.Hordes.cs`). A scream (the warning) rolls the `HordeSpec` and the horde phase starts when the warning ends, lasting the rolled duration at most and ending sooner when 3 or fewer active zombies are left after 25 s (zombies still to be put down count). Everything is pure and seeded by the world seed, the number of the horde (`HordesSurvived`) and the second it is called, so a world rolls the same horde for the same play. Runtime state is transient; the director's `Cycle` and `HordesSurvived` are saved as before.

**Tiers.** `HordeScaling.For(tier, group)`: the tier is the district of the deepest living player (Suburbs 0 to Old Town 7), limited by the group (`GroupCeiling`: 2, 3, 5, 6 and 7 for groups 1 to 5), so a player who goes deep early meets what the group can handle. The first district: about one horde in 15 minutes, none in the first 15, 5 to 9 zombies (one player), aggression mostly street and ground floor, walkers and runners and the odd brute. Midtown: one in 9.5 minutes, 9 to 18. Downtown: one in 7, 17 to 36, stampedes of stalkers and runners. Medical: one in 5.7, 23 to 44, bloaters and crawlers. Military: one in 5, 24 to 46, soldiers and maulers. Industrial: one in 4.5, 28 to 52, brutes, maulers and sludge. Waterfront: one in 4.2, 33 to 60, swimmers and grinders. Old Town: one in 3.9, 41 to 70, revenants and juggernauts, mostly any floor or relentless. The count is then scaled by night (+15 percent) and storm (-15 percent), by `DifficultyRules.Zombies` and `CoopRules.Scale`, and capped at `CoopRules.ScaleCap(70, players)` alive. `DifficultyRules.HordeFrequency` (0.8, 1, 1.25, 1.6) makes hordes come later or sooner (`HordeProfile.Frequent`).

**Power.** `HordePower` estimates what a horde costs a player of the power the tier expects (`PlayerAt(tier)`: damage a second, hit size, armor, from a bat at the start to guns and body armor late, in step with the groups connecting at about 45, 95, 165, 255 and 540 minutes): the cost of a zombie is the seconds to kill it times its damage a second times 2.5 in contact times 0.3 of blows landing, less armor; the load is the cost of the horde (inactive zombies count half) over 100 health. The rolled kinds are trimmed (the costliest swapped for walkers) to the `MaxLoad` of the tier, and the average load rises from 0.39 in the first district to about 0.55 in Old Town: a hard but fair fight in the open street for a player with that tier's gear, and far past what a starting survivor can take late on.

**Spec.** `HordeSpec`: kinds (`Compose`: the district roll of `ZombieRoster` filtered by the character, `HordeKind` Mixed, Shamblers, Stampede, Heavy or Pack, so only kinds that exist at the group and in the district come; hive mothers, lurkers and wardens never), active count (25 to 75 percent, at least one), `Aggression`, arrival (left, right, both, ends, scattered), cohesion (tight, normal, stream), 1 to 4 waves 10 to 25 s apart (later tiers more), lure (the horde first walks toward the loudest player's street point for 20 to 35 s and only then hunts), leader (the first zombie is a brute, riot, soldier, caller or similar; when it dies the horde breaks up: its active zombies stop hunting and no longer count; it wears a ragged red cloth at the neck, `FigureTell.Leader`, synced with a bit of the kind byte of the zombie snapshot) and duration.

**Spawning.** Zombies come two at a time every 0.28 s inside a wave. At the start of each wave the living players are grouped by street (`SpawnAnchor`: a player indoors counts at the door of the building, one in the manor at the gate) and within 500 px, and the wave is split by `HordeSpawn.Split`; each zombie is put on a walkable point on its street on the side the arrival asks for, `HordeSpawn.OutOfView` (440 px) or more from every player in that street and at most 900 px, by the cohesion.

**Aggression** (`HordeAggressionRules.CanHunt`, `ZombieActor.Horde.cs`). Only active horde zombies (`Horde` and `Aggro`) are limited; the inactive roam with `Horde` and `Aggro` off and are ordinary zombies, which the despawn and the thinning treat as such. In `AcquireTarget` a player in another zone is only a target when `MayHunt` allows: level 0 (street) streets, tunnels and the yard; level 1 also the ground floor of a building (they come in at the front door and stay on that floor); level 2 any floor but the roof, and players who hide (they walk to the spot and `StumblesOn` within `Shelters.FindDistance` throws the player out, as for any zombie); level 3 roofs too, by the stairs or ladder. A player the zombie is already chasing counts as spotted at every level, which is how a chase follows through a door and up the stairs. Levels 2 and 3 never lose the chase for lack of sight while the horde lasts (doors still wear them out, `TireOfBashing`). Lower levels that lose a hidden player behave as before. The place rule stays authoritative (`MayCross`, `PlaceRules.MayEnter`), base walls and gates are unchanged, and the horde zombies are never thinned (`CanThinOut`). Zombies still go for survivors and party members near the player (`ChooseHuman`).

