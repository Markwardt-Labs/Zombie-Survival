# Mechanic visuals audit

Every mechanic is checked for what the player can see in the world (a sprite, prop, animation, effect, marker, light or figure change) as opposed to only a menu line, number, journal line, sound or invisible rule. The data is `Source/Core/MechanicVisuals.cs`; `MechanicVisualTests` keeps ids unique, Visible entries described and named types real, and the Missing count at or under `MechanicVisuals.ExpectedMissingCeiling`, which is lowered as gaps close. `MechanicVisuals.Missing` and `Partial` are the lists to drain.

Status: Partial 13, Missing 18, every other entry Visible (the registry in `Source/Core/MechanicVisuals.cs` is the source of truth; `ExpectedMissingCeiling` caps the missing count).


Findings that cut across entries:

- Gameplay logic now has visuals (Owner C): small pops show experience, saved materials, deposited goods, station use, meal plates and the trader's mood (`CuePop`); zombies show three notice stages synced in the snapshot (`ZombieAlertRules`); the day kind, raid type, tier and wardens ride one status packet (`WorldStatus`); horizon smoke, a source beam, patrolling wardens, worn hostile gear, calm critters and contract done or late markers show the rest. The tenth content wave adds eight cue scenes (`event.cues.tenth`).

- Every base project except windows (sandbags) and the transport projects now draws a prop in the base (`BaseLayoutPlan`, `BasePropArt`): rooms and the yard of the manor, rooms and the roof of a building.
- Conditions now show on the figure and the screen edges (`FigureTells`); there is no status text.
- Noise, stealth and zombie noticing now show as ground rings, a crouch pose and zombie head snaps; the dark and light notice range still has no tell.
- Raid warnings, base days (feast, funeral, wedding, fight, inspection), events of the sixth, seventh and ninth wave cues and bells are sound only; the car alarm and far gunfire now show.
- Containers, forage sites and sources keep one look whatever happened to them (searched, picked, connected, cleared).
- There is no hunger, thirst, fatigue or morale meter for the player, so nothing to draw; base survivors miss meals unseen.

Worst first (most conceptual today, most felt in play):

1. Zombie noticing, doubt and giving up (`zombie.alert`, `zombie.giveup`): a head snap and exclamation burst, then a visible slow down.
2. Raid warning (`base.raid.telegraph`, `base.raid.types`): dust and torch glow at the street end, silhouettes and a tint per type, not only a horn.
3. The eight silent conditions (`cond.mending` to `cond.drowsy`) plus bleeding and sickness as text only.
4. Noise and stealth (`char.noise.radius`, `char.stealth.crouch`, `combat.noise.gunshot`): a faint ring and zombie head turns; crouch needs an input and a pose.
5. About 58 base projects with no prop (Kitchen, Workbench, Armory, Laboratory, Forge, Loom, Apiary and the rest): one small prop per project in the base zone.
6. Connected sources and group completion (`base.source.connected`, `base.source.group`): a lit lamp on the source building.
7. Crafting, repair, research (`base.craft.progress`, `base.repair`, `base.research`): a work clip at a station with sparks.
9. Crops, spoilage and the stash (`base.farm.growth`, `base.stash.spoil`, `base.stash`): planter stages, flies on spoiled crates, a crate that fills.
10. Base days (`base.day.*`): table, grave, flowers, scuffle and warden figures.
11. Survivor life (`base.survivors.meals`, `base.survivors.sleep`, `base.survivors.roles`, `social.bonds`, `social.temperament`): bunks, tools in hand, seats together.
12. Standing, factions, garrison and escalation (`social.standing`, `social.factions`, `proj.garrison`, `base.escalation`): banner emblem, guard stripes and soot.
14. Weapon mods and wear (`combat.mods`, `combat.weapon.wear`, `combat.armor.wear`): glints, cracks and dents on the sprites.
15. Flashlight battery and clothing against weather (`char.flashlight.battery`, `cond.cold`, `cond.hot`, `cond.wet`).
16. Survivor requests and the outpost network (`social.requests`, `base.outpost.linked`, `base.outpost.keeper`).
17. Noise events with no prop reaction (`event.caralarm`, `event.gunfire`, `event.bells`, `event.cues.sixth`, `event.cues.seventh`, `event.cues.ninth`).
18. Skills and perks (`char.skills.levels`, `char.skills.perks`, `progress.research.powers`).
20. Manor base gaps: palisade, fence, turret, watch post, antenna, beacon and siren are not drawn when the manor is the base.

Recommended minimal visual per gap, grouped by owner and ordered by how conceptual the mechanic is today (3 is a number or rule with nothing to see, 2 is menu, text or sound only, 1 is a small gap). Partial entries say what shows now.

## Owner A: character, combat, effects, figures, lighting and interface feedback

Concept 3:

- Crafting in progress (`base.craft.progress`, Base, Visible now): The figure plays the work clip at the bench with sparks and the item appears at the end.
- Scuffle (`base.day.fight`, Base, Missing): Two survivors trade the attack clip then separate.
- Specialists at work (`base.specialist.work`, Base, Missing): Scientist at the lab bench, engineer at the workshop, scout on the wall.
- Missed meals (`base.survivors.meals`, Base, Missing): Hungry survivors slump and show an empty bowl; one that leaves walks out of the gate.
- Floodlights (`proj.floodlights`, Base, Visible now): Lit lamp cones in the base zone and a darker raid at night.
- Lantern Rack (`proj.lanternrack`, Base, Visible now): A rack of small lanterns glowing by the door at night.
- Skill levels (`char.skills.levels`, Character, Visible, resolved): Small insignia on the figure or a ring burst at level up, with the melee grip changing at level 5. Now: A ring of light and sparkles on every level up.
- Skill perks (`char.skills.perks`, Character, Visible, resolved): Perk icon in the journal plus a visible effect per perk (quiet step dust, steadier swing).
- Friends and rivals (`social.bonds`, Social, Visible, resolved): Friends sit together in the idle hours and rivals face away.
- Temperaments (`social.temperament`, Social, Visible, resolved): Early risers at work at dawn, owls awake at night, a loner apart from the group.
- Raid warning (`base.raid.telegraph`, Base, Partial): Dust and torch glow at the street end, silhouettes at the screen edge and the guards turning. Now: A horn, howl or siren sound for 20 seconds.
- Farm, craft, heal, engineer and cook roles (`base.survivors.roles`, Base, Visible now): Role props in hand (hoe, hammer, bandage, wrench, ladle) and a station icon.
- Vehicle fuel (`world.vehicles.fuel`, World, Visible, resolved): Exhaust puff while driving that stops when fuel runs out. Now: A fuel can is burned unseen every 400 seconds.

Concept 2:

- Fitting a mod (`base.mods.fit`, Base, Missing): Short work clip and a glint on the weapon.
- Raid type look (`base.raid.types`, Base, Missing): A different glow or banner per type, such as green mist for spitters and red for a night raid.
- Bench repair of weapons (`base.repair`, Base, Missing): Hammer clip and spark at the bench with the weapon sprite returning mended.
- Raw food and cooked dishes (`econ.food.raw`, Economy, Missing): A plain dish sprite versus a cooked one; raw sickness gives the green tint.
- Rain on fire (`weather.fire.rain`, Weather, Visible, resolved): Fire patches and braziers burn lower and hiss in rain.
- Guard role (`base.survivors.guard`, Base, Visible now): Guard posted at the gate in the base street while on watch, with a lamp at night.
- Dark and light stealth (`char.stealth.dark`, Character, Visible, resolved): Zombie head turn and pause when the player is in shadow, snap toward a lit flashlight. Now: The lighting itself shows but not its effect on notice range.
- Drowned and swimmers (`zombie.drowned`, Combat, Visible, resolved): Wake ripples when fast in water and green droplets on a poisoning hit. Now: Pale blue figure that speeds up in water.
- Grinder shock wave (`zombie.grinder`, Combat, Visible, resolved): Expanding dust ring on death. Now: Boom sound and damage within 130 px.
- Locations discovery (`progress.locations`, Progress, Visible, resolved): A found location glows briefly in the street the first time it is found. Now: A list in the menu and a compass needle.
- Dog hunger and feeding (`social.relationship.dogs`, Social, Partial): A dog sits and eats at the base. Now: Dogs eat unseen from the stash.

Concept 1:

- Arrow and bolt recovery (`combat.recovery`, Combat, Visible, resolved): Spent arrows stick in the corpse and fly to the bag when recovered.
- Difficulty (`char.difficulty`, Character, Partial): Nightmare keeps a darker red vignette edge and a redder moon; Easy lightens it. Now: Chosen in the start dialog and shown as a journal stats line.
- Gas, acid and poison (`cond.poison`, Character, Visible, resolved): Green droplets rising off the figure while poisoned by a drowned hit. Now: A green or orange screen flash and the hazard puddle itself.
- Caltrops (`combat.caltrops`, Combat, Visible, resolved): Zombie limps or hops for the 2.5 seconds it is held. Now: A trap sprite on the ground.
- Gas mask and hazmat (`zombie.gas.protection`, Combat, Visible, resolved): Mask drawn on the figure and fewer hit flashes in gas. Now: Worn pieces may draw but halved gas damage does not show.
- Stalker (`zombie.stalker`, Combat, Visible, resolved): Pale eyes glint in the dark before the lunge. Now: Lies unseen in the dark by design with a hiss sound.
- Respawn point (`progress.respawn`, Progress, Visible, resolved): A brief glow at the bed or bedroll when set. Now: A bed or bedroll prop sets it with no tell.
- Party hold or follow (`social.party.command`, Social, Partial): A small hold marker over party members like the dog command marker. Now: The party stops or follows with no mark.
- Bright moon (`weather.moon.bright`, Weather, Partial): A larger full moon with a bright halo and sharper shadows. Now: A cool tint only.
- Tracked location (`world.locations.track`, World, Visible, resolved): A faint pulsing light on the tracked building within 400 px. Now: The compass needle only.

## Owner B: art, props, base buildings and world dressing

Concept 3:

- Cooking and stoves (`base.cook`, Base, Visible now): A stove flame and steam when a cook works; a camp stove prop with a pot.
- Feast (`base.day.feast`, Base, Visible now): A laid table with the survivors seated and a lantern.
- Funeral (`base.day.funeral`, Base, Visible now): A grave marker with candles and the survivors standing.
- Inspection (`base.day.inspection`, Base, Visible now): Two warden figures at the gate with clipboards.
- Wedding (`base.day.wedding`, Base, Visible now): Two survivors facing each other with flowers.
- Escalation tiers (`base.escalation`, Base, Missing): Torn banner and soot on the base walls as escalation rises.
- Crop growth and harvest (`base.farm.growth`, Base, Visible now): Planter plants in three growth stages and a harvest pop.
- Garrison rank (`base.garrison.rank`, Base, Visible now): Guard stripes and a pennant that change with rank.
- Raid repelled or overrun (`base.raid.outcome`, Base, Missing): Smoke and a ransacked stash prop when overrun; a raised flag when repelled.
- Research and zombie powers (`base.research`, Base, Visible now): Lab glow and bubbling while research runs and a trophy jar per finished power.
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
- Stash loss in raids and theft (`econ.stash.loss`, Economy, Missing): Gaps on the stash shelves.
- Faction ranks (`social.factions`, Social, Visible now): A trader, warden or Ashen emblem on the base banner by rank.
- Survivor requests (`social.requests`, Social, Visible now): A speech icon or lantern over the survivor who wants help and a marker at the job place.
- Standing and reputation (`social.standing`, Social, Visible now): The base banner and the gate guards change with the standing tier.
- Outpost linked to the network (`base.outpost.linked`, Base, Visible now): Flag turns amber when the outpost is manned but cut off from the base. Now: The flag shows manned only; a broken chain looks the same.
- Base stash (`base.stash`, Base, Visible now): A crate in a base room whose pile grows with stock and shows low food. Now: Opened through the Locations panel with no prop of its own.
- Roster capacity (`base.survivors.capacity`, Base, Visible now): Bunk count in the base rooms matches capacity.
- Survivors sleeping (`base.survivors.sleep`, Base, Visible now): Bunk beds hold a sleeping lump with a Z puff. Now: Survivors vanish from rooms from 21:00 to 5:30.
- Beacon Power Link (`proj.beaconlink`, Base, Visible now): A cable run from the generator lamp to the beacon mast that glows when linked. Now: Nothing of its own; the tower is drawn without it.

Concept 2:

- Beacon raid and win (`base.beacon.phases`, Base, Visible now): The beacon light beam and sirens flare during the raid and stay lit after the win.
- Outpost fortification level (`base.outpost.fortify`, Base, Visible now): Barricade art of level 2 or 3 on claimed outposts and nodes.
- Fuel cans and rail oil (`econ.fuel`, Economy, Missing): Cans at the fuel store and the vehicle.
- Depositing into the stash (`econ.stash.deposit`, Economy, Missing): A crate lid animation and an item arc into the stash prop.
- Day count and escalation (`progress.days`, Progress, Visible now): Tally marks or a calendar prop at the base.
- Searched containers (`world.container.searched`, World, Missing): Drawers open or lids ajar and a dimmer sprite after a container is searched.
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
- Locked containers (`world.container.locked`, World, Partial): A padlock sprite on locked containers that opens when picked. Now: Only the lock icon on the action marker.
- Forage depleted and regrown (`world.forage.depleted`, World, Partial): Picked bare variant until it regrows and a rain barrel that fills with water. Now: A pond, plant or barrel looks the same whatever was taken.
- Hostile camps hold sources (`world.hostile.camps`, World, Visible now): A tent and a smoking fire at the camp that fade once it is cleared. Now: Camp figures stand in the district.
- Safes and keys (`world.safe`, World, Partial): Safe door swings open after the key is used. Now: A safe prop with only the lock icon.
- Safehouse supply cache (`world.safehouse.cache`, World, Partial): Full and empty variants of the cache crate. Now: A cache prop that refills every 20 minutes unseen.

Concept 1:

- Victory and epilogue (`base.ending`, Base, Visible now): The lit beacon remains in the world after the win. Now: A full screen epilogue and a journal replay.
- Vehicle Upgrade (`proj.vehicleupgrade`, Base, Visible now): Tuned car parked at the base with a visible bull bar.
- Distinct armor pieces (`char.armor.look`, Character, Partial): Give each armor id its own tint or plate so a riot helmet differs from a hard hat. Now: Only head and body slots draw and several pieces share one look.
- Barter deals (`econ.barter`, Economy, Partial): The traded goods appear on the stall counter and a hand-off clip. Now: A dialogue panel list; items move between bags.
- Contract payout (`econ.contract.payout`, Economy, Partial): A small crate handed over at the board. Now: Items appear in the bag.
- Searched secret (`world.secret.found`, World, Partial): The hiding piece stays moved after the stash is found. Now: The stash is searched like a container.

## Owner C: gameplay logic and content hooks

Concept 3:

- Daily price wobble (`econ.price.wobble`, Economy, Visible now): A chalkboard on the stall with up or down arrows.
- Recipes by station tier (`econ.recipes`, Economy, Missing): Recipes grouped by visible station props in the base.
- Reputation price breaks (`econ.rep.prices`, Economy, Visible now): The trader greets and shows a friendlier stall at high reputation.

Concept 2:


Concept 1:

- Discovery of tabs (`progress.discovery`, Progress, Missing): Menu tabs appear as found; no world change needed.
- Hints (`progress.hints`, Progress, Missing): Hints stay in the journal by design; add only an unread dot.
- Notes read (`progress.notes`, Progress, Missing): A read note drops as paper litter in the bag only; leave as is.
- Stats (`progress.stats`, Progress, Missing): A tally of days and kills as chalk marks on the base wall.
