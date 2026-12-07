# Skills

Every player has five skills, levels 0 to 10, trained by doing. `SkillRules` holds the pure numbers and `SkillSet` the experience of one player; `GameWorld.Skills.cs` applies them. The K key opens the Skills tab of the game menu (`SkillsPage`): level, an experience bar, what the level gives and the perks (lit once unlocked, then only the next one) of each skill that has experience; the first experience unlocks the tab. A level up shows a banner such as `Melee level 3`, and one that unlocks a perk names it.

The experience for level n is the cumulative table 0, 40, 100, 180, 290, 430, 610, 840, 1130, 1500, 1950, so every level costs more than the last. Each level gives a small stacking bonus; levels 5 and 10 unlock a perk.

- Melee (2 xp per hit, 5 more per kill, hostile survivors count): 4 percent damage and 3 percent faster swings a level. Heavy Swing (5): one more target per swing. Whirlwind (10): also hits zombies behind.
- Scavenging (8 xp per search): 4 percent faster searches and a 5 percent chance of one more item a level. Keen Eye (5): found stacks hold one more. Treasure Hunter (10): a search gives at least two items.
- Stealth (1 xp per 2 s of walking within 200 px of an unaware zombie): 3 percent less walking and running noise and a 4 percent closer allowed zombie when hiding (`Shelters.SafeDistance`) a level. Soft Steps (5) and Ghost (10) make steps 10 percent quieter each.
- Medicine (6 xp per medicine item used): 5 percent more healing from food and medicine and 3 percent less damage from gas, fire and poison (`PlayerActor.Damage`) a level. Steady Hands (5): medicine restores 15 stamina. Field Surgeon (10): 15 percent more healing.
- Crafting (10 xp per craft): 3 percent chance a craft keeps one of each material a level (`GameWorld.CraftSkilled`, which the Make button calls), plus 5 and 10 percent from Salvager (5) and Master Crafter (10).

## Network and saving

Each machine owns its player's experience and applies it to its own actions: swing speed, search time, healing, noise taken, crafting. The host needs levels it cannot see, so a client sends its experience and read notes to the host (`RpcProfile`, every 3 s after a change) and the host keeps them per peer (`SkillsOf`). The host applies melee damage, extra targets, whirlwind, search loot and the noise of remote players, and tells a client the experience for hits it resolved (`RpcSkillXp`). Skills and read notes are stored in `PlayerSave.Skills` and `PlayerSave.Notes` by player name, sent in the welcome message and written to the host save for remote players.

Players can no longer attack with J, which opens the Journal; Space and the mouse still attack.
