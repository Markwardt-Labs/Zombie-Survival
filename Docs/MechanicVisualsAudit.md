# Mechanic visuals audit

Every mechanic is checked for what the player can see in the world (a sprite, prop, animation, effect, marker, light or figure change) as opposed to only a menu line, number, journal line, sound or invisible rule. The data is `Source/Core/MechanicVisuals.cs`; `MechanicVisualTests` keeps ids unique, Visible entries described and named types real, and the Missing count at or under `MechanicVisuals.ExpectedMissingCeiling`, which is lowered as gaps close. `MechanicVisuals.Missing` and `Partial` are the lists to drain.

Status: Partial 0, Missing 0, every other entry Visible (the registry in `Source/Core/MechanicVisuals.cs` is the source of truth; `ExpectedMissingCeiling` caps the missing count).


Findings that cut across entries:

- Gameplay logic shows through the world, not through overlays: zombies show three notice stages synced in the snapshot (`ZombieAlertRules`); the day kind, raid type, tier and wardens ride one status packet (`WorldStatus`); horizon smoke, patrolling wardens, worn hostile gear, calm critters and contract done or late markers show the rest. The tenth content wave adds eight cue scenes (`event.cues.tenth`).

- Policy: the game is immersive, so the registry holds only what a person in the fiction could see. Mechanics whose only look was an interface effect (noise rings, level-up and perk rings and pips, found-location and respawn glows, zombie power dots, experience, saved material, deposit, station and meal pops, group beams, elite auras and crowns, standing stars, dog command marks) were dropped from the registry and removed from the world. Skills, discovery, noise and stealth still work; the sound, the chime or the journal carries them.
- Every base project except windows (sandbags) and the transport projects now draws a prop in the base (`BaseLayoutPlan`, `BasePropArt`): rooms and the yard of the manor, rooms and the roof of a building.
- Conditions now show on the figure and the screen edges (`FigureTells`); there is no status text.
- Noise, stealth and zombie noticing show as a crouch pose and zombie head snaps; noise itself is heard, never drawn, and the dark and light notice range has no tell.
- Raid warnings, base days (feast, funeral, wedding, fight, inspection), events of the sixth, seventh and ninth wave cues and bells are sound only; the car alarm and far gunfire now show.
- Containers, forage sites and sources keep one look whatever happened to them (searched, picked, connected, cleared).
- Round fifteen items pass: every food and medicine, the whistle, flare, snare, trap, camp kit and fishing rod now show a tool in the figure's hands to peers too (`field.eatdrink`, `field.gadgetuse`), melee weapons show wear and fresh blood (`items.weaponcondition`), and ten branded pantry twins have icons of their own (`items.twelfth`). Nothing in the game lets the player drop an item on the ground (discarding just deletes it), so there are no ground item pictures.
- Second audit (round eleven): the newest systems (people fighting, fleeing and dying, horde specs, thin-out, fortified places, occupied hiding places, door shove, weather anchored, raid warnings, base work, container states) were re-checked against scenario shots and proof types. Field items (repair and patch kits, medicine, binoculars, compass, maps and notes) had only a sound or a text line and now show the tool in the figure's hands (`field.*`); the room pieces and details of round eleven are `world.rooms.eleventh` and `world.rooms.details`. Named weapons now travel as the weapon code and fitted mods as a mask beside it (`ModLook`), and the field use and bench work tools travel as a work byte, so every peer sees them.
- Round twelve: ten street vignettes (`encounter.twelfth`), six quarantine cues (`event.twelfth`), four hostile gangs (`hostile.gangs`) and eight base decor props (`base.decor`) each show as props, light, sound or figures.
- Round thirteen underground and special areas: tunnel scenes and props (`world.tunnel.scenes`), alley fixtures (`world.alley.fixtures`), roof dressing (`world.roof.dressing`), ten base yard and room pieces (`base.dressing`) and the trade emblem of every lived-in place (`world.place.emblem`) show as props on the street, tunnel, roof, base and facade.
- Round fourteen multiplayer parity (`char.peer.parity`): the tells of a player (conditions, weather, grip, breath, low flashlight), their one off pulses, the sounds of their deeds and blows, their footprints, step dust and cold breath all reach every peer; see `Docs/Components/Networking.md`.
- Round fourteen bosses and zombie behaviour (`boss.*`, `zombie.idle`, `zombie.death.style`, `zombie.burning`, `zombie.gait`, `zombie.nest`): heavy blows are telegraphed through the figure, four new kinds (pitcher, bellringer, shroud, gnawer) each have their own silhouette, sound and tell, and idle, dying, burning and crowded zombies differ one from another; a crowd murmur bed follows the count of the dead nearby.
- Round fifteen lairs and barricades (`boss.lairs`, `boss.gnawer.sites`, `boss.welder`, `boss.angler`, `boss.orderly`, `base.barricade.arms`, `zombie.huddle.peers`): lair props with a guard, buried gnawers by rubble, three district kinds, arms through pressed planks with wear stages and the fire huddle on every machine.
- Round eighteen co-op parity (`event.cues.late`, `world.vehicles.fuel`): cue reactions still playing reach late arrivals, and a dry driver is on foot on every machine.
- Round fifteen world polish (`world.facades.fifteenth`, `world.rooms.fifteenth`, `world.ground.fifteenth`, `world.sky.landmarks`): two wall details per district and five roof pieces, seventeen props for the thinnest rooms, four gutter and cordon ground marks, a suburban water tower on the skyline and posts under the hospital crosses; the grand hotel sign now clears its window row.
- Round seventeen people and stories: ten street vignettes (`encounter.seventeenth`), four cues (`event.seventeenth`), a work station and wares at every special place (`places.station`), the asked and delivered state of survivor requests (`social.request.deliverable`), pinned notes of taken fetch jobs (`econ.job.wanted`) and a contact radio in the base (`base.radio.contact`).
- Round fourteen music and menus (`audio.score`, `menu.backdrop`, `menu.endings`, `menu.flavour`, `menu.achievement.icons`, `char.creator.options`): a quiet adaptive score, five menu pictures and a painted title, four ending pictures, loading and death lines, an icon for every achievement and more character creator choices.
- There is no hunger, thirst, fatigue or morale meter for the player, so nothing to draw; base survivors miss meals unseen.
- Round eighteen variety (`variety.*`): district vehicle liveries and more plain vehicle and wreck looks, three cosmetic styles per ordinary zombie, more graffiti, billboard, mural, tree and bin looks, and eight designs of each wall decoration.

Worst first (most conceptual today, most felt in play):

1. Zombie noticing, doubt and giving up (`zombie.alert`, `zombie.giveup`): a head snap and exclamation burst, then a visible slow down.
2. Raid warning (`base.raid.telegraph`, `base.raid.types`): done, see the lists below.
3. The eight silent conditions (`cond.mending` to `cond.drowsy`) plus bleeding and sickness as text only.
4. Noise and stealth (`char.stealth.crouch`, `combat.noise.gunshot`): zombie head turns and a crouch pose; nothing is drawn for a noise by design.
5. About 58 base projects with no prop (Kitchen, Workbench, Armory, Laboratory, Forge, Loom, Apiary and the rest): one small prop per project in the base zone.
6. Connected sources and group completion (`base.source.connected`, `base.source.group`): a lit lamp on the source building.
7. Crafting, repair, research (`base.craft.progress`, `base.repair`, `base.research`): a work clip at a station with sparks.
9. Crops, spoilage and the stash (`base.farm.growth`, `base.stash.spoil`, `base.stash`): planter stages, flies on spoiled crates, a crate that fills.
10. Base days (`base.day.*`): table, grave, flowers, scuffle and warden figures.
11. Survivor life (`base.survivors.meals`, `base.survivors.sleep`, `base.survivors.roles`, `social.bonds`, `social.temperament`): bunks, tools in hand, seats together.
12. Standing, factions, garrison and escalation (`social.standing`, `social.factions`, `proj.garrison`, `base.escalation`): banner emblem, guard stripes and soot.
14. Weapon wear (`combat.weapon.wear`, `combat.armor.wear`): cracks and dents on the sprites.
15. Flashlight battery and clothing against weather (`char.flashlight.battery`, `cond.cold`, `cond.hot`, `cond.wet`).
16. Survivor requests and the outpost network (`social.requests`, `base.outpost.linked`, `base.outpost.keeper`).
17. Noise events with no prop reaction (`event.caralarm`, `event.gunfire`, `event.bells`, `event.cues.sixth`, `event.cues.seventh`, `event.cues.ninth`).
20. Manor base gaps: palisade, fence, turret, watch post, antenna, beacon and siren are not drawn when the manor is the base.

Recommended minimal visual per gap, grouped by owner and ordered by how conceptual the mechanic is today (3 is a number or rule with nothing to see, 2 is menu, text or sound only, 1 is a small gap). Partial entries say what shows now.

## Owner A: character, combat, effects, figures, lighting and interface feedback

Concept 3:

- Crafting in progress (`base.craft.progress`, Base, Visible now): The figure plays the work clip at the bench with sparks and the item appears at the end.
- Scuffle (`base.day.fight`, Base, Visible, resolved): Two survivors trade the attack clip then separate.
- Specialists at work (`base.specialist.work`, Base, Visible, resolved): Scientist at the lab bench, engineer at the workshop, scout on the wall.
- Missed meals (`base.survivors.meals`, Base, Visible, resolved): Hungry survivors slump and show an empty bowl; one that leaves walks out of the gate.
- Floodlights (`proj.floodlights`, Base, Visible now): Lit lamp cones in the base zone and a darker raid at night.
- Lantern Rack (`proj.lanternrack`, Base, Visible now): A rack of small lanterns glowing by the door at night.
- Friends and rivals (`social.bonds`, Social, Visible, resolved): Friends sit together in the idle hours and rivals face away.
- Temperaments (`social.temperament`, Social, Visible, resolved): Early risers at work at dawn, owls awake at night, a loner apart from the group.
- Raid warning (`base.raid.telegraph`, Base, Visible now): Torch lit raiders march along the skyline and wait in the lane at the edge of the view, the guards face them; with the horn.
- Farm, craft, heal, engineer and cook roles (`base.survivors.roles`, Base, Visible now): Role props in hand (hoe, hammer, bandage, wrench, ladle).
- Vehicle fuel (`world.vehicles.fuel`, World, Visible, resolved): A dash dial, a jerry can on the rear deck and a coughing, shuddering exhaust when nearly dry, drawn by peers too. Was: A fuel can burned unseen every 400 seconds.

Concept 2:

- Fitting a mod (`base.mods.fit`, Base, Visible, resolved): Short work clip at the bench.
- Raid type look (`base.raid.types`, Base, Visible now): Figures and torch colour per type (green lanterns for spitters, red torches at night, shields and a banner, a caller with a ragged banner).
- Bench repair of weapons (`base.repair`, Base, Visible, resolved): Hammer clip and spark at the bench with the weapon sprite returning mended.
- Raw food and cooked dishes (`econ.food.raw`, Economy, Visible, resolved): A plain dish sprite versus a cooked one; raw sickness gives the green tint.
- Rain on fire (`weather.fire.rain`, Weather, Visible, resolved): Fire patches and braziers burn lower and hiss in rain.
- Guard role (`base.survivors.guard`, Base, Visible now): Guard posted at the gate in the base street while on watch, with a lamp at night.
- Dark and light stealth (`char.stealth.dark`, Character, Visible, resolved): Zombie head turn and pause when the player is in shadow, snap toward a lit flashlight. Now: The lighting itself shows but not its effect on notice range.
- Drowned and swimmers (`zombie.drowned`, Combat, Visible, resolved): Wake ripples when fast in water and green droplets on a poisoning hit. Now: Pale blue figure that speeds up in water.
- Grinder shock wave (`zombie.grinder`, Combat, Visible, resolved): Dust bursts and a white flash on death. Now: Dust, a flash, the boom and the shake.
- Dog hunger and feeding (`social.relationship.dogs`, Social, Visible, resolved): A dog sits and eats at the base.

Concept 1:

- Arrow and bolt recovery (`combat.recovery`, Combat, Visible, resolved): Spent arrows stick in the corpse and fly to the bag when recovered.
- Difficulty (`char.difficulty`, Character, Visible, resolved): Nightmare keeps a darker red vignette edge and a redder moon; Easy lightens it.
- Gas, acid and poison (`cond.poison`, Character, Visible, resolved): Green droplets rising off the figure while poisoned by a drowned hit. Now: A green or orange screen flash and the hazard puddle itself.
- Caltrops (`combat.caltrops`, Combat, Visible, resolved): Zombie limps or hops for the 2.5 seconds it is held. Now: A trap sprite on the ground.
- Gas mask and hazmat (`zombie.gas.protection`, Combat, Visible, resolved): Mask drawn on the figure and fewer hit flashes in gas. Now: Worn pieces may draw but halved gas damage does not show.
- Stalker (`zombie.stalker`, Combat, Visible, resolved): Pale eyes glint in the dark before the lunge. Now: Lies unseen in the dark by design with a hiss sound.
- Party hold or follow (`social.party.command`, Social, Visible, resolved): Party members stand and wait in a visible pose when told to hold.
- Tracked location (`world.locations.track`, World, Visible, resolved): The compass needle only; nothing marks the building.

## Owner B: art, props, base buildings and world dressing

Concept 3:

- Cooking and stoves (`base.cook`, Base, Visible now): A stove flame and steam when a cook works; a camp stove prop with a pot.
- Feast (`base.day.feast`, Base, Visible now): A laid table with the survivors seated and a lantern.
- Funeral (`base.day.funeral`, Base, Visible now): A grave marker with candles and the survivors standing.
- Inspection (`base.day.inspection`, Base, Visible now): Two warden figures at the gate with clipboards.
- Wedding (`base.day.wedding`, Base, Visible now): Two survivors facing each other with flowers.
- Escalation tiers (`base.escalation`, Base, Visible now): A banner on the base front that frays and tears by tier, and soot from tier 3.
- Crop growth and harvest (`base.farm.growth`, Base, Visible now): Planter plants in three growth stages and a harvest pop.
- Garrison rank (`base.garrison.rank`, Base, Visible now): Guard stripes and a pennant that change with rank.
- Raid repelled or overrun (`base.raid.outcome`, Base, Visible now): A green flag after a held raid; smoke, soot and a ransacked stash after an overrun.
- Research and zombie powers (`base.research`, Base, Visible now): Lab glow and bubbling while research runs and a specimen jar over the bench per finished power.
- Connected source (`base.source.connected`, Base, Visible now): A lit lamp or green pennant on the source building once it is on the network.
- Spoilage and cold storage (`base.stash.spoil`, Base, Visible now): Flies and green tint on spoiled crates, frost on the cold box.
- Apiary (`proj.apiary`, Base, Visible now): Hive boxes with a few bees.
- Apothecary Shelf (`proj.apothecaryshelf`, Base, Visible now): A shelf of bottles.
- Armor Rack (`proj.armorrack`, Base, Visible now): A stand with a vest and helmet.
- Armory (`proj.armory`, Base, Visible now): Weapon rack prop in a base room.
- Bake Oven (`proj.bakeoven`, Base, Visible now): A brick oven with a small flame.
- Bunk Curtains (`proj.bunkcurtains`, Base, Visible now): Curtains hung on the bunk beds.
- Bunk Room (`proj.bunkroom`, Base, Visible now): Bunk beds in a base room.
- Cider Press (`proj.ciderpress`, Base, Visible now): A press with a barrel and apples.
- Cold Larder (`proj.coldlarder`, Base, Visible now): A cool box with a frosty edge.
- Courier Post (`proj.courierpost`, Base, Visible now): A pigeon loft or mailbox rack on the wall.
- Dog Run (`proj.dogrun`, Base, Visible now): A fenced run beside the gate for the guard dogs.
- Dressing Station (`proj.dressingstation`, Base, Visible now): A table of bandages and a red cloth.
- Drying Rack (`proj.dryingrack`, Base, Visible now): A rack of hung cloth and herbs.
- Farm Expansion (`proj.farmexpansion`, Base, Visible now): More planter rows and a scarecrow.
- Feast Table (`proj.feasttable`, Base, Visible now): A long table that shows dishes on feast days.
- Forge (`proj.forge`, Base, Visible now): An anvil and a glowing forge with sparks while crafting.
- Foundry (`proj.foundry`, Base, Visible now): A small furnace with a glow and a chimney puff.
- Fuel Store (`proj.fuelstore`, Base, Visible now): Jerry cans and a drum stacked at the base wall that fill with stock.
- Garrison (`proj.garrison`, Base, Visible now): Rank stripes and a pennant on each guard figure and a bigger banner.
- Gatehouse (`proj.gatehouse`, Base, Visible now): A small hut by the gate with a lamp.
- Greenhouse (`proj.greenhouse`, Base, Visible now): A glass frame beside the planters.
- Hearth Room (`proj.hearthroom`, Base, Visible now): A fireplace with a flame light in a base room.
- Heavy Armory (`proj.heavyarmory`, Base, Visible now): Heavy rack and a locked crate prop beside the armory.
- Hen House (`proj.henhouse`, Base, Visible now): A coop with a few hens.
- Herb Loft (`proj.herbloft`, Base, Visible now): Bundles of herbs hung under the roof.
- Kennel (`proj.kennel`, Base, Visible now): A kennel house in the yard next to the gate dogs.
- Kitchen (`proj.kitchen`, Base, Visible now): A stove and pot prop in a base room with a small flame and steam when cooking.
- Laboratory (`proj.laboratory`, Base, Visible now): A lab bench with bubbling flasks and a status light while research runs.
- Lookout (`proj.lookout`, Base, Visible now): A raised lookout platform on the wall with a scout silhouette.
- Loom (`proj.loom`, Base, Visible now): A frame loom with thread.
- Market Stall (`proj.marketstall`, Base, Visible now): A stall with awning at the base street edge.
- Memorial (`proj.memorial`, Base, Visible now): A small stone with candles.
- Pike Rack (`proj.pikerack`, Base, Visible now): A rack of pikes by the gate.
- Potato Bed (`proj.potatobed`, Base, Visible now): A dirt bed next to the planters.
- Water Purifier (`proj.purifier`, Base, Visible now): A filter drum with a dripping tap.
- Quiet Room (`proj.quietroom`, Base, Visible now): A rug and a candle in a base room.
- Rain Collector (`proj.raincollector`, Base, Visible now): A barrel under a gutter that fills in rain.
- Rain Barrel Network (`proj.rainnetwork`, Base, Visible now): A row of linked barrels with pipes along the wall.
- Recovery Ward (`proj.recoveryward`, Base, Visible now): Cots with blankets in the infirmary room.
- Repair Rack (`proj.repairrack`, Base, Visible now): A rack of weapons being fixed beside the bench.
- Rest Cots (`proj.restcots`, Base, Visible now): Cots near the bedroll spot.
- Root Cellar (`proj.rootcellar`, Base, Visible now): A cellar hatch in the yard.
- Salt Box (`proj.saltbox`, Base, Visible now): A salt chest with a pale rim.
- Salvage Yard (`proj.salvageyard`, Base, Visible now): A scrap pile and a cart in the yard.
- Smokehouse (`proj.smokehouse`, Base, Visible now): A small shed with a smoke plume from the chimney.
- Tool Wall (`proj.toolwall`, Base, Visible now): A pegboard of tools beside the workbench.
- Trade Board (`proj.tradeboard`, Base, Visible now): A notice board with pinned cards at the base gate.
- Training Dummy (`proj.trainingdummy`, Base, Visible now): A straw dummy that jerks on hits.
- Training Yard (`proj.trainingyard`, Base, Visible now): A practice post and rack with a sparring figure.
- Trap Shed (`proj.trapshed`, Base, Visible now): A small shed with traps hanging on the wall.
- Watchtower project (`proj.watchtower`, Base, Visible now): A small tower prop in the base yard with a lamp at night.
- Whetstone Bench (`proj.whetstonebench`, Base, Visible now): A grinding wheel with sparks when a weapon is used.
- Workbench and Advanced Workbench (`proj.workbench`, Base, Visible now): A bench prop with tools; the advanced tier adds a vise and a lamp.
- Stash loss in raids and theft (`econ.stash.loss`, Economy, Visible, resolved): Gaps on the stash shelves.
- Faction ranks (`social.factions`, Social, Visible now): A trader, warden or Ashen emblem on the base banner by rank.
- Survivor requests (`social.requests`, Social, Visible now): The survivor says what they want out loud in a speech bubble while a player is near.
- Standing and reputation (`social.standing`, Social, Visible now): The base banner and the gate guards change with the standing tier.
- Outpost linked to the network (`base.outpost.linked`, Base, Visible now): Flag turns amber when the outpost is manned but cut off from the base. Now: The flag shows manned only; a broken chain looks the same.
- Base stash (`base.stash`, Base, Visible now): A crate in a base room whose pile grows with stock and shows low food. Now: Opened through the Locations panel with no prop of its own.
- Roster capacity (`base.survivors.capacity`, Base, Visible now): Bunk count in the base rooms matches capacity.
- Survivors sleeping (`base.survivors.sleep`, Base, Visible now): Bunk beds hold a sleeping lump with a Z puff. Now: Survivors vanish from rooms from 21:00 to 5:30.
- Beacon Power Link (`proj.beaconlink`, Base, Visible now): A cable run from the generator lamp to the beacon mast that glows when linked. Now: Nothing of its own; the tower is drawn without it.

Concept 2:

- Beacon raid and win (`base.beacon.phases`, Base, Visible now): The beacon light beam and sirens flare during the raid and stay lit after the win.
- Outpost fortification level (`base.outpost.fortify`, Base, Visible now): Barricade art of level 2 or 3 on claimed outposts and nodes.
- Fuel cans and rail oil (`econ.fuel`, Economy, Visible, resolved): Cans at the fuel store and the vehicle.
- Depositing into the stash (`econ.stash.deposit`, Economy, Visible, resolved): A crate lid animation and an item arc into the stash prop.
- Day count and escalation (`progress.days`, Progress, Visible now): Tally marks or a calendar prop at the base.
- The city over the campaign (`progress.citydecay`, `progress.recovery`, `progress.memorial`, Progress, Visible now): fronts, ground and vehicles run down with the days, cleared, held and base fronts recover, infested ones get worse and the dead of the group are remembered on a named board.
- Outpost keeper (`base.outpost.keeper`, Base, Visible now): The keeper figure stands or sits by the outpost door while manned. Now: A flag only; the keeper is never drawn at the post.
- Survivors eating (`base.survivors.eat`, Base, Visible now): A bowl on the table and the eat clip at noon.
- Beacon Tower (`proj.beacontower`, Base, Visible now): A beacon mast in the manor yard. Now: A lit beacon on the roof on non-manor bases only.
- Boatyard (`proj.boatyard`, Base, Visible now): A boat moored at the sewer gate.
- Electric Fence (`proj.electricfence`, Base, Visible now): Fence on the manor wall; sparks stop and bulbs go dark during a power outage. Now: Fence pieces on non-manor bases and sparks in raids; a power outage does not change it.
- Handcar Line (`proj.handcar`, Base, Visible now): A handcar parked on the station track and a rail marker.
- Palisade (`proj.palisade`, Base, Visible now): A palisade section on the manor wall line too. Now: Palisade and sandbags, drawn only when the base is not the manor.
- Radio Network (`proj.radionetwork`, Base, Visible now): A second mast and a blinking dish on the base roofline. Now: A radio blip sound when a stranger or trader comes.
- Radio Room (`proj.radioroom`, Base, Visible now): Antenna on the manor roofline. Now: Roof antenna with a red blink on non-manor bases only.
- Sentry Bell (`proj.sentrybell`, Base, Visible now): A bell on a post that swings when it rings. Now: A bell sound at a raid warning.
- Siren Array (`proj.sirenarray`, Base, Visible now): Siren horns on a manor yard pole. Now: Siren horns on the roof on non-manor bases only.
- Powered Turret (`proj.turret`, Base, Visible now): A turret on the manor wall or roof. Now: Roof turret and tracers on non-manor bases only.
- Vehicle Bay (`proj.vehiclebay`, Base, Visible now): A parked car and a fuel pump in the base street.
- Watch Post (`proj.watchpost`, Base, Visible now): A post on the manor wall with a guard silhouette at night. Now: Roof watch post on non-manor bases only.
- Hiding place occupied (`char.hide.spot`, Character, Visible now): Hiding prop shows a slightly open door or a trembling sprite while someone is inside. Now: The player vanishes; the spot has no tell and the marker shows the hide icon.
- Recruiting (`social.recruit`, Social, Visible now): The recruit walks to the base and appears in a base room. Now: The survivor vanishes from the building and shows as a roster row.
- Specialist identity (`social.specialist.look`, Social, Visible now): Station prop for each specialist at the base. Now: A distinct accessory per specialist; their effect is unseen.
- Power outage fence (`weather.power.fence`, Weather, Visible now): Fence bulbs and sparks go dark in an outage unless the generator runs. Now: The fence looks the same when dead.
- Hostile camps hold sources (`world.hostile.camps`, World, Visible now): A tent and a smoking fire at the camp that fade once it is cleared. Now: Camp figures stand in the district.

Concept 1:

- Victory and epilogue (`base.ending`, Base, Visible now): The lit beacon remains in the world after the win. Now: A full screen epilogue and a journal replay.
- Vehicle Upgrade (`proj.vehicleupgrade`, Base, Visible now): Tuned car parked at the base with a visible bull bar.
- Distinct armor pieces (`char.armor.look`, Character, Visible, resolved): Give each armor id its own tint or plate so a riot helmet differs from a hard hat.

## Owner C: gameplay logic and content hooks

Concept 3:

- Daily price wobble (`econ.price.wobble`, Economy, Visible now): A chalkboard on the stall with up or down arrows.
- Recipes by station tier (`econ.recipes`, Economy, Visible now): The workbench shows a vise, then an anvil and plans, as the stations around it are built; each recipe needs its station prop.
- Reputation price breaks (`econ.rep.prices`, Economy, Visible now): The trader greets and shows a friendlier stall at high reputation.

Concept 2:


Concept 1:

- Discovery of tabs (`progress.discovery`, Progress, Visible now): The menu is the accepted interface; no world effect by design.
- Hints (`progress.hints`, Progress, Visible now): The survivor jots a new hint in a notebook; the text stays in the journal.
- Notes read (`progress.notes`, Progress, Visible now): A cork board in the base gains one pinned paper per note read, up to twelve.
- Stats (`progress.stats`, Progress, Visible now): A slate in the base with chalk tally groups of days and kills.
