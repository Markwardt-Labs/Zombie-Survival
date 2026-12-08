# Combat

Ranged weapons, ammunition, worn armor and weapon mods. The pure rules live in `Source/Combat` (`RangedRules`, `ArmorRules`, `ModRules`) and the game and UI code only apply them.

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
- Bleeding (`VitalState`, `VitalRules`): rippers, stalkers and a few others leave a bleed on the player (1.4 a second for 7 s, 4 percent shorter per Medicine level). A bandage, gauze, pressure dressing, tourniquet, iodine or medkit stops it, clotting powder keeps a wound from starting one for 90 s. Hot cocoa warms, chicken soup and moonshine steady (12 percent less damage), willow tea mends, salt tablets and glucose give a second wind. Only a bleed shows in the interface; the rest are felt. The state is local to a machine and not saved.
- Kits: quick patch, repair kit and master kit repair weapons by 20, the usual and 80 percent; patch kit and tailor kit mend armor (`FieldRules.KitShare`).

## Fifth wave

- Recovery: after a hit an arrow, bolt, sling stone or thrown blade can return to the shooter's bag (`ThrowRules.RecoveryChance`, `RangedRules.RecoveryChance`; knife 50 percent, axe 60, javelin 45, darts 35, arrow 40, bolt 30, stone 50, plus Marksmanship). The host grants it with the usual item grant, so it is the same on every peer.
- Slingshot (11 damage, range 190, silent, one stone, ammo `slingstone`), darts (7, bleed) and cast net (roots up to two for 3 s) join the ranged and thrown lists.
- Melee: billhook (bleeds), stun prod (staggers, "zap"), sap (short stagger), falchion (bleeds), felling axe (staggers). Armor: quilted coat, welding mask (head), scrap cuirass and fire coat (body). Warpick, stun prod, scrap cuirass and slingstone are made at the base only.
- Stealth by night (`StealthRules`, `GameWorld.StealthFactor`): the range the dead notice a player scales by crouching (0.6), standing still (0.9), outdoor darkness (0.9), a lit flashlight (1.25) and a fire or lamp (1.15).

## Sixth wave kit

Scythe (wide, slow, bleeding), pick handle (quick, staggers) and bolt cutters (open locks faster than a crowbar) as melee kit; leather apron (body 0.11), pot helm (head 0.13) and ring vest (body 0.21) as armor. A Whetstone Bench spares melee wear and an Armor Rack scales armor wear through `ArmorRules.Absorb`.

## Seventh wave kit

`ItemCatalogSeventh` adds ten melee weapons with distinct niches: pitchfork (reach, bleeds), tonfa (quick, short stagger), war hammer (heavy, staggers, loud), poker (bleeds), rolling pin and weighted cane (the quietest swings, `ModRules.AttackNoise` floors at 150 for them), trench knife (bleeds), mallet (staggers, loud), pike pole (longest reach) and hedge shears (deepest cut, breaks soonest). Ten armor and clothing pieces in `ArmorRules` trade protection against weather and noise through `ClothingRules`: wool cap, sun hat, leather hood, sallet, oilskin, wool coat, hunting cloak (quiet), concealed vest, brigandine and tire plate (loud). Every `ClothingTrait` carries warm, hot, cool, rain and noise; `ClothingRules.NoiseFactor` scales footstep noise (0.8 to 1.5), `WeatherFactor` scales breath recovery in a cold snap, a heat wave and a rain, and a storm without rain gear (oilskin or a poncho in the bag) costs 8 percent. Plate of noise 1.15 or more plays "armorclank" when worn. Fifteen foods, teas and remedies start the conditions Numb (a sixth less damage), Jittery (breath faster, then a 45 second Drowsy crash), Drowsy (breath slower, ended by smelling salts), Mending, Clotted, Steady, Warm and Rested through `ItemCatalogSeventh.Vitals`; a scientist at the base shortens the crash by a quarter.

## Ninth wave

Eight new melee weapons (bayonet, cudgel, meathook, skillet, tent pole, gaff hook, bush knife, lug wrench) and six armor pieces (moto helmet, bandana, balaclava, bomber jacket, life vest, padded vest) sit inside the bounds `CombatSheet` and `ThreatModel` hold every weapon and armor piece to; the meat hook, skillet, gaff hook and bush knife have `WeaponEffectRules` entries (bleeds, stagger, hook). Bandana and balaclava keep a little gas off, the padded vest absorbs the most and rings the least of the heavy pieces. Felt socks cut step noise, a grip wrap slows wear, recipe cards save materials, hand warmers soften a cold snap and an umbrella counts as rain gear (`GearRules`). The three new zombie kinds appear in the zombie rows of the sheet.
