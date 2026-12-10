# Skills

Every player has seven skills, levels 0 to 10, trained by doing. `SkillRules` holds the pure numbers and `SkillSet` the experience of one player; `GameWorld.Skills.cs` applies them. The K key opens the Skills tab of the game menu (`SkillsPage`): level, an experience bar, what the level gives and the perks (lit once unlocked, then only the next one) of each skill that has experience; the first experience unlocks the tab. A level up plays a chime and the Skills tab shows the level and the perk. The figure has no level up effect, but from level 3 each skill adds a thing to what it wears, a second one at level 8 (`FigureKitRules.Skills`) and a purple sash once any skill is at level 10, which other players see too.

The experience for level n is the cumulative table 0, 40, 100, 180, 290, 430, 610, 840, 1130, 1500, 1950, so every level costs more than the last. Each level gives a small stacking bonus; levels 3, 5, 8 and 10 each unlock a perk.

- Melee (2 xp per hit, 5 more per kill, hostile survivors count): 4 percent damage and 3 percent faster swings a level. Sure Grip (3): 20 percent of weapon wear is saved. Heavy Swing (5): one more target per swing, swung as a two handed chop from behind the head that raises dust where it lands. Practiced Form (8): 8 percent more damage. Whirlwind (10): also hits zombies behind, swung as a turn on the spot. Both swings (`SwingRules.ForMelee`) show on other players too.
- Scavenging (8 xp per search): 4 percent faster searches and a 5 percent chance of one more item a level. Light Fingers (3): searches take 10 percent less. Keen Eye (5): found stacks hold one more. Eye for Value (8): 8 percent more chance of an extra item. Treasure Hunter (10): a search gives at least two items.
- Stealth (1 xp per 2 s of walking within 200 px of an unaware zombie): 3 percent less walking and running noise and a 4 percent closer allowed zombie when hiding (`Shelters.SafeDistance`) a level. Crouch Walk (3): 5 percent quieter. Soft Steps (5): 10 percent quieter. Shadow (8): hiding distance 15 percent smaller. Ghost (10): 10 percent quieter.
- Medicine (6 xp per medicine item used): 5 percent more healing from food and medicine and 3 percent less damage from gas, fire and poison (`PlayerActor.Damage`) a level. Iron Stomach (3): half the chance of sickness from bad food and water. Steady Hands (5): medicine restores 15 stamina. Triage (8): 10 percent less damage over time. Field Surgeon (10): 15 percent more healing.
- Crafting (10 xp per craft): 3 percent chance a craft keeps one of each material a level (`GameWorld.CraftSkilled`, which the Make button calls; what is kept at a station is left lying beside the finished item), plus 4, 5, 6 and 10 percent from Tidy Bench (3), Salvager (5), Careful Cuts (8) and Master Crafter (10).

Bag gear adds to this: work gloves make searches 10 percent faster and boots make steps 8 percent quieter (`GearRules`).

## Network and saving

Each machine owns its player's experience and applies it to its own actions: swing speed, search time, healing, noise taken, crafting. The host needs levels it cannot see, so a client sends its experience and read notes to the host (`RpcProfile`, every 3 s after a change) and the host keeps them per peer (`SkillsOf`). The host applies melee damage, extra targets, whirlwind, search loot and the noise of remote players, and tells a client the experience for hits it resolved (`RpcSkillXp`). Skills and read notes are stored in `PlayerSave.Skills` and `PlayerSave.Notes` by player name, sent in the welcome message and written to the host save for remote players.

Players can no longer attack with J, which opens the Journal; Space and the mouse still attack.

## Fifth wave

- Marksmanship (2 xp per hit with a bow, sling or gun, 3 per thrown hit): 3 percent more ranged damage and 2 percent faster reloads a level (`SkillRules.RangedDamage`, `ReloadTime`). Steady Draw (3): reloads 15 percent faster. Retriever (5): 15 percent more chance that an arrow, stone or thrown blade that hit comes back. Long Eye (8): 10 percent more reach. Deadeye (10): 10 percent more damage.
- Mechanics (6 xp per trap set, 4 per catch, 12 per weapon repair): 4 percent more trap damage a level. Spare Wire (3): one more trap out. Tight Springs (5): traps hold 25 percent longer. Salvager's Eye (8): 30 percent chance a sprung trap gives back scrap. Field Engineer (10): repair kits mend 15 percent more.
- Both skills use the usual `RpcProfile` and `RpcSkillXp` flow; the host applies ranged damage, recovery and trap numbers with the shooter's levels, and the saved experience reads old saves as zero.

## Sixth wave

A Training Dummy at the base adds a tenth to every skill experience gain, with the rounding decided by chance so small gains still count.

## Ninth wave perks

Scavenging, medicine and crafting gain a level 6 perk: Sharp Nose (searches 6 percent faster), Herbwise (effects of medicines and herbal teas and cordials last a quarter longer, `GearRules.IsRemedy`) and Home Cook (hot dishes heal 10 percent more).
