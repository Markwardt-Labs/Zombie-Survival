namespace Markwardt.ZombieSurvival;

/// <summary>The part of the game a mechanic belongs to.</summary>
public enum VisualArea : byte
{
    Character,

    Combat,

    Base,

    World,

    Weather,

    Economy,

    Social,

    Progress,
}

/// <summary>How well a mechanic can be seen in the game world.</summary>
public enum VisualStatus : byte
{
    /// <summary>A sprite, prop, animation, effect, marker or light shows it.</summary>
    Visible,

    /// <summary>Only part of it shows, or it shows only in a menu line, text label, sound or on some bases.</summary>
    Partial,

    /// <summary>Nothing in the world shows it: it is a number, a rule, a menu line or a journal line.</summary>
    Missing,
}

/// <summary>Who does the work to give a mechanic a visual: A is character, combat, effects, figures, lighting and interface feedback; B is art, props, base buildings and world dressing; C is gameplay logic and content hooks.</summary>
public enum VisualOwner : byte
{
    A,

    B,

    C,
}

/// <summary>One audited mechanic and what the player can see of it.</summary>
/// <param name="Id">The unique id, dotted by topic.</param>
/// <param name="Area">The area of the game.</param>
/// <param name="Name">The short name.</param>
/// <param name="Representation">What the player sees now (empty when nothing).</param>
/// <param name="Status">How visible it is.</param>
/// <param name="Owner">Who closes the gap.</param>
/// <param name="Concept">How conceptual it is today for a Partial or Missing entry: 3 is an invisible number or rule, 2 is a menu, text or sound only, 1 is a small gap. 0 for Visible.</param>
/// <param name="Fix">The recommended minimal in world visual for a Partial or Missing entry.</param>
/// <param name="Proof">Comma separated type names that draw it, checked to exist by the tests.</param>
public sealed record MechanicVisual(string Id, VisualArea Area, string Name, string Representation, VisualStatus Status, VisualOwner Owner, int Concept, string Fix, string Proof);

/// <summary>The audit of every mechanic against what the player can see in the world, so the gaps can be drained over time. Pure data.</summary>
public static class MechanicVisuals
{
    /// <summary>Every audited mechanic.</summary>
    public static readonly IReadOnlyList<MechanicVisual> All = Build();

    /// <summary>The mechanics with no visual in the world.</summary>
    public static readonly IReadOnlyList<MechanicVisual> Missing = All.Where(m => m.Status == VisualStatus.Missing).ToList();

    /// <summary>The mechanics that show only in part.</summary>
    public static readonly IReadOnlyList<MechanicVisual> Partial = All.Where(m => m.Status == VisualStatus.Partial).ToList();

    /// <summary>The most missing mechanics the registry may hold. Lower it as visuals are added so the count can only go down.</summary>
    public static readonly int ExpectedMissingCeiling = 18;

    private static MechanicVisual Vis(VisualArea area, string id, string name, string representation, char owner, string proof)
        => new(id, area, name, representation, VisualStatus.Visible, (VisualOwner)(owner - 'A'), 0, string.Empty, proof);

    private static MechanicVisual Part(VisualArea area, string id, string name, string representation, char owner, int concept, string fix, string proof = "")
        => new(id, area, name, representation, VisualStatus.Partial, (VisualOwner)(owner - 'A'), concept, fix, proof);

    private static MechanicVisual Miss(VisualArea area, string id, string name, char owner, int concept, string fix)
        => new(id, area, name, string.Empty, VisualStatus.Missing, (VisualOwner)(owner - 'A'), concept, fix, string.Empty);

    private static List<MechanicVisual> Build()
    {
        List<MechanicVisual> list = [];
        CharacterEntries(list);
        ConditionsEntries(list);
        CombatEntries(list);
        ZombiesEntries(list);
        BaseProjectsEntries(list);
        BaseLifeEntries(list);
        WorldEntries(list);
        WeatherEntries(list);
        EventsEntries(list);
        EconomyEntries(list);
        SocialEntries(list);
        ProgressEntries(list);
        return list;
    }

    private static void CharacterEntries(List<MechanicVisual> list)
    {
        VisualArea a = VisualArea.Character;
        list.Add(Vis(a, "char.body", "Body and clothes", "Male or female figure with skin, hair, beard, hat, shirt, pants and pack", 'A', "FigureRenderer,SurvivorLook"));
        list.Add(Vis(a, "char.clips", "Animation clips", "Idle, walk, sprint, search, attack, hurt, die and rise frames", 'A', "FigureAnimator,AnimClip"));
        list.Add(Vis(a, "char.nameplate", "Co-op name plate", "Name plate over other players, dimmed when dead", 'A', "NameTagArt"));
        list.Add(Vis(a, "char.flashlight", "Flashlight", "Cone PointLight2D from the player while on", 'A', "PlayerActor,LightRig"));
        list.Add(Vis(a, "char.health", "Health", "Blood creeping in from the screen edges and a red tint below 25 percent", 'A', "GameHud"));
        list.Add(Vis(a, "char.hurt", "Taking damage", "Hurt clip, blood burst and a red flash", 'A', "GameHud,FxKind"));
        list.Add(Vis(a, "char.death", "Death", "Body lies where it fell under a dark red screen", 'A', "PlayerActor,GameHud"));
        list.Add(Vis(a, "char.sprint", "Sprinting", "Sprint stride clip and a dust puff on concrete", 'A', "FigureAnimator,FxKind"));
        list.Add(Vis(a, "char.ride", "Riding", "Car, upgraded car, handcar or boat drawn under the figure", 'A', "TransportArt,RideKind"));
        list.Add(Vis(a, "char.armor.worn", "Worn helmet and vest", "Helmet and vest drawn on the figure and sent to other players", 'A', "FigureRenderer,FigureLook"));
        list.Add(Vis(a, "char.weapon.held", "Held weapon", "Weapon sprite by style in the hand with a lit slot border", 'A', "FigureWeaponArt,FigureWeapon"));
        list.Add(Vis(a, "char.ranged.pose", "Gun pose", "Aim and recoil clip with a gun look per weapon", 'A', "FigureAnimator,FigureWeaponArt"));
        list.Add(Vis(a, "char.reload", "Reloading", "Crouch reload animation with a progress bar", 'A', "FigureAnimator"));
        list.Add(Vis(a, "char.search.clip", "Searching", "Crouched search clip while holding E", 'A', "FigureAnimator"));
        list.Add(Vis(a, "char.stamina", "Stamina and winded", "Bent over with breath puffs while the sprint gate is closed", 'A', "FigureTells,FigureTellRules"));
        list.Add(Part(a, "char.armor.look", "Distinct armor pieces", "Only head and body slots draw and several pieces share one look", 'B', 1, "Give each armor id its own tint or plate so a riot helmet differs from a hard hat", "FigureRenderer"));
        list.Add(Vis(a, "char.weapon.remote", "Other players' weapons", "The held weapon style travels in the player snapshot and is drawn on remote players", 'A', "PlayerActor"));
        list.Add(Vis(a, "char.hide.spot", "Hiding place occupied", "A door ajar, a propped lid, a lumpy blanket or a loose car door shows on a hiding place while someone is inside it; an empty one shows nothing", 'B', "ZoneView,SocialArt,SocialVisualRules"));
        list.Add(Vis(a, "char.flashlight.battery", "Flashlight battery", "The beam dims and flickers in the last 20 seconds of a battery (only dims with reduced flashing) and clicks off with a spark", 'A', "PlayerActor,FigureTellRules"));
        list.Add(Vis(a, "char.skills.levels", "Skill levels", "A ring of light in the color of the skill on every level up, and a belt pip in that color for every skill with an unlocked perk", 'A', "FigureTells,SkillBadgeRules"));
        list.Add(Vis(a, "char.skills.levelup", "Level up", "A gold ring of light at the feet and rising sparkles on every level", 'A', "FigureTells"));
        list.Add(Vis(a, "char.skills.perks", "Skill perks", "A belt pip per trained skill that grows taller and brighter with each perk, and a second wider ring in the skill color when a level unlocks a perk", 'A', "FigureTells,SkillBadgeRules"));
        list.Add(Vis(a, "char.stealth.crouch", "Crouch stealth", "Crouch key (Ctrl) lowers and slows the figure, drops the flashlight, widens the shadow and cuts noise; the pose and weapon sync to other players", 'A', "PlayerActor,FigureTellRules,StealthRules"));
        list.Add(Vis(a, "char.stealth.dark", "Dark and light stealth", "A crouch on dark ground with no light on dims the figure and puts a shade under it with dark motes; a lit flashlight or fire removes it", 'A', "FigureTells,FigureTellRules"));
        list.Add(Vis(a, "char.noise.radius", "Noise radius", "A faint ground ring spreads as far as a step, sprint, swing, shot, whistle, firecracker or alarm is heard; a crouched step makes none", 'A', "NoiseRing,FigureTellRules"));
        list.Add(Part(a, "char.difficulty", "Difficulty", "Chosen in the start dialog and shown as a journal stats line", 'A', 1, "Nightmare keeps a darker red vignette edge and a redder moon; Easy lightens it", "GameHud"));
    }

    private static void ConditionsEntries(List<MechanicVisual> list)
    {
        VisualArea a = VisualArea.Character;
        list.Add(Vis(a, "cond.bleed", "Bleeding", "Blood drips from the figure and a red vignette beats once a second; the text label is gone", 'A', "FigureTells,FigureTellRules,GameHud"));
        list.Add(Vis(a, "cond.sick", "Illness", "A green tinted, slumped figure that retches now and then, with a pale green screen edge wash", 'A', "FigureTells,FigureTellRules,ActorSprite"));
        list.Add(Vis(a, "cond.mending", "Mending", "Green crosses rise off the figure while health comes back", 'A', "FigureTells,FigureTellRules"));
        list.Add(Vis(a, "cond.rested", "Rested", "A burst of bright sparkles when the rest starts and a few more while it lasts", 'A', "FigureTells,FigureTellRules"));
        list.Add(Vis(a, "cond.warm", "Warm", "A faint orange glow round the figure and no cold breath", 'A', "FigureTells,FigureTellRules"));
        list.Add(Vis(a, "cond.steady", "Steady", "A thin blue shimmer ellipse round the figure while it lasts", 'A', "FigureTells,FigureTellRules"));
        list.Add(Vis(a, "cond.clotted", "Clotted", "A bandage patch on the figure's arm while the clot holds", 'A', "FigureTells,FigureTellRules"));
        list.Add(Vis(a, "cond.numb", "Numb", "A washed out grey figure and a grey screen edge", 'A', "FigureTells,FigureTellRules,GameHud"));
        list.Add(Vis(a, "cond.jittery", "Jittery", "A shaking figure with motion lines at the hands", 'A', "FigureTells,FigureTellRules,ActorSprite"));
        list.Add(Vis(a, "cond.drowsy", "Drowsy", "A slumped, bluish figure with Z puffs and a slow dark blink at the screen edge, with a slower stride", 'A', "FigureTells,FigureTellRules,GameHud"));
        list.Add(Vis(a, "cond.slow", "Crawler slow", "Dust drag lines at the feet and a half speed stride while a grip holds the player", 'A', "FigureTells,PlayerActor"));
        list.Add(Vis(a, "cond.poison", "Gas, acid and poison", "Green droplets rise off a poisoned figure on every machine (a flag in the player snapshot), the hazard puddle, and a screen flash that is weaker with a mask", 'A', "FigureTells,HazardPatch"));
        list.Add(Vis(a, "cond.cold", "Cold clothing", "Breath puffs in a cold snap and a shiver unless the worn clothes are warm", 'A', "FigureTells,FigureTellRules"));
        list.Add(Vis(a, "cond.hot", "Heat", "Sweat drops run down the face in a heatwave and the figure droops a little", 'A', "FigureTells,FigureTellRules"));
        list.Add(Vis(a, "cond.wet", "Rain gear and wet", "A darker bluish figure that drips in rain without rain gear", 'A', "FigureTells,FigureTellRules"));
        list.Add(Vis(a, "cond.clothing.noise", "Noisy armor", "Small sparks rattle off the feet at each step of heavy plate", 'A', "FigureTells,FigureTellRules"));
    }

    private static void CombatEntries(List<MechanicVisual> list)
    {
        VisualArea a = VisualArea.Combat;
        list.Add(Vis(a, "combat.melee", "Melee swing", "Attack clip with blood or dust burst on a hit", 'A', "FigureAnimator,BurstEffect"));
        list.Add(Vis(a, "combat.shot", "Gunshot", "Tracer, muzzle flash and ejected casing", 'A', "ShotEffect"));
        list.Add(Vis(a, "combat.throw", "Thrown weapons", "A flying knife, axe, javelin or bolas along the lane", 'A', "ThrownVisual"));
        list.Add(Vis(a, "combat.flare", "Flare", "A bright red light for 25 seconds", 'A', "FlareLight"));
        list.Add(Vis(a, "combat.firecracker", "Firecracker", "A thrown arc and a bang flash", 'A', "BangFlash"));
        list.Add(Vis(a, "combat.molotov", "Molotov and fire patch", "Burning ground patch with flame light", 'A', "PatchVisual,GroundPatch"));
        list.Add(Vis(a, "combat.trap.armed", "Traps placed", "Bear, spike, alarm, tripwire, caltrops, glass and fire trap sprites on the ground", 'B', "TrapVisual,TrapArt"));
        list.Add(Vis(a, "combat.trap.sprung", "Traps sprung", "A sprung texture per trap kind", 'B', "TrapVisual,TrapArt"));
        list.Add(Vis(a, "combat.bedroll", "Bedroll", "A rolled out bedroll prop that zombies tear apart", 'B', "TrapArt"));
        list.Add(Vis(a, "combat.zombie.bleed", "Weapon bleed on zombies", "A blood burst on the zombie every second while the cut runs", 'A', "FxKind"));
        list.Add(Vis(a, "combat.dog.bite", "Dog bite", "Dog figure bites and barks near zombies", 'A', "DogActor"));
        list.Add(Vis(a, "combat.party.down", "Party member down", "Party member lies down and stands up again", 'A', "PartyActor"));
        list.Add(Vis(a, "combat.hostile", "Hostile survivors", "Dark jacket figures with maroon beanies and melee weapons", 'A', "HostileActor,HostileArt"));
        list.Add(Vis(a, "combat.stagger", "Weapon stagger", "A reeling wobble with yellow sparks over the head during a hurt state, a head snap back on the hit", 'A', "FigureTells,ZombieActor"));
        list.Add(Vis(a, "combat.root", "Rooting traps, bolas and nets", "Rope wraps the held zombie and it struggles", 'A', "FigureTells,ZombieActor"));
        list.Add(Vis(a, "combat.weapon.wear", "Weapon durability", "Chips and splinters fly off a worn weapon at each blow, more as it nears breaking, and a snap burst when it breaks", 'A', "FigureTells,FigureTellRules"));
        list.Add(Vis(a, "combat.armor.wear", "Armor wear", "Flakes fly off worn armor at each hit, more as it wears, and a snap burst when a piece breaks", 'A', "FigureTells,FigureTellRules"));
        list.Add(Vis(a, "combat.mods", "Weapon mods", "A glint in the color of the fitted mod sparkles at the front of the held weapon", 'A', "FigureTells,FigureTellRules"));
        list.Add(Vis(a, "combat.noise.gunshot", "Gunshot noise and attraction", "A ground ring at the shooter sized by the shot's noise, seen by everyone in the zone; the lured dead turn to the spot", 'A', "NoiseRing,ShotEffect"));
        list.Add(Vis(a, "combat.noise.alarm", "Wind-up alarm and noise traps", "Blinking lamps over an alarm trap twice a second (steady when flashing is reduced) and a sound ring", 'A', "AlarmLamp,NoiseRing"));
        list.Add(Vis(a, "combat.whistle", "Whistle", "A sound ring spreads from the blower and the dead turn toward it", 'A', "NoiseRing,FigureTellRules"));
        list.Add(Vis(a, "combat.smoke", "Smoke bomb", "Zombies in the cloud lose track and sigh with a lowered head", 'A', "FigureTells,ZombieActor"));
        list.Add(Vis(a, "combat.recovery", "Arrow and bolt recovery", "A hit arrow, bolt, stone or blade stands in the ground at the target, then lifts toward the shooter and fades if it is picked up, or snaps and fades if it is lost", 'A', "StuckAmmo,FxKind"));
        list.Add(Vis(a, "combat.caltrops", "Caltrops", "A scatter of spikes on the ground that shows blood stains once sprung, and a zombie held by them limps forward with red drops and steel glints", 'A', "TrapArt,FigureTells"));
    }

    private static void ZombiesEntries(List<MechanicVisual> list)
    {
        VisualArea a = VisualArea.Combat;
        list.Add(Vis(a, "zombie.kinds", "Zombie kinds and outfits", "Every kind has its own body, builds, outfits and mutations", 'A', "FigureRenderer,ZombieOutfits"));
        list.Add(Vis(a, "zombie.elite", "Elite zombies", "A pulsing red aura and a crown", 'A', "EliteMark"));
        list.Add(Vis(a, "zombie.wounds", "Zombie wounds", "Up to three blood marks as health falls", 'A', "WoundArt"));
        list.Add(Vis(a, "zombie.corpse", "Corpses", "The body lies for five minutes then disappears", 'A', "ZombieActor"));
        list.Add(Vis(a, "zombie.riot", "Riot shield", "Sparks where light hits glance off", 'A', "FxKind"));
        list.Add(Vis(a, "zombie.screamer", "Screamer", "A scare burst and a scream when it spots a player", 'A', "FxKind"));
        list.Add(Vis(a, "zombie.spitter", "Spitter acid", "A lobbed glob and a burning acid puddle", 'A', "HazardPatch"));
        list.Add(Vis(a, "zombie.bloater", "Bloater burst", "A green gas cloud on death", 'A', "HazardPatch"));
        list.Add(Vis(a, "zombie.burned", "Burned fire", "A fire patch with flame light on death", 'A', "HazardPatch,FireLight"));
        list.Add(Vis(a, "zombie.crawler", "Crawler", "Drags along the floor and lies in wait", 'A', "ZombieActor"));
        list.Add(Vis(a, "zombie.hive", "Hive mother", "Huge immobile nest figure that births zombies", 'A', "ZombieActor"));
        list.Add(Vis(a, "zombie.migration", "Migration", "A line of zombies marching down the street", 'A', "ZombieActor"));
        list.Add(Vis(a, "zombie.horde.warning", "Horde warning", "Screen shake and a flash with the roar chorus", 'A', "GameHud"));
        list.Add(Vis(a, "zombie.stalker", "Stalker", "A pair of pale eyes glints now and then where a stalker lies hidden in the dark, close to the player", 'A', "DarkEyes,ZombieActor"));
        list.Add(Vis(a, "zombie.grinder", "Grinder shock wave", "Two rings of dust spread over the ground to the blast radius when a grinder dies, with the boom and the shake", 'A', "NoiseRing,FxKind"));
        list.Add(Vis(a, "zombie.revenant", "Revenant regeneration", "Green sparkles knit while it heals; a crippled one sags, lists and drips", 'A', "FigureTells,ZombieActor"));
        list.Add(Vis(a, "zombie.drowned", "Drowned and swimmers", "A pale blue figure with rings of ripples at its feet while it swims fast in water, and green droplets on a poisoned player", 'A', "FigureTells,ZombieActor"));
        list.Add(Vis(a, "zombie.howler", "Howler", "A far sound ring spreads from the howl", 'A', "NoiseRing,FigureTellRules"));
        list.Add(Vis(a, "zombie.alert", "Zombie noticing a player", "Head snap back, a small hop, red glowing eyes and kicked up dust when a zombie notices", 'A', "FigureTells,ZombieActor"));
        list.Add(Vis(a, "zombie.giveup", "Pursuit doubt and giving up", "Doubt keeps the head low and shows from the stage on every peer; giving up lowers the head with a grey sigh", 'A', "FigureTells,ZombieActor"));
        list.Add(Vis(a, "zombie.detect", "Detect range modifiers", "Zombies at the edge of notice halt and sway in three stages (idle, uneasy, noticing), shrunk by fog and storm, and the stage is synced to every player", 'C', "ZombieAlertRules,ZombieActor"));
        list.Add(Vis(a, "zombie.lure", "Lured zombies", "The lured zombie turns its head to the noise and pauses before it walks", 'A', "ZombieActor,NoiseRing"));
        list.Add(Vis(a, "zombie.gas.protection", "Gas mask and hazmat", "A gas mask with round lenses and a canister and a yellow hazmat suit drawn on the figure, a filter glint in the gas and a weaker screen flash", 'A', "FigureRenderer,FigureTells"));
    }

    private static void BaseProjectsEntries(List<MechanicVisual> list)
    {
        VisualArea a = VisualArea.Base;
        list.Add(Vis(a, "proj.banner", "Base banner", "A faded banner on the base facade or yard", 'B', "BaseMarkerArt,BaseMarkerPlan"));
        list.Add(Vis(a, "proj.windows", "Barricaded Windows", "Sandbags in front of the base", 'B', "BaseMarkerArt"));
        list.Add(Vis(a, "proj.palisade", "Palisade", "Sharpened stakes along the manor yard fence and on the roof edge, plus the facade piece on other bases", 'B', "BasePropArt,BaseLayoutPlan,BaseMarkerArt"));
        list.Add(Vis(a, "proj.electricfence", "Electric Fence", "Insulated wire fence along the yard fence with a crackle that stops in a power outage without a generator", 'B', "BasePropArt,BaseLayoutPlan,BasePropFx"));
        list.Add(Vis(a, "proj.garden", "Garden Beds", "Planters in front of the base", 'B', "BaseMarkerArt"));
        list.Add(Vis(a, "proj.generator", "Generator", "A lit lamp with a warm glow, and a warm boost inside", 'B', "BaseMarkerArt,MarkerGlow"));
        list.Add(Vis(a, "proj.turret", "Powered Turret", "A turret on a mount in the manor yard and on the roof, beside the facade piece on other bases", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.watchpost", "Watch Post", "A roofed post in the yard or on the roof with a guard silhouette and a lamp at night", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.radioroom", "Radio Room", "A radio desk with a blinking light in the workshop and a mast in the yard or on the roof", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.infirmary", "Infirmary", "A green cross sign at the base", 'B', "BaseMarkerArt"));
        list.Add(Vis(a, "proj.beacontower", "Beacon Tower", "A lit beacon mast in the manor yard or on the roof", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.sirenarray", "Siren Array", "A siren pole with horns in the manor yard or on the roof", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.beaconlink", "Beacon Power Link", "A cable lies on the ground of the yard or roof and crackles once the generator and the tower are built (it is not tied to the position of the mast)", 'B', "BasePropArt,BaseLayoutPlan,BasePropFx"));
        list.Add(Vis(a, "proj.kitchen", "Kitchen", "A stove with a pot that steams at the meals, in the first room", 'B', "BasePropArt,BaseLayoutPlan,BasePropFx"));
        list.Add(Vis(a, "proj.fuelstore", "Fuel Store", "Jerry cans and a drum in a store room", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.armory", "Armory", "A weapon rack in a store room", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.purifier", "Water Purifier", "A filter drum with a dripping tap", 'B', "BasePropArt,BaseLayoutPlan,BasePropFx"));
        list.Add(Vis(a, "proj.workbench", "Workbench and Advanced Workbench", "A bench with a vise, pegboard of tools and a lamp in the workshop", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.laboratory", "Laboratory", "A lab bench with flasks that bubble and a green light while research runs", 'B', "BasePropArt,BaseLayoutPlan,BasePropFx"));
        list.Add(Vis(a, "proj.heavyarmory", "Heavy Armory", "A steel locker and a padlocked crate in a store room", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.foundry", "Foundry", "A furnace with a glow and a chimney puff in the yard or on the roof, working in the day", 'B', "BasePropArt,BaseLayoutPlan,BasePropFx"));
        list.Add(Vis(a, "proj.handcar", "Handcar Line", "A handcar cradle with a short rail stands in a store room of the base, and a handcar waits on the rails beside every subway station once the line is built", 'B', "BasePropArt,ZoneView,TransportArt"));
        list.Add(Vis(a, "proj.vehiclebay", "Vehicle Bay", "A parked car with fuel cans stands in a store room of the base, the bay", 'B', "BasePropArt,BaseLayoutPlan,TransportArt"));
        list.Add(Vis(a, "proj.vehicleupgrade", "Vehicle Upgrade", "The parked car in the bay turns red with a bull bar and a stripe once the upgrade is built", 'B', "BasePropArt,GameWorld"));
        list.Add(Vis(a, "proj.boatyard", "Boatyard", "A boat on trestles stands in a store room of the base, and a boat is moored at the junctions of the large sewers once the boatyard is built", 'B', "BasePropArt,ZoneView,TransportArt"));
        list.Add(Vis(a, "proj.smokehouse", "Smokehouse", "A shed with a smoking chimney in the yard", 'B', "BasePropArt,BaseLayoutPlan,BasePropFx"));
        list.Add(Vis(a, "proj.lookout", "Lookout", "A raised lookout platform with a lamp in the yard or on the roof", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.greenhouse", "Greenhouse", "A glass frame with plants beside the beds", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.raincollector", "Rain Collector", "A barrel under a gutter that fills while it rains and empties at dawn", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.trainingyard", "Training Yard", "A target post and a rack of practice sticks in the yard", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.toolwall", "Tool Wall", "A pegboard of tools on the workshop wall", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.recoveryward", "Recovery Ward", "Two cots with blue blankets in the sick bay", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.repairrack", "Repair Rack", "A rack of weapons with a vise beside the bench", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.kennel", "Kennel", "A kennel house by the gate", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.bunkroom", "Bunk Room", "Bunk beds in the last room; sleepers show as lumps with a Z at night", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.watchtower", "Watchtower project", "A tall frame tower with a lamp in the yard or on the roof", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.rainnetwork", "Rain Barrel Network", "A row of linked barrels with pipes that fill in the rain", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.salvageyard", "Salvage Yard", "A scrap pile and a cart in the yard", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.sentrybell", "Sentry Bell", "A bell on a post that swings out while a raid is on", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.trapshed", "Trap Shed", "A bench with traps hanging on the wall board", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.hearthroom", "Hearth Room", "A fireplace with a flame light in the first room, banked by day", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.dressingstation", "Dressing Station", "A table of bandages with a red cloth and a basin in the sick bay", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.forge", "Forge", "A brick hearth with an anvil, glowing coals, smoke and sparks in the workday", 'B', "BasePropArt,BaseLayoutPlan,BasePropFx"));
        list.Add(Vis(a, "proj.loom", "Loom", "A frame loom with thread in the workshop", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.courierpost", "Courier Post", "Pigeonholes with letters on the workshop wall", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.apiary", "Apiary", "Hive boxes on stands in the yard", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.rootcellar", "Root Cellar", "A cellar hatch in the floor of the first room", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.whetstonebench", "Whetstone Bench", "A grinding wheel that throws sparks in the workday", 'B', "BasePropArt,BaseLayoutPlan,BasePropFx"));
        list.Add(Vis(a, "proj.armorrack", "Armor Rack", "A stand with a vest and helmet in a store room", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.apothecaryshelf", "Apothecary Shelf", "A shelf of bottles on the sick bay wall", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.trainingdummy", "Training Dummy", "A straw dummy on a post in the yard", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.lanternrack", "Lantern Rack", "A rack of lanterns that glow on the wall", 'A', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.floodlights", "Floodlights", "Two lamp poles by the fence that light the yard at night and go dark in an outage without a generator", 'A', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.marketstall", "Market Stall", "A striped awning stall with goods near the gate", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.restcots", "Rest Cots", "Two green cots in the last room", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.farmexpansion", "Farm Expansion", "A fenced field of rows with a scarecrow beside the beds", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.radionetwork", "Radio Network", "A second, wider mast with a dish and a blinking light, standing on the ground of the manor yard or on the roof of a building", 'B', "BasePropArt,BaseLayoutPlan,BasePropFx"));
        list.Add(Vis(a, "proj.garrison", "Garrison", "A tall banner by the gate whose gold rank stripes grow with the rank", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.dryingrack", "Drying Rack", "A rack of hung cloth and herbs", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.ciderpress", "Cider Press", "A screw press with a barrel and apples", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.saltbox", "Salt Box", "A salt chest with a pale rim", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.henhouse", "Hen House", "A coop with a hen in the yard", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.potatobed", "Potato Bed", "A dirt bed with rows that grow through the day", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.bakeoven", "Bake Oven", "A brick oven with a glow and a chimney puff in the morning", 'B', "BasePropArt,BaseLayoutPlan,BasePropFx"));
        list.Add(Vis(a, "proj.coldlarder", "Cold Larder", "A pale cool box with a frosty edge", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.feasttable", "Feast Table", "A long table that is laid with dishes and candles on a feast day", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.memorial", "Memorial", "A small stone with candles that burn on a funeral day", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.bunkcurtains", "Bunk Curtains", "Curtains hung on a rail over the bunks", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.tradeboard", "Trade Board", "A notice board with pinned cards on the first room wall", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.dogrun", "Dog Run", "A fenced run with a bowl by the gate", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.gatehouse", "Gatehouse", "A small hut with a lit window by the gate", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.quietroom", "Quiet Room", "A rug and a candle on the floor of the last room", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.pikerack", "Pike Rack", "A rack of pikes in a store room", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "proj.herbloft", "Herb Loft", "Bundles of herbs hung under the roof beam of the sick bay", 'B', "BasePropArt,BaseLayoutPlan"));
    }

    private static void BaseLifeEntries(List<MechanicVisual> list)
    {
        VisualArea a = VisualArea.Base;
        list.Add(Vis(a, "base.manor.gate", "Manor gate levels", "Closed, open and broken gate art per upgrade level, with gashes and splinters as its health falls", 'B', "ManorArt,ManorState"));
        list.Add(Vis(a, "base.manor.walls", "Manor walls", "Plain, spiked and barricaded wall segments", 'B', "ManorFences,ManorState"));
        list.Add(Vis(a, "base.manor.upgrades", "Manor yard upgrades", "Watchtower with a sentry, workshop, garden and lit braziers in the yard", 'B', "YardScenery,ManorState"));
        list.Add(Vis(a, "base.defenders", "Guards in a raid", "Up to six guards stand in line, swing or shoot and fall", 'A', "DefenderActor,DefenderPlan"));
        list.Add(Vis(a, "base.defender.effects", "Turret and fence in a raid", "Turret tracers and fence sparks along the frontage", 'A', "DefenderEffect"));
        list.Add(Vis(a, "base.dogs.guard", "Guard dogs at the gate", "Up to three dog figures at the base gate", 'A', "DogActor"));
        list.Add(Vis(a, "base.survivors.work", "Survivors at work indoors", "Figures in base rooms play the search clip and a work sound", 'A', "SurvivorActor,RoutinePlan"));
        list.Add(Vis(a, "base.brace", "Furniture brace", "A heavy piece slides over the door", 'B', "BracePlan,BraceGeometry"));
        list.Add(Vis(a, "base.barricade", "Barricade levels", "Grey boards, then an X, then an X with a cross board", 'B', "DoorFace,GateVisual"));
        list.Add(Vis(a, "base.door.states", "Door states", "Open, shut, broken with splinters, barricaded and braced", 'B', "DoorFace,DoorLeaf,CrossDoor,GateVisual"));
        list.Add(Vis(a, "base.outpost.flag", "Outpost claimed and manned", "A green flag when manned and a grey flag when not", 'B', "BaseMarkerArt"));
        list.Add(Vis(a, "base.outpost.lost", "Lost outpost", "A red cross on the door", 'B', "BaseMarkerArt"));
        list.Add(Vis(a, "base.station.lantern", "Station and junction lantern", "A lantern lit at night and always underground", 'B', "BaseMarkerArt,MarkerGlow"));
        list.Add(Vis(a, "base.outpost.linked", "Outpost linked to the network", "The flag is green when linked, amber with a dash when cut off, red with a cross when blocked and grey when empty", 'B', "BaseMarkerArt,BaseMarkerPlan,BaseStages"));
        list.Add(Vis(a, "base.outpost.keeper", "Outpost keeper", "A keeper figure stands by the flag of a manned outpost", 'B', "BaseMarkerArt,BaseMarkerPlan"));
        list.Add(Vis(a, "base.outpost.fortify", "Outpost fortification level", "The sandbags of a claimed station or junction outpost carry crossed planks at level 2 and a coil of wire on top at level 3 (building outposts keep their door barricade)", 'B', "BaseMarkerPlan,BaseMarkerArt,MarkerGround"));
        list.Add(Vis(a, "base.source.connected", "Connected source", "A lit green sign by the door of a source building once it is on the network, and a pennant when its group is complete", 'B', "BaseMarkerArt,BaseMarkerPlan"));
        list.Add(Vis(a, "base.source.group", "Group revealed or complete", "A column of light rises on the horizon when a group of sources is complete", 'C', "CuePop,CueKind,CueArt"));
        list.Add(Vis(a, "base.stash", "Base stash", "A crate and sack pile in the first room that grows with the stock", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "base.stash.spoil", "Spoilage and cold storage", "Flies buzz over the stash when perishable food is left out and the crates turn green for a pile of it; the cold larder shows frost, and warm with flies while the power is out and no generator runs it", 'B', "BaseStages,BasePropFx,ZoneView"));
        list.Add(Vis(a, "base.farm.growth", "Crop growth and harvest", "Beds show bare soil, sprouts, leaves and ripe crops through the day", 'B', "BasePropArt,BaseLayoutPlan,BaseStages"));
        list.Add(Vis(a, "base.farm.yield", "Farmers and harvest deposits", "The icon of each good rises from the stash as a harvest is deposited", 'C', "CuePop,CueKind"));
        list.Add(Vis(a, "base.cook", "Cooking and stoves", "A stove that steams while a cook works and the cook stands at it", 'B', "BasePropArt,BaseLayoutPlan,BaseStages"));
        list.Add(Vis(a, "base.craft.progress", "Crafting in progress", "Crafters swing a hammer and engineers a wrench at the bench in the workshop hours, with sparks at each blow", 'A', "BaseCrewRules,CrewActor,BasePropFx"));
        list.Add(Vis(a, "base.research", "Research and zombie powers", "Lab bench flasks bubble with a green light only while research runs", 'B', "BasePropArt,BaseLayoutPlan,BasePropFx"));
        list.Add(Miss(a, "base.repair", "Bench repair of weapons", 'A', 2, "Hammer clip and spark at the bench with the weapon sprite returning mended"));
        list.Add(Miss(a, "base.mods.fit", "Fitting a mod", 'A', 2, "Short work clip and a glint on the weapon"));
        list.Add(Vis(a, "base.survivors.sleep", "Survivors sleeping", "Bunks hold sleeping lumps with a Z by night, in step with the routine", 'B', "BasePropArt,BaseLayoutPlan,BaseStages"));
        list.Add(Vis(a, "base.survivors.eat", "Survivors eating", "At the noon and evening meals the long table is laid and the survivors sit at it with a bowl in hand", 'B', "BaseCrewRules,CrewActor,BaseStages"));
        list.Add(Vis(a, "base.survivors.roles", "Farm, craft, heal, engineer and cook roles", "Farmers bend over the beds with a hoe, crafters hammer, engineers swing a wrench, medics bend over the dressing table with a bandage and cooks stir with a ladle, each at their station", 'A', "BaseCrewRules,CrewActor,BaseDetailArt"));
        list.Add(Vis(a, "base.survivors.guard", "Guard role", "Guards carry a rifle, walk a short beat by the watch post by day and stand the watch there at night, in the yard or on the roof", 'A', "BaseCrewRules,CrewActor,GameWorld"));
        list.Add(Miss(a, "base.survivors.meals", "Missed meals", 'A', 3, "Hungry survivors slump and show an empty bowl; one that leaves walks out of the gate"));
        list.Add(Vis(a, "base.survivors.capacity", "Roster capacity", "A bedroll lies in the barracks for each person the base can hold beyond its bunks and cots, up to six", 'B', "BaseCrewRules,BaseLayoutPlan,BasePropArt"));
        list.Add(Vis(a, "base.garrison.rank", "Garrison rank", "Gold stripes on the garrison banner grow with the rank", 'B', "BasePropArt,BaseLayoutPlan,BaseStages"));
        list.Add(Part(a, "base.raid.telegraph", "Raid warning", "A horn, howl or siren sound for 20 seconds", 'A', 3, "Dust and torch glow at the street end, silhouettes at the screen edge and the guards turning", "SoundBank"));
        list.Add(Vis(a, "base.raid.horde", "Raid zombies", "The raid zombies spawn in the base street and the mix follows the raid type", 'A', "ZombieActor,RaidTypeRules"));
        list.Add(Miss(a, "base.raid.types", "Raid type look", 'A', 2, "A different glow or banner per type, such as green mist for spitters and red for a night raid"));
        list.Add(Miss(a, "base.raid.outcome", "Raid repelled or overrun", 'B', 3, "Smoke and a ransacked stash prop when overrun; a raised flag when repelled"));
        list.Add(Miss(a, "base.escalation", "Escalation tiers", 'B', 3, "Torn banner and soot on the base walls as escalation rises"));
        list.Add(Vis(a, "base.aftermath", "Aftermath raids", "Smoke builds on the horizon after the beacon is won and before an aftermath raid", 'C', "HorizonSmoke,AftermathRules"));
        list.Add(Vis(a, "base.day.feast", "Feast", "The long table is laid with dishes and candles on a feast day", 'B', "BasePropArt,BaseLayoutPlan,BaseDayLook"));
        list.Add(Vis(a, "base.day.funeral", "Funeral", "A grave stone with candles stands in the yard on a funeral day", 'B', "BasePropArt,BaseLayoutPlan,BaseDayLook"));
        list.Add(Vis(a, "base.day.wedding", "Wedding", "Bunting hangs on the first room wall on a wedding day", 'B', "BasePropArt,BaseLayoutPlan,BaseDayLook"));
        list.Add(Miss(a, "base.day.fight", "Scuffle", 'A', 3, "Two survivors trade the attack clip then separate"));
        list.Add(Vis(a, "base.day.inspection", "Inspection", "Two wardens stand at the gate with clipboards on an inspection day, for every player through the synced day kind", 'B', "WardenActor,BaseDayRules,WardenPatrolRules"));
        list.Add(Vis(a, "base.day.visitor", "Visitor at the gate", "A stranger party stands in the base street", 'B', "StrangerActor"));
        list.Add(Vis(a, "base.day.quiet", "Quiet day", "Quiet lanterns hang in the mess and laundry on the line outdoors on a quiet day, for every player through the synced day kind", 'C', "BaseLayoutPlan,BaseDayRules,BaseDayLook"));
        list.Add(Miss(a, "base.specialist.work", "Specialists at work", 'A', 3, "Scientist at the lab bench, engineer at the workshop, scout on the wall"));
        list.Add(Vis(a, "base.beacon.phases", "Beacon raid and win", "A column of light rises from the base beacon and pulses during the final raid, then stays steady after the win", 'B', "ZoneView,SocialArt"));
        list.Add(Vis(a, "base.ending", "Victory and epilogue", "A full screen epilogue, a journal replay, and after the win the lit beacon column and three victory pennants on the base front", 'B', "EndingScreen,ZoneView,SocialArt"));
    }

    private static void WorldEntries(List<MechanicVisual> list)
    {
        VisualArea a = VisualArea.World;
        list.Add(Vis(a, "world.streets", "Streets", "Facades, ground, props, signs and parallax skies per district", 'B', "ZoneView,FacadePainter"));
        list.Add(Vis(a, "world.interiors", "Interiors", "Rooms with seeded props, wall and floor looks and room sight", 'B', "InteriorArt,RoomSight"));
        list.Add(Vis(a, "world.districts", "District identity", "Skyline, ground, props and zombie outfits per district", 'B', "SkylineView,DistrictProfiles"));
        list.Add(Vis(a, "world.stairs", "Stairs and ladders", "Staircase and roof ladder visuals", 'B', "StairsVisual"));
        list.Add(Vis(a, "world.roofs", "Roofs", "Open air roofs with a parapet, units and camps", 'B', "RoofLayout"));
        list.Add(Vis(a, "world.gates", "Alleys, tunnels and gates", "Access gates with their own art per kind", 'B', "AccessGateVisual,GateVisual"));
        list.Add(Vis(a, "world.secret", "Secret rooms", "A bookcase, wall piece, rug or fixture over the hidden stash", 'B', "SecretRooms,ZoneView"));
        list.Add(Vis(a, "world.rubble", "Rubble", "A rubble heap prop that is cleared by holding E", 'B', "RubbleSite"));
        list.Add(Vis(a, "world.safehouse", "Safehouse", "A safe bed and decor in the safehouse room", 'B', "SafehouseDecor,SafehousePlan"));
        list.Add(Vis(a, "world.campfire", "Campfire", "A fire with light that heals and repels", 'B', "CampfireActor,CampfireArt"));
        list.Add(Vis(a, "world.encounters", "Street encounters", "A vignette with its own art per kind", 'B', "EncounterView,EncounterPaint"));
        list.Add(Vis(a, "world.places", "Special places", "A character and props in each place building", 'B', "SurvivorActor,NpcOutfits"));
        list.Add(Vis(a, "world.survivor.waiting", "Waiting survivor", "A figure that idles, turns toward the player, cowers and fights", 'A', "SurvivorActor"));
        list.Add(Vis(a, "world.stranger", "Strangers", "A lone survivor or party in the street", 'B', "StrangerActor"));
        list.Add(Vis(a, "world.trader", "Trader", "A trader figure at a stall", 'B', "TraderActor,TraderArt"));
        list.Add(Vis(a, "world.pets", "Pets", "A cosmetic pet trails the player or waits at the base", 'B', "PetActor,PetArt"));
        list.Add(Vis(a, "world.dogs", "Dogs and commands", "A dog figure with a mark over its head for stay, guard or fetch", 'A', "DogActor,DogMarker"));
        list.Add(Vis(a, "world.dog.sniff", "Dog finds a stash", "The dog sits and wags with a yellow mark", 'A', "DogSniff,DogActor"));
        list.Add(Vis(a, "world.snares", "Snares", "A set snare and a caught snare texture", 'B', "SnareNode,ForageArt"));
        list.Add(Vis(a, "world.forage.nodes", "Forage sites", "Ponds, bushes, herb patches and rain barrels as props", 'B', "ForageNode,ForageArt"));
        list.Add(Vis(a, "world.contracts.markers", "Contract markers", "A survey flag, a dropped bag or a sandbag nest at the job site", 'B', "ContractMarkers,ContractArt"));
        list.Add(Vis(a, "world.contracts.board", "Contract board", "A board prop at the base and some safehouses", 'B', "ContractBoardView"));
        list.Add(Vis(a, "world.elites", "Source guard elites", "An elite with aura waits inside the source building", 'A', "EliteMark"));
        list.Add(Vis(a, "world.source.landmark", "Landmark source buildings", "Landmark facades for the power plant, radio tower, hospital, armory and others", 'B', "FacadePainter"));
        list.Add(Vis(a, "world.compass", "Compass", "A needle at the top right toward the tracked location", 'A', "CompassView"));
        list.Add(Vis(a, "world.escort", "Escort", "The escorted survivor follows the player", 'A', "SurvivorActor"));
        list.Add(Part(a, "world.forage.depleted", "Forage depleted and regrown", "A pond, plant or barrel looks the same whatever was taken", 'B', 2, "Picked bare variant until it regrows and a rain barrel that fills with water", "ForageArt"));
        list.Add(Miss(a, "world.container.searched", "Searched containers", 'B', 2, "Drawers open or lids ajar and a dimmer sprite after a container is searched"));
        list.Add(Part(a, "world.container.locked", "Locked containers", "Only the lock icon on the action marker", 'B', 2, "A padlock sprite on locked containers that opens when picked", "ActionIconArt"));
        list.Add(Part(a, "world.safe", "Safes and keys", "A safe prop with only the lock icon", 'B', 2, "Safe door swings open after the key is used", "ActionIconArt"));
        list.Add(Vis(a, "world.loot.drops", "Dropped loot", "A bag pops out of a fallen hostile or elite and hops to the player who killed it", 'B', "WorldScene,WorldMarkArt"));
        list.Add(Vis(a, "world.cleared", "Building cleared", "A chalk cross beside the front door once every zombie that lived in the building is dead, synced to every machine", 'B', "ZoneView,WorldMarkArt,WorldMarkRules"));
        list.Add(Part(a, "world.safehouse.cache", "Safehouse supply cache", "A cache prop that refills every 20 minutes unseen", 'B', 2, "Full and empty variants of the cache crate", "SafehouseDecor"));
        list.Add(Vis(a, "world.route.ambush", "Route ambush", "Dust and a toppled lit lantern at the node during the warning and after the drum", 'A', "WorldScene,WorldMarkArt"));
        list.Add(Vis(a, "world.route.blocked", "Blocked path", "A pile of rubble and broken planks on the road at the outpost until a player clears it", 'B', "ZoneView,WorldMarkArt"));
        list.Add(Vis(a, "world.route.theft", "Route theft", "Empty crates and scattered boxes at the outpost after thieves empty the stash", 'B', "WorldScene,WorldMarkArt"));
        list.Add(Vis(a, "world.route.risk", "Route risk", "A post lantern by each linked outpost door, green for low, amber for medium and red for high risk", 'C', "ZoneView,WorldMarkArt,WorldMarkRules"));
        list.Add(Vis(a, "world.locations.track", "Tracked location", "The compass needle takes the color of the kind of location with a small sign under the dial (diamond, plus, house, person, flag, square, dot)", 'A', "CompassView"));
        list.Add(Vis(a, "world.infestation", "Infested buildings", "Claw scratches beside the door of buildings holding a few dead, heavy scratches, blood and a cracked window for a horde; hidden dead stay hidden by design", 'B', "ZoneView,WorldMarkArt,WorldMarkRules"));
        list.Add(Vis(a, "world.vehicles.fuel", "Vehicle fuel", "Exhaust puffs behind a moving vehicle that has fuel, and one last cough of puffs with a sigh when the tank runs dry", 'A', "GameWorld,FxKind"));
        list.Add(Vis(a, "world.hostile.camps", "Hostile camps hold sources", "A tent, a skull flag and a lit fire stand at the camp while it holds the district; the tent and flag fade when it is freed and only the cold fire stones stay", 'B', "ZoneView,SocialArt,FireLight"));
        list.Add(Vis(a, "world.hiding", "Hiding", "The screen edges darken while hidden and the marker shows hide or leave", 'A', "GameHud,FigureTellRules"));
        list.Add(Part(a, "world.secret.found", "Searched secret", "The stash is searched like a container", 'B', 1, "The hiding piece stays moved after the stash is found", "SecretRooms"));
    }

    private static void WeatherEntries(List<MechanicVisual> list)
    {
        VisualArea a = VisualArea.Weather;
        list.Add(Vis(a, "weather.daynight", "Time of day", "Sky phases, sun and moon, ambient tint and dark interiors at night", 'A', "LightRig,DayCycle,SkyView"));
        list.Add(Vis(a, "weather.moon", "Moon phase", "Full, gibbous, half or crescent moon from the sky seed", 'B', "GroundSky"));
        list.Add(Vis(a, "weather.rain", "Rain and storm", "Rain streaks, darker light, dark storm cloud lid and puddles", 'A', "RainOverlay,RainStyle,WeatherOverlay"));
        list.Add(Vis(a, "weather.lightning", "Lightning", "A bolt flash in the sky and thunder", 'A', "SkyBoltArt,SkyView"));
        list.Add(Vis(a, "weather.hail", "Hail", "Falling pellets in the rain overlay", 'A', "RainStyle"));
        list.Add(Vis(a, "weather.fog", "Fog", "Edge heavy drifting fog and a grey light", 'A', "WeatherOverlay,WeatherParticles"));
        list.Add(Vis(a, "weather.heat", "Heatwave", "Shimmer, heat wisps and warm light", 'A', "WeatherOverlay,WeatherParticles"));
        list.Add(Vis(a, "weather.cold", "Cold snap", "Pale wash, cold tint and falling snow", 'A', "WeatherOverlay,WeatherParticles"));
        list.Add(Vis(a, "weather.wind", "Windstorm", "Leaves and paper blowing", 'A', "WeatherParticles,WeatherArt"));
        list.Add(Vis(a, "weather.dust", "Dust storm", "Dust sprites and a dust devil", 'A', "WeatherParticles"));
        list.Add(Vis(a, "weather.smoke", "Smoke pall", "Falling ash", 'A', "WeatherParticles"));
        list.Add(Vis(a, "weather.blackout", "Blackout", "A darker light and only candles in the windows", 'A', "LightRig,FacadeGlow"));
        list.Add(Vis(a, "weather.windows", "Lit windows and lamps", "Night window lights and street lamp halos by lamp kind", 'A', "FacadeGlow,LampPlan"));
        list.Add(Vis(a, "weather.night.lift", "Night figure lift", "Figures get a faint cool rim at night", 'A', "FigureLift"));
        list.Add(Vis(a, "weather.power", "Power outage light", "Light a little darker and cooler", 'A', "LightRig"));
        list.Add(Part(a, "weather.moon.bright", "Bright moon", "A cool tint only", 'A', 1, "A larger full moon with a bright halo and sharper shadows", "LightRig"));
        list.Add(Vis(a, "weather.gameplay", "Weather effect on detection and noise", "Zombies at the edge of notice halt and sway with the shrunk range, and the street critters stay calm while a storm or a cold snap blows", 'C', "ZombieAlertRules,CritterRules"));
        list.Add(Vis(a, "weather.fire.rain", "Rain on fire", "Fires and burning patches burn about four tenths lower with a dimmer light and give off rising steam in a downpour", 'A', "FireLight,HazardPatch"));
        list.Add(Vis(a, "weather.power.fence", "Power outage fence", "Warning lamps burn on every post of a live fence with a blue spark along the wires now and then; in an outage the lamps go dark and the sparks stop", 'B', "FenceSpark,SocialArt"));
    }

    private static void EventsEntries(List<MechanicVisual> list)
    {
        VisualArea a = VisualArea.World;
        list.Add(Vis(a, "event.supplydrop", "Supply drop", "A supply crate with a swaying flare plume", 'B', "EventSiteView"));
        list.Add(Vis(a, "event.distress", "Distress signal", "A flare at a building door and extra zombies inside", 'B', "EventSiteView"));
        list.Add(Vis(a, "event.convoy", "Convoy wreck", "Three wreck props and locked cargo crates", 'B', "EventSiteView"));
        list.Add(Vis(a, "event.migration", "Migration", "A column of zombies marching", 'A', "ZombieActor"));
        list.Add(Vis(a, "event.airdrop", "Airdrop", "A crate with a flare after a plane sound", 'B', "EventSiteView"));
        list.Add(Vis(a, "event.dogpack", "Dog pack", "Two or three stray dogs in the street", 'B', "DogActor"));
        list.Add(Vis(a, "event.caravan", "Traders caravan", "A trader stall appears near the anchor", 'B', "TraderActor"));
        list.Add(Vis(a, "event.refugees", "Refugees", "Dropped duffel bags and suitcases along the street", 'B', "EventSiteView"));
        list.Add(Vis(a, "event.lightning.strike", "Lightning strike", "A bolt, sparks and a burning patch", 'A', "SkyBoltArt,PatchVisual"));
        list.Add(Vis(a, "event.looters", "Looter band", "A wreck, a crate and hostile survivors", 'B', "HostileActor,EventSiteView"));
        list.Add(Vis(a, "event.strangers", "Strangers", "A lone survivor or party standing in the street", 'B', "StrangerActor"));
        list.Add(Vis(a, "event.roadside", "Roadside stash", "A wreck and a dropped bag", 'B', "EventSiteView"));
        list.Add(Vis(a, "event.howler", "Howler call", "A howler zombie stands in the street", 'A', "ZombieActor"));
        list.Add(Vis(a, "event.carrion", "Carrion crows", "Crows circle over the dropped bag for two and a half minutes", 'B', "WorldScene"));
        list.Add(Vis(a, "event.wallcollapse", "Wall collapse", "A rubble heap in a dust cloud at the spot where the wall came down", 'B', "WorldScene,WorldMarkArt"));
        list.Add(Vis(a, "event.caralarm", "Car alarm", "A parked car that blinks its lamps twice a second and shudders while the alarm rings, with sound rings", 'B', "AlarmLamp,NoiseRing"));
        list.Add(Vis(a, "event.gunfire", "Gunfire afar", "A faint muzzle flicker at the screen edge toward far gunfire and a sound ring", 'B', "GameHud,NoiseRing"));
        list.Add(Vis(a, "event.bells", "Bells toll", "A church bell swings on a facade bracket at each toll with sound rings", 'B', "WorldScene,WorldSceneArt"));
        list.Add(Vis(a, "event.generator.hum", "Generator hum", "A shaking generator with exhaust puffs under a lit window", 'B', "WorldScene,WorldSceneArt"));
        list.Add(Vis(a, "event.cues.sixth", "Sixth wave cues", "Flare streak, train light along the skyline, shutter drop, glass shards, siren lamp, dog flock and pipe spray at the spot of each cue", 'B', "WorldScene,WorldSceneRules"));
        list.Add(Vis(a, "event.cues.seventh", "Seventh wave cues", "Hymn notes, whistle steam, cracker pops and smoke, scaffold dust, radio glow, dropped pack, roof dust and a rattling cart at the spot of each cue", 'B', "WorldScene,WorldSceneRules"));
        list.Add(Vis(a, "event.cues.ninth", "Ninth wave cues", "Buoy and bell swing, gate shake, fiddle notes, tower sway, chimney dust, pigeon flock, horn lamp, can sway and an owl on a roof at the spot of each cue", 'B', "WorldScene,WorldSceneRules"));
        list.Add(Vis(a, "event.cues.tenth", "Tenth wave cues", "A lit window with curling steam, rolling bottles, a clock face with sound rings, a manhole lid jumping on steam, a spinning weathervane, a cracking tarp, a barrel fire throwing sparks and a flickering street lamp with moths at the spot of each cue", 'C', "WorldScene,WorldSceneRules,WorldCues"));
        list.Add(Vis(a, "event.quiet", "Quiet director spells", "Street critters and birds go still and calm during a quiet spell", 'C', "CritterRules,AmbientLife"));
    }

    private static void EconomyEntries(List<MechanicVisual> list)
    {
        VisualArea a = VisualArea.Economy;
        list.Add(Vis(a, "econ.items", "Item icons", "Every item has a painted icon in the bag", 'B', "ItemIcons"));
        list.Add(Vis(a, "econ.supply.crate", "Supply crates", "Event crates open and give loot to the bag", 'B', "EventSiteView"));
        list.Add(Vis(a, "econ.trader.stall", "Trader stall", "A stall with the trader figure and their gear", 'B', "TraderArt,TraderActor"));
        list.Add(Part(a, "econ.barter", "Barter deals", "A dialogue panel list; items move between bags", 'B', 1, "The traded goods appear on the stall counter and a hand-off clip", "TradeMarket"));
        list.Add(Vis(a, "econ.price.wobble", "Daily price wobble", "A chalkboard by the stall shows an arrow up when the day's prices are dear and down when they are kind, with the same reading as the arrow over the stall", 'C', "TraderActor,SocialArt,SocialVisualRules"));
        list.Add(Vis(a, "econ.rep.prices", "Reputation price breaks", "The stall gains bunting, then a flower pot, then a banner as standing grows, and rank pennants hang above it", 'C', "TraderActor,SocialArt,SocialVisualRules"));
        list.Add(Part(a, "econ.contract.payout", "Contract payout", "Items appear in the bag", 'B', 1, "A small crate handed over at the board", "ContractBoardView"));
        list.Add(Miss(a, "econ.stash.deposit", "Depositing into the stash", 'B', 2, "A crate lid animation and an item arc into the stash prop"));
        list.Add(Miss(a, "econ.stash.loss", "Stash loss in raids and theft", 'B', 3, "Gaps on the stash shelves"));
        list.Add(Vis(a, "econ.upkeep", "Meal upkeep", "A plate with the eaten dish rises from the base table at each meal", 'C', "CuePop,CueKind"));
        list.Add(Miss(a, "econ.recipes", "Recipes by station tier", 'C', 3, "Recipes grouped by visible station props in the base"));
        list.Add(Vis(a, "econ.craft.savings", "Crafting saving materials", "A small spark pops over the crafter when a craft keeps a material", 'C', "CuePop,CueKind"));
        list.Add(Miss(a, "econ.food.raw", "Raw food and cooked dishes", 'A', 2, "A plain dish sprite versus a cooked one; raw sickness gives the green tint"));
        list.Add(Miss(a, "econ.fuel", "Fuel cans and rail oil", 'B', 2, "Cans at the fuel store and the vehicle"));
        list.Add(Vis(a, "econ.projectgoods", "Project goods (water, herbs, honey, eggs, cider)", "The good rises from the stash as a project deposits it", 'C', "CuePop,CueKind"));
        list.Add(Vis(a, "econ.bonus.stats", "Project bonuses (wear, healing, trap count, detection)", "The prop of a project pulses with a spark each time its bonus takes part in a use", 'C', "CuePop,CueKind"));
    }

    private static void SocialEntries(List<MechanicVisual> list)
    {
        VisualArea a = VisualArea.Social;
        list.Add(Vis(a, "social.bark", "Speech bubbles", "Survivors, enemies and traders say lines in a bubble", 'A', "SpeechBubble,OverheadStack"));
        list.Add(Vis(a, "social.dialogue", "Dialogue", "A conversation panel with portraits", 'A', "DialoguePanel,DialogueLayout"));
        list.Add(Vis(a, "social.party", "Party members", "Recruits follow as figures, fight and go down", 'A', "PartyActor"));
        list.Add(Vis(a, "social.radio.subtitles", "Harbor Watch broadcasts", "Subtitles in the lower third", 'A', "SubtitleBox"));
        list.Add(Vis(a, "social.crew", "Story crew figures", "Crew figures in the epilogue and story beats", 'A', "CrewActor"));
        list.Add(Vis(a, "social.pets", "Pet befriending", "A pet follows the player and a journal page lists it", 'B', "PetActor,PetTrail"));
        list.Add(Vis(a, "social.recruit", "Recruiting", "A recruit wears an armband in the colour of their role at work in the base and in the party; the building no longer holds them", 'B', "ActorSprite,CrewActor,PartyActor,SocialArt"));
        list.Add(Part(a, "social.party.command", "Party hold or follow", "The party stops or follows with no mark", 'A', 1, "A small hold marker over party members like the dog command marker", "PartyActor"));
        list.Add(Vis(a, "social.requests", "Survivor requests", "A paper bubble with the good asked for, or a sign for clearing, scouting or defending, floats over the survivor while a player is near and the goal is open", 'B', "CrewActor,SocialArt,SocialVisualRules"));
        list.Add(Vis(a, "social.bonds", "Friends and rivals", "Friends stand a gap apart facing each other and leaning in, rivals keep their distance facing away and leaning back", 'A', "CrewActor,SocialStanceRules"));
        list.Add(Vis(a, "social.temperament", "Temperaments", "Loners stand apart facing away from the others and sit to rest; early risers are at their bench before seven and night owls chat into the evening", 'A', "CrewActor,SocialStanceRules"));
        list.Add(Vis(a, "social.standing", "Standing and reputation", "A row of gold stars over the base door grows with the standing tier, and the trader stall is dressed by tier", 'B', "ZoneView,SocialArt,SocialVisualRules"));
        list.Add(Vis(a, "social.factions", "Faction ranks", "Strings of gold, blue and red pennants over the base door and above the trader stall, one pennant for each rank; Ashen camps fly the red skull flag", 'B', "ZoneView,TraderActor,SocialArt"));
        list.Add(Vis(a, "social.warden", "Warden rank effects", "Warden figures patrol the base street at high rank and hold a board on inspection days", 'C', "WardenActor,WardenPatrolRules"));
        list.Add(Vis(a, "social.contract.state", "Contract job state", "The site marker turns done or late as the job state changes", 'C', "ContractMarkers"));
        list.Add(Vis(a, "social.specialist.look", "Specialist identity", "A distinct accessory, outfit and pack per specialist, and a work prop beside them at the base: lab bench, tool box, fuse crate or map table", 'B', "CrewActor,SocialArt,FigureRenderer"));
        list.Add(Vis(a, "social.survivor.hostility", "Hostile standing and elite kills", "Hostile bands wear worn, patched gear as their camps are freed and their elites fall", 'C', "HostileArt,HostileActor"));
        list.Add(Part(a, "social.relationship.dogs", "Dog hunger and feeding", "Dogs eat unseen from the stash", 'A', 2, "A dog sits and eats at the base", "DogActor"));
    }

    private static void ProgressEntries(List<MechanicVisual> list)
    {
        VisualArea a = VisualArea.Progress;
        list.Add(Vis(a, "progress.beacon", "Beacon tower lit", "A lit beacon on the roof", 'B', "BaseMarkerArt,MarkerGlow"));
        list.Add(Vis(a, "progress.epilogue", "Ending", "A full screen epilogue", 'A', "EndingScreen"));
        list.Add(Vis(a, "progress.achievements", "Achievements", "A short gold glint and ring at the player when an achievement unlocks", 'A', "FigureTells"));
        list.Add(Miss(a, "progress.stats", "Stats", 'C', 1, "A tally of days and kills as chalk marks on the base wall"));
        list.Add(Miss(a, "progress.hints", "Hints", 'C', 1, "Hints stay in the journal by design; add only an unread dot"));
        list.Add(Miss(a, "progress.discovery", "Discovery of tabs", 'C', 1, "Menu tabs appear as found; no world change needed"));
        list.Add(Vis(a, "progress.days", "Day count and escalation", "Chalk tally groups, pasted and later torn posters, boards over windows and soot above them appear on building fronts as the days pass and the escalation tier rises", 'B', "ZoneView,SocialArt,SocialVisualRules"));
        list.Add(Miss(a, "progress.notes", "Notes read", 'C', 1, "A read note drops as paper litter in the bag only; leave as is"));
        list.Add(Vis(a, "progress.locations", "Locations discovery", "A ring spreads from the compass and a gold glint shows on the player when a location is found", 'A', "CompassView,FigureTells"));
        list.Add(Vis(a, "progress.research.powers", "Zombie powers", "A small colored dot per researched zombie power orbits the feet", 'A', "FigureTells"));
        list.Add(Vis(a, "progress.skills.xp", "Skill experience", "A tiny gold star glints over the figure on each gain of experience", 'C', "CuePop,CueKind"));
        list.Add(Vis(a, "progress.respawn", "Respawn point", "A warm ring glows at the bed or bedroll when the respawn is set and where the player gets up, with a short get-up clip", 'A', "FxKind,NoiseRing"));
    }
}
