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
    public static readonly int ExpectedMissingCeiling = 0;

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
        NewSystemsEntries(list);
        AuditTwoEntries(list);
        TwelfthEntries(list);
        NightLightEntries(list);
        MusicMenuEntries(list);
        BaseSixteenEntries(list);
        InteriorsSeventeenEntries(list);
        InterfaceSixteenEntries(list);
        LifeSixteenEntries(list);
        WorldFifteenthEntries(list);
        StorySeventeenEntries(list);
        VarietyEighteenEntries(list);
        OcclusionEntries(list);
        CarriedStateEntries(list);
        WornNumberEntries(list);
        AmountEntries(list);
        HeldNumberEntries(list);
        QuietNumberEntries(list);
        SurvivalEntries(list);
        WaterEntries(list);
        DepartureEntries(list);
        return list;
    }

    // Stays and fights that end in front of the player.
    private static void DepartureEntries(List<MechanicVisual> list)
    {
        list.Add(Vis(VisualArea.Social, "social.visit.leaving", "A visit that ends while watched", "The trader or a stranger whose time is up shoulders their things and walks off along the street; the trader's bare stall stands until nobody is looking, on every machine", 'A', "LeavingFigure,DepartureRules"));
        list.Add(Vis(VisualArea.Base, "base.raid.withdraw", "Raiders left when a raid ends", "Dead still standing when a raid, a lost last stand or the final victory ends are not taken from view: they turn and shamble off, and only the unseen ones are gone at once", 'C', "ZombieActor"));
        list.Add(Vis(VisualArea.Base, "base.outpost.repel", "An outpost keeper driving scouts off", "The keeper turns to the scouts with flashes and tracers from the rifle, and the scouts fall and lie by the door", 'A', "DefenderEffect,MarkerGround"));
    }

    // Drinking from the city: the pieces that hold water, how they empty and which of it is foul.
    private static void WaterEntries(List<MechanicVisual> list)
    {
        list.Add(Vis(VisualArea.World, "world.water.sources", "Water to walk up to", "Taps, hydrants and drinking fountains drip while they have water, a cooler's jug sinks with every cup, and the survivor drinks from cupped hands or holds a bottle under the stream", 'B', "WaterArt,WaterSpoutNode,BaseDetailArt"));
        list.Add(Vis(VisualArea.World, "world.water.dry", "A source drunk dry", "A rag is knotted on a drained tap or drinking fountain, a drained hydrant hangs its cap by the chain, an emptied jug is bare and the fountain jet stops", 'B', "WaterArt,AmbientLife"));
        list.Add(Vis(VisualArea.World, "world.water.foul", "Foul water", "Rusty pipes drip brown and leave a brown stain, standing water carries mats of weed with flies over it, and the drinker says what it tasted of", 'B', "WaterArt"));
        list.Add(Vis(VisualArea.World, "world.water.manor", "The manor fountain", "The fountain before the house stands weed grown with flies until the base has safe water, then sprays clear again with drops down its arcs and rings in the basin; it can be drunk from and fills bottles", 'B', "WaterArt,ZoneView"));
    }

    private static void QuietNumberEntries(List<MechanicVisual> list)
    {
        list.Add(Vis(VisualArea.Character, "char.armor.wear", "Worn armor close to breaking", "Gashes with pale padding and a torn strap run over the body piece and a crack splits the helmet once any worn piece is down to 30 percent, on every machine", 'A', "FigureKitRules,FigureRenderer"));
        list.Add(Vis(VisualArea.Social, "social.contract.reputation", "Reputation level", "A ribbon is pinned to the bottom rail of the job board for each level above the first, gold where the pay rose", 'B', "ContractBoardView,ContractArt"));
        list.Add(Vis(VisualArea.World, "world.lock.picksnap", "Lockpick snapping", "The two halves of the pick drop to the floor and lie a few seconds, on every machine", 'A', "SpentRounds,TellPulse"));
        list.Add(Vis(VisualArea.World, "world.haul.helper", "A second pair of hands at a handcart", "A player or party member walking behind a pushed cart and facing its way puts their arms to it", 'A', "PushArt,HaulRules"));
    }

    private static void HeldNumberEntries(List<MechanicVisual> list)
    {
        list.Add(Vis(VisualArea.Base, "base.specialist.scientist", "Scientist's care of medicine and food", "A rack of amber doses with written labels and a clipboard of dates stands in the base while a scientist is there (stronger medicine, shorter crash, slower spoilage)", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(VisualArea.Base, "base.specialist.engineer", "Engineer's cold box and upkeep", "A foil lined crate with a wired fan, a coil and frost stands in the base while an engineer is there (cold box without a generator, easier inspections)", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(VisualArea.Base, "base.specialist.demolitions", "Demolitions defense", "Taped charges, a reel of fuse and a plunger box are set out while a demolitions expert is there (defense, smaller raids, calmer crew)", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(VisualArea.Base, "base.specialist.scout", "Scout's routes", "A map on an easel with chalk arrows, pins and red thread stands while a scout is there (visitors, longer stays, regional goods)", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(VisualArea.Economy, "base.project.yield", "Output of the producing projects", "Jars, bottles, sacks and baskets of what a project makes wait beside it, up to three as the stock of that good grows (honey, cider, salt pork, chamomile, herbs, eggs, potatoes, flour, clean water)", 'B', "BaseStages,ZoneView"));
        list.Add(Vis(VisualArea.Social, "social.place.welcome", "Welcome gift waiting", "A parcel in brown paper and red string waits on a stool beside the keeper until it is taken", 'B', "PlaceRegard,PlaceStationArt"));
        list.Add(Vis(VisualArea.Social, "social.place.trust", "Trust of a keeper and friend deals", "A steaming mug waits on the stool from trust 2 and two for a friend, a basket holds the goods that trust opened, and a named weapon lies on red cloth for a friend until handed over", 'B', "PlaceRegard,PlaceStationArt"));
        list.Add(Vis(VisualArea.Social, "social.place.closed", "Service not open yet", "A patched cloth covers the work station until the day, standing or trust the service needs", 'B', "PlaceRegard,PlaceStationArt"));
    }

    private static void AmountEntries(List<MechanicVisual> list)
    {
        list.Add(Vis(VisualArea.Social, "social.request.deadline", "Request time left", "A survivor with an open request burns a candle that shortens as the time runs out, the same on every machine: beside them at the base or at their outpost, with the wanted thing and its crate, and in a lantern on the hip (a red cross rag under it for medicine) while they travel in a party", 'A', "CrewActor,RequestDisplay,CarriedCandle,AmountArt,AmountShowRules"));
        list.Add(Vis(VisualArea.Social, "social.request.sick", "Medicine requests", "The sick person lies on a floor pallet with a wet cloth and a basin beside the survivor who asks, at the base or at their outpost", 'B', "RequestDisplay,AmountArt"));
        list.Add(Vis(VisualArea.Base, "base.brace.strain", "Strain on a brace", "Furniture against a door jumps at each blow and cracks, splinters and sheds chips as the door loses health", 'A', "BraceStrain,AmountShowRules"));
        list.Add(Vis(VisualArea.Base, "base.research.progress", "Research progress", "A glass still before the lab bench fills with green brew a fifth at a time", 'B', "ResearchStill,AmountArt,AmountShowRules"));
        list.Add(Vis(VisualArea.Social, "social.contract.watch", "Watch job time held", "Sandbags pile up beside the nest a third at a time, with a lamp on the full stack", 'B', "AmountArt,AmountShowRules"));
        list.Add(Vis(VisualArea.Social, "social.contract.deadline", "Job time left with no site", "A candle for each such job burns down on a shelf beside the job board, and a walker being escorted carries one in a lantern", 'A', "ContractBoardView,CarriedCandle,AmountArt"));
        list.Add(Vis(VisualArea.Character, "combat.bedroll.rest", "Bedroll rest wait", "A bedroll lies rumpled, quilt kicked into a heap and pillow askew, until it can rest its owner again; every machine sees it", 'B', "TrapArt,TrapVisual"));
        list.Add(Vis(VisualArea.Social, "social.contract.tally", "Counting job progress", "A slate over the job board carries a chalk row of up to ten strokes for each counting job taken", 'B', "ContractBoardView,AmountArt,AmountShowRules"));
    }

    private static void CharacterEntries(List<MechanicVisual> list)
    {
        VisualArea a = VisualArea.Character;
        list.Add(Vis(a, "char.body", "Body and clothes", "Male or female figure with skin, hair, beard, hat, shirt, pants and pack", 'A', "FigureRenderer,SurvivorLook"));
        list.Add(Vis(a, "char.clips", "Animation clips", "Idle, walk, sprint, search, attack, hurt, die and rise frames", 'A', "FigureAnimator,AnimClip"));
        list.Add(Vis(a, "char.nameplate", "Co-op name plate", "Name plate over other players, dimmed when dead", 'A', "NameTagArt"));
        list.Add(Vis(a, "char.flashlight", "Flashlight", "A large round PointLight2D around the player while on; a tactical flashlight casts a wider one and shows clipped high on a strap", 'A', "PlayerActor,LightRig"));
        list.Add(Vis(a, "char.health", "Health", "Blood creeping in from the screen edges and a red tint below 25 percent", 'A', "GameHud"));
        list.Add(Vis(a, "char.health.figure", "Hurt people", "Players, party members, hostiles, survivors, traders and other people carry up to three blood marks as health falls and stoop when badly hurt, on every machine", 'A', "ActorSprite,WoundArt,NpcLink"));
        list.Add(Vis(a, "char.hurt", "Taking damage", "Hurt clip, blood burst and a red flash", 'A', "GameHud,FxKind"));
        list.Add(Vis(a, "char.death", "Death", "Body lies where it fell under a dark red screen", 'A', "PlayerActor,GameHud"));
        list.Add(Vis(a, "char.sprint", "Sprinting", "Sprint stride clip and a dust puff on concrete", 'A', "FigureAnimator,FxKind"));
        list.Add(Vis(a, "char.ride", "Riding", "Car, upgraded car, handcar or boat drawn under the figure", 'A', "TransportArt,RideKind"));
        list.Add(Vis(a, "char.armor.worn", "Worn helmet and vest", "Helmet and vest drawn on the figure and sent to other players", 'A', "FigureRenderer,FigureLook"));
        list.Add(Vis(a, "char.weapon.held", "Held weapon", "Weapon sprite by style in the hand with a lit slot border", 'A', "FigureWeaponArt,FigureWeapon"));
        list.Add(Vis(a, "char.ranged.pose", "Gun pose", "Aim and recoil clip with a gun look per weapon", 'A', "FigureAnimator,FigureWeaponArt"));
        list.Add(Vis(a, "char.reload", "Reloading", "Crouch reload animation", 'A', "FigureAnimator"));
        list.Add(Vis(a, "char.search.clip", "Searching", "Crouched search clip while holding E", 'A', "FigureAnimator"));
        list.Add(Vis(a, "char.stamina", "Stamina and winded", "Bent over with breath puffs while the sprint gate is closed", 'A', "FigureTells,FigureTellRules"));
        list.Add(Vis(a, "char.armor.look", "Distinct armor pieces", "Every helmet and body armor id has its own look on the figure, from bike helmet to riot gear", 'B', "ArmorRules,FigureRenderer,SurvivorLook"));
        list.Add(Vis(a, "char.weapon.remote", "Other players' weapons", "The held weapon style and the weapon code travel in the player snapshot and are drawn on remote players, look and all", 'A', "PlayerActor"));
        list.Add(Vis(a, "char.weapon.look", "Every weapon looks its own", "Each of the ninety odd weapon items has its own colours (taken from its item icon), length, thickness and extras such as tape, wire, a bandage, nails, brass, a scope, a suppressor, a long magazine or a sling painted into the in-hand sprite of its style; a weapon its style would draw as another object (a spear, a shield, a saw, a bow, cutters) is held in its own shape, and the eleven named weapons carry details of their own; hostile survivors show theirs too", 'A', "WeaponLook,WeaponLooks,FigureWeaponArt"));
        list.Add(Vis(a, "char.npc.idle", "Calm people do something", "People of places, strangers and traders wait in changing poses: sitting on the floor, leaning back, reading, hammering, stirring, writing, looking out, stretching or pacing a short beat, and sleep under a blanket at night at home on a cot or bedroll with a faint light, on the day clock every peer shares, and waiting survivors and the idle crew of a base take poses on their post; any talk, fight, zombie or player coming up ends the pose at once", 'A', "NpcIdle,NpcIdleRules,IdleArt,SurvivorActor,CrewActor"));
        list.Add(Vis(a, "char.hide.spot", "Hiding place occupied", "A door ajar, a propped lid, a lumpy blanket or a loose car door shows on a hiding place while someone is inside it; an empty one shows nothing", 'B', "ZoneView,SocialArt,SocialVisualRules"));
        list.Add(Vis(a, "char.flashlight.battery", "Flashlight battery", "The beam dims and flickers in the last 20 seconds of a battery (only dims with reduced flashing) and clicks off with a spark", 'A', "PlayerActor,FigureTellRules"));
        list.Add(Vis(a, "char.stealth.crouch", "Crouch stealth", "Crouch key (Ctrl) lowers and slows the figure, drops the flashlight, widens the shadow and cuts noise; the pose and weapon sync to other players", 'A', "PlayerActor,FigureTellRules,StealthRules"));
        list.Add(Vis(a, "char.stealth.dark", "Dark and light stealth", "A crouch on dark ground with no light on dims the figure and puts a shade under it with dark motes; a lit flashlight or fire removes it", 'A', "FigureTells,FigureTellRules"));
        list.Add(Vis(a, "char.skill.marks", "Skill perks", "From level 3, the first perk, a skill adds a thing to what the figure wears, a second at level 8 and a purple sash once a skill is at level 10", 'A', "FigureKitRules,FigureRenderer"));
        list.Add(Vis(a, "char.difficulty", "Difficulty", "Chosen in the start dialog and shown as a journal stats line; the dead are greyer and paler the harder it gets", 'A', "DifficultyRules,ZombieActor"));
    }

    private static void ConditionsEntries(List<MechanicVisual> list)
    {
        VisualArea a = VisualArea.Character;
        list.Add(Vis(a, "cond.bleed", "Bleeding", "A red patch soaks through the clothes, blood drips to spots at the feet and a red vignette beats once a second", 'A', "FigureTells,FigureTellRules,GameHud"));
        list.Add(Vis(a, "cond.sick", "Illness", "A green tinted, slumped figure that retches now and then, with a pale green screen edge wash", 'A', "FigureTells,FigureTellRules,ActorSprite"));
        list.Add(Vis(a, "cond.warm", "Warm", "A knitted muffler wound round the neck of the figure, a slightly warm tint and no cold breath while a warm drink or dish lasts", 'A', "FigureTells,FigureTellRules"));
        list.Add(Vis(a, "cond.clotted", "Clotted", "A bandage patch on the figure's side while the clot holds", 'A', "FigureTells,FigureTellRules"));
        list.Add(Vis(a, "cond.mending", "Mending", "The same bandage patch on the figure while a dressed wound mends and health comes back", 'A', "FigureTells,FigureTellRules"));
        list.Add(Vis(a, "cond.numb", "Numb", "A washed out grey figure and a grey screen edge", 'A', "FigureTells,FigureTellRules,GameHud"));
        list.Add(Vis(a, "cond.jittery", "Jittery", "A shaking figure with motion lines at the hands", 'A', "FigureTells,FigureTellRules,ActorSprite"));
        list.Add(Vis(a, "cond.drowsy", "Drowsy", "A slumped, bluish figure with Z puffs and a slow dark blink at the screen edge, with a slower stride", 'A', "FigureTells,FigureTellRules,GameHud"));
        list.Add(Vis(a, "cond.slow", "Crawler slow", "Dust drag lines at the feet and a half speed stride while a grip holds the player", 'A', "FigureTells,PlayerActor"));
        list.Add(Vis(a, "cond.poison", "Gas, acid and poison", "Green droplets rise off a poisoned figure on every machine (a flag in the player snapshot), the hazard puddle, and a screen flash that is weaker with a mask", 'A', "FigureTells,HazardPatch"));
        list.Add(Vis(a, "cond.cold", "Cold clothing", "Breath puffs in a cold snap and a shiver unless the worn clothes are warm or the winter coat of the bag is on", 'A', "FigureTells,FigureTellRules"));
        list.Add(Vis(a, "cond.hot", "Heat", "Sweat drops run down the face in a heatwave and the figure droops a little", 'A', "FigureTells,FigureTellRules"));
        list.Add(Vis(a, "cond.wet", "Rain gear and wet", "A darker bluish figure that streams drips into a puddle at its feet in rain without rain gear", 'A', "FigureTells,FigureTellRules"));
        list.Add(Vis(a, "cond.clothing.noise", "Noisy armor", "Small sparks rattle off the feet at each step of heavy plate", 'A', "FigureTells,FigureTellRules"));
    }

    private static void CombatEntries(List<MechanicVisual> list)
    {
        VisualArea a = VisualArea.Combat;
        list.Add(Vis(a, "combat.fire.sit", "Sitting by a fire", "The figure sits on a log facing the campfire, on every machine", 'A', "SeatArt,IdleArt"));
        list.Add(Vis(a, "combat.melee", "Melee swing", "Attack clip with blood or dust burst on a hit", 'A', "FigureAnimator,BurstEffect"));
        list.Add(Vis(a, "combat.shot", "Gunshot", "Tracer, muzzle flash and ejected casing", 'A', "ShotEffect"));
        list.Add(Vis(a, "combat.throw", "Thrown weapons", "The arm swings and a knife, axe, javelin, bolas, dart or net flies along the lane in its own shape; a flare, firecracker, bottle or smoke tin arcs the same way", 'A', "ThrownVisual,PlayerActor"));
        list.Add(Vis(a, "combat.reload", "Reloading", "The ammunition goes into the weapon in hand and an empty magazine, brass or hulls drop to the floor, on every machine", 'A', "SpentRounds,BaseDetailArt"));
        list.Add(Vis(a, "combat.player.hit", "A player hit", "Blood sprays from the figure as the blow lands", 'A', "BurstEffect"));
        list.Add(Vis(a, "combat.door.work", "Barricading, repairing and building", "The figure swings a hammer, or a crowbar to take boards off", 'A', "BaseDetailArt,PlayerActor"));
        list.Add(Vis(a, "combat.flare", "Flare", "A bright red light for 25 seconds; the dead standing in its glare throw a forearm across their eyes, for every player", 'A', "FlareLight,FigureTells,GadgetRules"));
        list.Add(Vis(a, "combat.firecracker", "Firecracker", "A thrown arc and a bang flash", 'A', "BangFlash"));
        list.Add(Vis(a, "combat.molotov", "Molotov and fire patch", "Burning ground patch with flame light", 'A', "PatchVisual,GroundPatch"));
        list.Add(Vis(a, "combat.trap.armed", "Traps placed", "Bear, spike, alarm, tripwire, caltrops, glass and fire trap sprites on the ground", 'B', "TrapVisual,TrapArt"));
        list.Add(Vis(a, "combat.trap.sprung", "Traps sprung", "A sprung texture per trap kind", 'B', "TrapVisual,TrapArt"));
        list.Add(Vis(a, "combat.trap.rattle", "Tripwire rattled", "The tin cans on the wire hop and swing when something crosses it, then hang slack with the cans on the ground and draw tight again while it cannot go off, on every machine", 'B', "TrapVisual,TrapArt"));
        list.Add(Vis(a, "combat.bedroll", "Bedroll", "A rolled out bedroll prop that zombies tear apart", 'B', "TrapArt"));
        list.Add(Vis(a, "combat.zombie.bleed", "Weapon bleed on zombies", "While a cut runs a red patch soaks through the clothes and blood drips from the zombie, with a burst every second, on every machine", 'A', "FigureTells,ZombieActor,FxKind"));
        list.Add(Vis(a, "combat.dog.bite", "Dog bite", "Dog figure bites and barks near zombies", 'A', "DogActor"));
        list.Add(Vis(a, "combat.party.down", "Party member down", "A downed member lies in a spreading pool, breathing hard, waving and calling for help; after a third of the wait binds the wound with a torn strip and breathes slower, and in the last third pushes up on an elbow and then a knee before standing up. The wait is the same on every machine", 'A', "PartyActor,DownedSigns,PartyRules"));
        list.Add(Vis(a, "combat.hostile", "Hostile survivors", "Dark jacket figures with maroon beanies and melee weapons", 'A', "HostileActor,HostileArt"));
        list.Add(Vis(a, "combat.stagger", "Weapon stagger", "A reeling wobble during a hurt state and a head snap back on the hit", 'A', "FigureTells,ZombieActor"));
        list.Add(Vis(a, "combat.root", "Rooting traps, bolas and nets", "Rope wraps the held zombie and it struggles", 'A', "FigureTells,ZombieActor"));
        list.Add(Vis(a, "combat.weapon.wear", "Weapon durability", "Chips and splinters fly off a worn weapon at each blow, more as it nears breaking, and a snap burst when it breaks", 'A', "FigureTells,FigureTellRules"));
        list.Add(Vis(a, "combat.armor.wear", "Armor wear", "Flakes fly off worn armor at each hit, more as it wears, and a snap burst when a piece breaks", 'A', "FigureTells,FigureTellRules"));
        list.Add(Vis(a, "combat.noise.gunshot", "Gunshot noise and attraction", "The shot is heard by the dead, which turn their heads to the spot; the shooter shows a muzzle flash", 'A', "ShotEffect,ZombieActor"));
        list.Add(Vis(a, "combat.noise.alarm", "Wind-up alarm and noise traps", "Blinking lamps over an alarm trap twice a second (steady when flashing is reduced) while the dead turn toward it", 'A', "AlarmLamp,ZombieActor"));
        list.Add(Vis(a, "combat.whistle", "Whistle", "The dead turn toward the blower", 'A', "ZombieActor,FigureTellRules"));
        list.Add(Vis(a, "combat.smoke", "Smoke bomb", "Zombies in the cloud lose track and sigh with a lowered head, a forearm thrown across their eyes while they stand in it", 'A', "FigureTells,ZombieActor"));
        list.Add(Vis(a, "combat.recovery", "Arrow and bolt recovery", "A hit arrow or bolt, a sling stone or the very knife, axe, javelin, dart, bolas or net thrown rests in the ground at the target, then lifts toward the shooter and fades if it is picked up, or breaks or topples and fades if it is lost", 'A', "StuckAmmo,FxKind"));
        list.Add(Vis(a, "combat.hazard.car", "Live car alarms", "A red lamp blinks on the dash of a parked car whose alarm is still live; running into it, striking it, shooting it or a blast beside it sets off hazard lamps, a wailing siren and the walk of the dead toward it, and a flat battery leaves it dark", 'A', "LiveCarNode"));
        list.Add(Vis(a, "combat.hazard.fuel", "Leaked fuel", "A rainbow filmed puddle and a tipped red can; a gunshot or open flame sends up a ball of fire, tall flames with smoke and embers, and a scorch stays; players, the dead, party members, raiders, survivors, other people, dogs tame or wild and pets in it wear flames, and the living jump clear", 'A', "FuelSpillNode,HazardArt"));
        list.Add(Vis(a, "combat.feral.pack", "Wild dog packs", "Thin muddy dogs of different builds with mange and scars lie, nose about and howl round their den, gallop and snap when they hunt, claw it out with zombies and lie dead in their blood", 'A', "FeralActor,FeralArt"));
        list.Add(Vis(a, "combat.feral.warning", "Wild dog warning", "Before a charge the dogs drop their heads, bare their teeth, raise their hackles, tremble and growl, and gunfire or flame sends them running with a yelp", 'A', "FeralActor,FeralArt"));
        list.Add(Vis(a, "combat.feral.food", "Food thrown to dogs", "A scrap of meat arcs from the hand to the road and the pack puts its heads down over it, chewing", 'A', "FeralBaitNode,FeralActor"));
        list.Add(Vis(a, "combat.feral.den", "Wild dog den", "A nest of torn blanket and gnawed bones with a dragged home backpack, which lies flat and open once searched", 'B', "FeralDenNode,FeralDenArt"));
        list.Add(Vis(a, "combat.hazard.glass", "Broken glass", "Glinting shards on the ground that crunch and scatter under a walker, quiet only under a crouched step", 'A', "GlassNode,HazardArt"));
        list.Add(Vis(a, "combat.trap.feral", "Wild dogs in traps", "A dog in a bear trap heaves with its fore paws in the sprung jaws; one that gets free of a trap hitches along on a bad leg and leaves drops of blood", 'A', "FeralActor,TrapVisual"));
        list.Add(Vis(a, "combat.hazard.floor", "Rotten floorboards", "A dark sagging patch of split boards in a room that creaks and splits under a walking step, then breaks into a black hole with joists and splinters; whoever goes through limps, and the dead are held by the legs with the broken boards before their shins; party members, dogs and pets walk round it", 'A', "IndoorHazardNode,IndoorHazardArt"));
        list.Add(Vis(a, "combat.hazard.ceiling", "Sagging ceilings", "A stained plaster belly hangs from the top of the back wall, drips and trickles dust over a ring of flakes; a loud noise makes it shake and pour, then it comes down as a heap of plaster and laths and leaves a ragged hole above", 'A', "IndoorHazardNode,IndoorHazardArt"));
        list.Add(Vis(a, "combat.caltrops", "Caltrops", "A scatter of spikes on the ground that shows blood stains once sprung, and a zombie held by them limps forward with red drops", 'A', "TrapArt,FigureTells"));
    }

    private static void ZombiesEntries(List<MechanicVisual> list)
    {
        VisualArea a = VisualArea.Combat;
        list.Add(Vis(a, "zombie.kinds", "Zombie kinds and outfits", "Every kind has its own body, builds, outfits and mutations", 'A', "FigureRenderer,ZombieOutfits"));
        list.Add(Vis(a, "zombie.wounds", "Zombie wounds", "Up to three blood marks as health falls", 'A', "WoundArt"));
        list.Add(Vis(a, "zombie.guardian", "Guardians and hunted targets", "The elite that guards a source and the marked target of a hunt contract wear old chain over the shoulder and round the waist that drags a padlock, on every machine", 'A', "FigureTells,ZombieActor"));
        list.Add(Vis(a, "zombie.corpse", "Corpses", "The body lies for five minutes then disappears; one that falls on another lies beside or across the floor from it", 'A', "ZombieActor,LyingRules"));
        list.Add(Vis(a, "zombie.campaign", "Hardier dead as the campaign advances", "The health and speed each new group adds show as gnarls of thickened hide growing out of the back and dark veins up the neck and body, one more per group, on every machine", 'A', "CampaignHideRules,HideGrowthArt"));
        list.Add(Vis(a, "zombie.riot", "Riot shield", "Sparks where light hits glance off", 'A', "FxKind"));
        list.Add(Vis(a, "zombie.hide", "Thick hide", "A light blow on a hive mother or revenant knocks off dull scraps instead of the sparks of steel and plate", 'A', "ZombieRules,BurstEffect"));
        list.Add(Vis(a, "zombie.scent", "Smell of blood", "A zombie that smells a badly hurt player raises its nose and snorts, on every machine", 'A', "ZombieBehaviorRules,FigureTells"));
        list.Add(Vis(a, "zombie.eyeshine", "Prowler night sight", "The eyes of a prowler catch the light at night, when it sees much farther", 'A', "ZombieActor,FigureTells"));
        list.Add(Vis(a, "hostile.leader", "Band leader", "A fur collar, a spiked shoulder plate and a red rag mark the leader, who is far tougher; when the leader falls a free band runs, one on a post sweats, stoops and slows, and burners and the chain gang flush, lean in, snort and come faster", 'A', "HostileArt,FigureRenderer,HostileActor,FigureTells"));
        list.Add(Vis(a, "feral.alpha", "Pack leader", "The leader of a dog pack carries a dark ragged mane; killing it sends the pack running", 'A', "FeralArt"));
        list.Add(Vis(a, "zombie.screamer", "Screamer", "A scare burst and a scream when it spots a player", 'A', "FxKind"));
        list.Add(Vis(a, "zombie.spitter", "Spitter acid", "A lobbed glob and a burning acid puddle", 'A', "HazardPatch"));
        list.Add(Vis(a, "zombie.bloater", "Bloater burst", "A green gas cloud on death", 'A', "HazardPatch"));
        list.Add(Vis(a, "zombie.burned", "Burned fire", "A fire patch with flame light on death", 'A', "HazardPatch,FireLight"));
        list.Add(Vis(a, "zombie.crawler", "Crawler", "Drags along the floor and lies in wait", 'A', "ZombieActor"));
        list.Add(Vis(a, "zombie.hive", "Hive mother", "Huge immobile nest figure that births zombies", 'A', "ZombieActor"));
        list.Add(Vis(a, "zombie.migration", "Migration", "A line of zombies marching down the street", 'A', "ZombieActor"));
        list.Add(Vis(a, "zombie.horde.warning", "Horde warning", "Screen shake and a flash with the roar chorus", 'A', "GameHud"));
        list.Add(Vis(a, "zombie.stalker", "Stalker", "A pair of pale eyes glints now and then where a stalker lies hidden in the dark, close to the player", 'A', "DarkEyes,ZombieActor"));
        list.Add(Vis(a, "zombie.grinder", "Grinder shock wave", "Dust bursts at the feet and a white flash when a grinder dies, with the boom and the shake", 'A', "FxKind,BurstEffect"));
        list.Add(Vis(a, "zombie.revenant", "Revenant regeneration", "A crippled revenant sags, lists and drips", 'A', "FigureTells,ZombieActor"));
        list.Add(Vis(a, "zombie.drowned", "Drowned and swimmers", "A pale blue figure that leaves a wake in the water while it swims fast, and green droplets on a poisoned player", 'A', "FigureTells,ZombieActor"));
        list.Add(Vis(a, "zombie.howler", "Howler", "The howler throws its head back and cries", 'A', "FigureTells,FigureTellRules"));
        list.Add(Vis(a, "zombie.alert", "Zombie noticing a player", "Head snap back, a small hop, red glowing eyes and kicked up dust when a zombie notices", 'A', "FigureTells,ZombieActor"));
        list.Add(Vis(a, "zombie.giveup", "Pursuit doubt and giving up", "Doubt keeps the head low and shows from the stage on every peer; giving up lowers the head with a grey sigh", 'A', "FigureTells,ZombieActor"));
        list.Add(Vis(a, "zombie.detect", "Detect range modifiers", "Zombies at the edge of notice halt and sway in three stages (idle, uneasy, noticing), shrunk by fog and storm, and the stage is synced to every player", 'C', "ZombieAlertRules,ZombieActor"));
        list.Add(Vis(a, "zombie.lure", "Lured zombies", "The lured zombie turns its head to the noise and pauses before it walks", 'A', "ZombieActor,FigureTellRules"));
        list.Add(Vis(a, "zombie.gas.protection", "Gas mask and hazmat", "A gas mask with round lenses and a canister and a yellow hazmat suit drawn on the figure and a weaker screen flash", 'A', "FigureRenderer,FigureTells"));
        list.Add(Vis(a, "boss.windup", "Telegraphed heavy blows", "A brute, mauler, grinder, sapper, warden, juggernaut, riot or soldier zombie, a hive mother and a revenant gather every blow through the figure: a raised fist, a hammer lifted behind the shoulder, a dropped shoulder or a reared up body for the first half of the swing, then a lunge, each with its own sound (lantern chain, heave, creaking plate)", 'C', "ZombieTellRules,FigureTells,ZombieActor"));
        list.Add(Vis(a, "boss.pitcher", "Pitcher", "A gaunt zombie with a sack of rubble keeps its distance, draws a brick back at the ear and lobs it in an arc with a shadow on the ground; the brick lands where the target stood and a player who moves away is not hurt", 'C', "ZombieTellRules,ThrownDebris,ZombieActor"));
        list.Add(Vis(a, "boss.bellringer", "Bellringer", "A robed zombie swings a brass hand bell on a cord while it rings, and the idle dead of the street turn and walk to the sound", 'C', "ZombieTellRules,FigureTells,ZombieActor"));
        list.Add(Vis(a, "boss.shroud", "Shroud", "A slow zombie wrapped in plastic sheeting that rustles as it walks and is dimmed to a faint shape at night", 'C', "ZombieTellRules,ZombieActor,FigureRenderer"));
        list.Add(Vis(a, "boss.gnawer", "Gnawer", "A zombie lies buried under a heap of rubble with a clawed hand out of it, scrapes now and then and bursts out with dust and falling stone when someone comes close", 'C', "RubbleMound,ZombieTellRules,ZombieActor"));
        list.Add(Vis(a, "boss.lairs", "Lairs of the big dead", "A juggernaut, grinder, mauler, revenant or hive mother stands guard in a lair on the road: a pen of chain posts on bloodied bare ground with a heap of bones, an iron cage with bent bars and a chain, or a crater of flesh with egg sacs; the guard stays near it, is placed only while a player is near and is spent when it dies", 'C', "LairPlan,StreetLairProps,StreetSetPieces"));
        list.Add(Vis(a, "boss.gnawer.sites", "Buried gnawer sites", "Gnawers lie under a heap of rubble beside the rubble of the Medical District, the Industrial Zone and the Waterfront, from the same places on every machine and run, put in place only while a player is near", 'C', "LairPlan,RubbleMound,ZombieActor"));
        list.Add(Vis(a, "boss.welder", "Welder", "A zombie in a welder's mask and leather apron with a gas bottle on its back and a blowtorch with a blue flame in its hand; the torch sputters as it comes and it burns through doors far faster than most", 'C', "ZombieTellRules,FigureRenderer,ZombieStats"));
        list.Add(Vis(a, "boss.angler", "Angler", "A gaunt zombie in waders and a yellow sou'wester with a creel on its back and a long boat hook: it draws the pole back with a swish and strikes from far beyond the reach of any other zombie", 'C', "ZombieTellRules,FigureRenderer,ZombieStats"));
        list.Add(Vis(a, "boss.orderly", "Orderly", "A zombie in a stained smock and a blue cap that drags an IV stand with a bag of drip beside it; the drip ticks as it goes and heals it when it is left alone, until a heavy blow cripples it", 'C', "ZombieTellRules,FigureRenderer,ZombieRules"));
        list.Add(Vis(a, "base.barricade.arms", "Arms through the planks", "While the dead hammer at a barricaded door, grey arms with open hands reach out between the boards, more of them as the blows go on, and withdraw when the blows stop; the boards crack, splinter and hang by their nails as the door loses health, the same on every machine; the back doors drawn as a patch of paving or room wall and the bars of the manor gate get the same arms (zombies never attack windows, so those stay unboarded)", 'B', "BarricadeArms,BarricadeArmRules,DoorState,GateVisual"));
        list.Add(Vis(a, "zombie.huddle.peers", "Huddle round a fire on every machine", "The dead that stand round a burning patch or a campfire show the huddle on a joined player's screen too, from the fires and campfires the host announced (HuddlePoints)", 'C', "GameWorld,ZombieTellRules,ZombieBehaviorRules"));
        list.Add(Vis(a, "boss.juggernaut.plate", "Juggernaut plate", "The juggernaut wears welded slabs on chest, head and forearm over the brute figure", 'C', "FigureRenderer,ZombieRoster"));
        list.Add(Vis(a, "zombie.idle", "Idle dead", "Zombies that nothing hunts sway from foot to foot, stand with a low head facing a wall, paw at it, kneel over a body on the ground or stand swaying round a fire, changing every few seconds on the shared day clock", 'C', "ZombieTellRules,ZombieActor"));
        list.Add(Vis(a, "zombie.death.style", "Ways of dying", "A zombie pitches forward, sags to its knees before it falls (always for the big ones, with a heavy thud) or is thrown back by the last blow", 'C', "ZombieTellRules,ActorSprite,ZombieActor"));
        list.Add(Vis(a, "zombie.burning", "Burning zombie", "A zombie standing in flames has fire licking up its body and smoke rising off it, and its body lies charred after it dies there, for every player", 'C', "FigureTells,ZombieActor,ZombieTellRules"));
        list.Add(Vis(a, "zombie.gait", "Crowd out of step", "Every zombie has its own start into the walking cycle and a slightly different pace, and the ones faster than a walking player use the sprint stride when they chase, so a horde never moves in lockstep", 'C', "ZombieTellRules,ActorSprite"));
        list.Add(Vis(a, "zombie.nest", "Hive nest", "A hive mother sits in a nest: a wet dark stain, swollen egg sacs heaped around her and veins over the ground that swell slowly with her", 'C', "NestDressing,ZombieActor"));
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
        list.Add(Vis(a, "proj.memorial", "Memorial", "A small stone with candles; on a funeral day a flower wreath hangs on it and a row of candles stands on the step", 'B', "BasePropArt,BaseLayoutPlan"));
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
        list.Add(Vis(a, "base.defenders", "Guards in a raid", "Up to six guards stand in line and fall; they raise a rifle for a far shot and put it away to strike with their own weapon, swinging it three different ways", 'A', "DefenderActor,DefenderPlan,SwingRules"));
        list.Add(Vis(a, "base.defender.effects", "Turret and fence in a raid", "Turret tracers and fence sparks along the frontage", 'A', "DefenderEffect"));
        list.Add(Vis(a, "base.dogs.guard", "Guard dogs at the gate", "Up to three dog figures at the base gate", 'A', "DogActor"));
        list.Add(Vis(a, "base.survivors.work", "Survivors at work indoors", "A hoe comes down, a hammer or wrench strikes, hands press a dressing, a ladle goes round a pot, a spoon goes to the mouth and a flask is held up to the eye, with the tool following the hand; a work sound plays now and then", 'A', "CrewActor,GestureArt,FigureAnimator,BaseCrewRules"));
        list.Add(Vis(a, "base.brace", "Furniture brace", "A heavy piece slides over the door", 'B', "BracePlan,BraceGeometry"));
        list.Add(Vis(a, "base.barricade", "Barricade levels", "Grey boards, then an X, then an X with a cross board", 'B', "DoorFace,GateVisual"));
        list.Add(Vis(a, "base.door.states", "Door states", "Open, shut, broken with splinters, barricaded and braced", 'B', "DoorFace,DoorLeaf,CrossDoor,GateVisual"));
        list.Add(Vis(a, "base.door.damage", "Bashed doors", "A door without boards splits, splinters and breaks a ragged hole as the dead beat it, before it gives way", 'B', "BarricadeArms,BarricadeArmRules,DoorFace,CrossDoor,GateVisual"));
        list.Add(Vis(a, "base.outpost.flag", "Outpost claimed and manned", "A green flag when manned and a grey flag when not", 'B', "BaseMarkerArt"));
        list.Add(Vis(a, "base.outpost.lost", "Lost outpost", "A red cross on the door", 'B', "BaseMarkerArt"));
        list.Add(Vis(a, "base.station.lantern", "Station and junction lantern", "A lantern lit at night and always underground", 'B', "BaseMarkerArt,MarkerGlow"));
        list.Add(Vis(a, "base.outpost.linked", "Outpost linked to the network", "The flag is green when linked, amber with a dash when cut off, red with a cross when blocked and grey when empty", 'B', "BaseMarkerArt,BaseMarkerPlan,BaseStages"));
        list.Add(Vis(a, "base.outpost.keeper", "Outpost keeper", "The keeper stands watch with a rifle by the flag of their outpost, in their own look, and can be talked to there; they are not also drawn among the crew of the base", 'B', "CrewActor,GameWorld,MarkerGround"));
        list.Add(Vis(a, "base.outpost.fortify", "Outpost fortification level", "The sandbags of a claimed station or junction outpost carry crossed planks at level 2 and a coil of wire on top at level 3 (building outposts keep their door barricade)", 'B', "BaseMarkerPlan,BaseMarkerArt,MarkerGround"));
        list.Add(Vis(a, "base.source.connected", "Connected source", "A lit green sign by the door of a source building once it is on the network, and a pennant when its group is complete", 'B', "BaseMarkerArt,BaseMarkerPlan"));
        list.Add(Vis(a, "base.stash", "Base stash", "A crate and sack pile in the first room that grows with the stock", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "base.stash.spoil", "Spoilage and cold storage", "Flies buzz over the stash when perishable food is left out and the crates turn green for a pile of it; the cold larder shows frost, and warm with flies while the power is out and no generator runs it", 'B', "BaseStages,BasePropFx,ZoneView"));
        list.Add(Vis(a, "base.farm.growth", "Crop growth and harvest", "Beds show bare soil, sprouts, leaves and ripe crops through the day", 'B', "BasePropArt,BaseLayoutPlan,BaseStages"));
        list.Add(Vis(a, "base.cook", "Cooking and stoves", "A stove that steams while a cook works and the cook stands at it", 'B', "BasePropArt,BaseLayoutPlan,BaseStages"));
        list.Add(Vis(a, "base.craft.progress", "Crafting in progress", "Crafters swing a hammer and engineers a wrench at the bench in the workshop hours, with sparks at each blow", 'A', "BaseCrewRules,CrewActor,BasePropFx"));
        list.Add(Vis(a, "base.research", "Research and zombie powers", "Lab bench flasks bubble with a green light while research runs, and a specimen jar stands on the shelf above the bench for each finished power", 'B', "BasePropArt,BaseStages,BaseLayoutPlan,BasePropFx"));
        list.Add(Vis(a, "base.research.serum", "Powers taken as serum", "Every player wears the researched powers on their own skin: a plaster on the cheek where the needle went, then dark veins on the jaw and, with most powers, up the face and on the hands, on every machine", 'A', "FigureKit,FigureKitRules,FigureRenderer"));
        list.Add(Vis(a, "base.rest", "Resting on a bed", "Resting on the manor bed, a safehouse bed or a bedroll bends the figure over it for a moment, on every machine", 'A', "PlayerActor"));
        list.Add(Vis(a, "base.repair", "Bench repair of weapons", "The crafter bends over the bench with a hammer or wrench in hand, sparks at the strike and the bench worker clip, until the weapon is mended", 'A', "PlayerActor,BasePropFx,BaseDetailArt"));
        list.Add(Vis(a, "base.mods.fit", "Fitting a mod", "The player works the bench with a wrench for the fit time, the Search clip and a spark per turn", 'A', "PlayerActor,BaseDetailArt"));
        list.Add(Vis(a, "base.survivors.sleep", "Survivors sleeping", "Bunks hold a sleeper under a blanket by night, an arm hanging over the side and boots beside the bed, in step with the routine", 'B', "BasePropArt,BaseLayoutPlan,BaseStages"));
        list.Add(Vis(a, "base.survivors.eat", "Survivors eating", "At the noon and evening meals the long table is laid and the survivors sit at it with a bowl in hand", 'B', "BaseCrewRules,CrewActor,BaseStages"));
        list.Add(Vis(a, "base.survivors.roles", "Farm, craft, heal, engineer and cook roles", "Farmers bend over the beds with a hoe, crafters hammer, engineers swing a wrench, medics bend over the dressing table with a bandage and cooks stir with a ladle, each at their station", 'A', "BaseCrewRules,CrewActor,BaseDetailArt"));
        list.Add(Vis(a, "base.survivors.guard", "Guard role", "Guards carry a rifle, walk a short beat by the watch post by day and stand the watch there at night, in the yard or on the roof", 'A', "BaseCrewRules,CrewActor,GameWorld"));
        list.Add(Vis(a, "base.survivors.meals", "Missed meals", "A survivor who missed meals slumps and holds out an empty bowl, their stomach growls and, when they leave the roster, they walk out of the gate", 'A', "CrewActor,BaseCrewRules,AilmentShow"));
        list.Add(Vis(a, "base.survivors.sick", "Sick from foul water", "A survivor or party member whose meal was lost to foul water turns green, doubles over the stomach and retches now and then, does no work and has a pail beside them at the base", 'A', "AilmentRules,AilmentShow,FigureTells"));
        list.Add(Vis(a, "base.survivors.hurt", "Wounded crew", "A badly wounded survivor or party member wears a bandage, cradles the arm while standing about and winces", 'A', "AilmentRules,AilmentShow,FigureTells"));
        list.Add(Vis(a, "base.survivors.capacity", "Roster capacity", "A bedroll lies in the barracks for each person the base can hold beyond its bunks and cots, up to six", 'B', "BaseCrewRules,BaseLayoutPlan,BasePropArt"));
        list.Add(Vis(a, "base.garrison.rank", "Garrison rank", "Gold stripes on the garrison banner grow with the rank", 'B', "BasePropArt,BaseLayoutPlan,BaseStages"));
        list.Add(Vis(a, "base.raid.telegraph", "Raid warning", "A horn, howl or siren sound for the warning, while small dark raiders with torches march along the skyline and a few torchbearers wait in the lane at the edge of the view on the side the raid comes from, and the guards face that side", 'A', "RaidLook,RaidHorizon,SoundBank,ZoneView,DefenderActor"));
        list.Add(Vis(a, "base.raid.horde", "Raid zombies", "The raid zombies spawn in the base street and the mix follows the raid type", 'A', "ZombieActor,RaidTypeRules"));
        list.Add(Vis(a, "base.raid.types", "Raid type look", "The torches and figures follow the type: orange walkers, low crawlers, shield bearers with a banner, lean runners from both ends, a tall caller with a ragged banner, green lanterns for spitters, red torches for the night raid and cold white lamps for the tunnel siege", 'A', "RaidLook,RaidHorizon,SocialArt"));
        list.Add(Vis(a, "base.raid.outcome", "Raid repelled or overrun", "A green flag waves from the base front for five minutes after a raid was held; after an overrun two columns of smoke rise from it, soot blackens the wall and the stash in the first room lies ransacked, the same on every machine through the synced raid stage", 'B', "RaidLook,RaidSmoke,WorldStatus,BasePropArt"));
        list.Add(Vis(a, "base.escalation", "Escalation tiers", "A banner hangs on the base front that frays and tears with each tier (a second one from tier 4) and soot smears darken the wall from tier 3, while other fronts show boards and soot", 'B', "RaidLook,SocialArt,ZoneView"));
        list.Add(Vis(a, "base.aftermath", "Aftermath raids", "Smoke builds on the horizon after the beacon is won and before an aftermath raid", 'C', "HorizonSmoke,AftermathRules"));
        list.Add(Vis(a, "base.day.feast", "Feast", "The long table is laid with dishes and candles on a feast day", 'B', "BasePropArt,BaseLayoutPlan,BaseDayLook"));
        list.Add(Vis(a, "base.day.funeral", "Funeral", "A grave stone with candles stands in the yard on a funeral day", 'B', "BasePropArt,BaseLayoutPlan,BaseDayLook"));
        list.Add(Vis(a, "base.day.wedding", "Wedding", "Bunting hangs on the first room wall on a wedding day", 'B', "BasePropArt,BaseLayoutPlan,BaseDayLook"));
        list.Add(Vis(a, "base.day.fight", "Scuffle", "Two rival survivors close in, trade the attack and hurt clips and part again", 'A', "CrewActor,ScuffleRules"));
        list.Add(Vis(a, "base.day.inspection", "Inspection", "Two wardens stand at the gate with clipboards on an inspection day, for every player through the synced day kind", 'B', "WardenActor,BaseDayRules,WardenPatrolRules"));
        list.Add(Vis(a, "base.day.visitor", "Visitor at the gate", "A stranger party stands in the base street", 'B', "StrangerActor"));
        list.Add(Vis(a, "base.day.quiet", "Quiet day", "Quiet lanterns hang in the mess and laundry on the line outdoors on a quiet day, for every player through the synced day kind", 'C', "BaseLayoutPlan,BaseDayRules,BaseDayLook"));
        list.Add(Vis(a, "base.specialist.work", "Specialists at work", "The scientist studies a flask at the lab bench, the engineer wrenches at the workshop and the scout watches from the wall with a rifle", 'A', "CrewActor,BaseCrewRules,BaseStages"));
        list.Add(Vis(a, "base.beacon.phases", "Beacon raid and win", "A column of light rises from the base beacon and pulses during the final raid, then stays steady after the win", 'B', "ZoneView,SocialArt"));
        list.Add(Vis(a, "base.ending", "Victory and epilogue", "A full screen epilogue, a journal replay, and after the win the lit beacon column and three victory pennants on the base front", 'B', "EndingScreen,ZoneView,SocialArt"));
    }

    private static void WorldEntries(List<MechanicVisual> list)
    {
        VisualArea a = VisualArea.World;
        list.Add(Vis(a, "world.streets", "Streets", "Facades, ground, props, signs and parallax skies per district", 'B', "ZoneView,FacadePainter"));
        list.Add(Vis(a, "world.interiors", "Interiors", "Rooms with seeded props, wall and floor looks and room sight", 'B', "InteriorArt,RoomSight"));
        list.Add(Vis(a, "world.districts", "District identity", "Skyline, ground, props and zombie outfits per district", 'B', "SkylineView,DistrictProfiles"));
        list.Add(Vis(a, "world.rooms.dressing", "Room dressing by building type", "Clinics, schools, offices, apartment halls, warehouses, churches and bars each get their own props (crutch rack, fax table, mailboxes, hymnal cart, shuffleboard table and more) from a layout stream of their own", 'B', "TenthDecor,InteriorGenerator,PropCatalog"));
        list.Add(Vis(a, "world.stairs", "Stairs and ladders", "Staircase and roof ladder visuals", 'B', "StairsVisual"));
        list.Add(Vis(a, "world.ladder.back", "Back ladders", "A caged steel ladder with a striped foot stands at the edge of the street behind a building, and its handrails hook over the back parapet of the roof", 'B', "RoofArt,ZoneView"));
        list.Add(Vis(a, "world.roofs", "Roofs", "Open air roofs with a parapet, units and camps", 'B', "RoofLayout"));
        list.Add(Vis(a, "world.gates", "Alleys, tunnels and gates", "Access gates with their own art per kind", 'B', "AccessGateVisual,GateVisual"));
        list.Add(Vis(a, "world.secret", "Secret rooms", "A bookcase, wall piece, rug or fixture over the hidden stash", 'B', "SecretRooms,ZoneView"));
        list.Add(Vis(a, "world.rubble", "Rubble", "A rubble heap prop that is cleared by holding E", 'B', "RubbleSite"));
        list.Add(Vis(a, "world.safehouse", "Safehouse", "A safe bed and decor in the safehouse room", 'B', "SafehouseDecor,SafehousePlan"));
        list.Add(Vis(a, "world.campfire", "Campfire", "A fire with light that heals and repels; it burns low over charred logs in its last minute and a half and ends as embers in ash, on every machine", 'B', "CampfireActor,CampfireArt,CampfireRules,FireLight"));
        list.Add(Vis(a, "world.campfire.cooking", "Campfire cooking", "Food hangs on a spit, lies in the ash or simmers in a pot over the flames, goes from raw to golden and steaming and then to black and smoking, and drops where the fire stood if it is left", 'B', "CampfireActor,CookArt,CookRules"));
        list.Add(Vis(a, "world.encounters", "Street encounters", "A vignette with its own art per kind", 'B', "EncounterView,EncounterPaint"));
        list.Add(Vis(a, "world.places", "Special places", "A character and props in each place building", 'B', "SurvivorActor,NpcOutfits"));
        list.Add(Vis(a, "world.survivor.waiting", "Waiting survivor", "A figure that idles, turns toward the player, cowers and fights", 'A', "SurvivorActor"));
        list.Add(Vis(a, "world.stranger", "Strangers", "A lone survivor or party in the street", 'B', "StrangerActor"));
        list.Add(Vis(a, "world.trader", "Trader", "A trader figure at a stall", 'B', "TraderActor,TraderArt"));
        list.Add(Vis(a, "world.pets", "Pets", "A cosmetic pet trails the player or waits at the base", 'B', "PetActor,PetArt"));
        list.Add(Vis(a, "world.dogs", "Dogs and commands", "A dog figure that barks toward zombies it sees and sits where its nose found something; its command shows in how it follows, waits or guards", 'A', "DogActor"));
        list.Add(Vis(a, "world.dog.builds", "Dogs of every build", "Each dog has an ear shape, tail, snout and body of its own from its id on top of its breed and coat, so strays and companions seldom look alike", 'A', "DogArt,DogPalette,DogRules"));
        list.Add(Vis(a, "world.dog.sniff", "Dog finds a stash", "The dog runs ahead to the unsearched spot, sits facing it and beats its tail twice as fast until the owner comes", 'A', "DogSniff,DogActor"));
        list.Add(Vis(a, "world.planters", "Planter boxes", "A plank crate of soil where it was set down, dark when damp and pale when dry, with a painted stake for the crop; mounds, shoots, leaves, flowers and ripe fruit as it grows, drooping and yellow when dry", 'A', "PlanterNode,PlanterArt"));
        list.Add(Vis(a, "world.planters.hands", "Hands at a planter box", "A tin can tipped over the box with drops falling, a packet of seed shaken over the soil and a basket under a ripe crop, for the player and for peers through the work byte", 'A', "PlanterNode,PlayerActor,BaseDetailArt"));
        list.Add(Vis(a, "world.planters.knocked", "Kicked over planter box", "One of the dead on a chase goes through a box: it hops over onto its side with clods flying, the soil spilled out, the plants flattened in it and the stake down, until it is stood up or picked up", 'A', "PlanterNode,PlanterArt"));
        list.Add(Vis(a, "world.haul.cart", "Handcarts", "A spoked handcart stands in each street; whoever takes the handles leans into it with both arms out, the cart rolls ahead of them with its wheel turning and swings round when they turn, and each load is roped onto its bed on every machine", 'A', "CartNode,HaulArt,PushArt"));
        list.Add(Vis(a, "world.haul.salvage", "Salvage piles", "Pallets heaped with lumber, bricks, scrap, tins, a medical chest or machine parts lie on the pavement; a taken one leaves a bare pallet with straw and a snapped band until goods gather there again", 'A', "PileNode,HaulArt"));
        list.Add(Vis(a, "world.signal.flare", "Signal pistol", "The figure holds the orange pistol up over its head and a red flare climbs on a trail of smoke, hangs under a small canopy, lights the street red and sinks until spent, on every machine in the zone; the plane then comes and drops a crate", 'A', "SkyFlare,SignalArt,PlayerActor,BaseDetailArt"));
        list.Add(Vis(a, "world.snares", "Snares", "A set snare and a caught snare texture", 'B', "SnareNode,ForageArt"));
        list.Add(Vis(a, "world.forage.nodes", "Forage sites", "Ponds, bushes, herb patches and rain barrels as props", 'B', "ForageNode,ForageArt"));
        list.Add(Vis(a, "world.contracts.markers", "Contract markers", "Each kind of job has its own thing at its site (a flag, a spyglass, a beat post, a canvass board, a pot, a stool, candles, a crate seat, a dug slab, a roped tarp, pantry jars, a dropped bag or a sandbag nest); a long watch shows its progress and the thing steps aside from a tree that would hide it", 'B', "ContractMarkers,ContractArt,ContractSiteArt"));
        list.Add(Vis(a, "world.contracts.board", "Contract board", "A board prop at the base and some safehouses with a paper slip hanging from a peg for each job still open, so a taken job leaves a bare peg", 'B', "ContractBoardView,ContractArt"));
        list.Add(Vis(a, "world.source.landmark", "Landmark source buildings", "Landmark facades for the power plant, radio tower, hospital, armory and others", 'B', "FacadePainter"));
        list.Add(Vis(a, "world.compass", "Compass", "A needle at the top right toward the tracked location", 'A', "CompassView"));
        list.Add(Vis(a, "world.escort", "Escort", "The escorted survivor follows the player", 'A', "SurvivorActor"));
        list.Add(Vis(a, "world.forage.depleted", "Forage depleted and regrown", "A picked bush, herb patch or log shows bare until it regrows a day later, shows new green growth over the last share of the wait, and the rain barrel shows its water in the mouth and four gauge pips", 'B', "ForageNode,ForageArt,ForageLook"));
        list.Add(Vis(a, "world.container.searched", "Searched containers", "A searched piece of furniture or street prop has its door ajar, a drawer out, a lid propped, shelf gaps or a smashed front, and is a little dimmer; read from the synced searched set", 'B', "ContainerStateArt,ContainerLooks,ZoneView"));
        list.Add(Vis(a, "world.container.locked", "Locked containers", "A brass padlock on the container that hangs open on its hasp once picked", 'B', "ContainerStateArt,ContainerLooks,ZoneView"));
        list.Add(Vis(a, "world.safe", "Safes and keys", "The safe door swings wide with a brass dial after the key is used", 'B', "ContainerStateArt,ContainerLooks"));
        list.Add(Vis(a, "world.loot.drops", "Dropped loot", "A bag pops out of a fallen hostile or elite and hops to the player who killed it", 'B', "WorldScene,WorldMarkArt"));
        list.Add(Vis(a, "world.loot.spill", "Loot left on the ground", "What a full bag cannot take, and what a player drops, lies at their feet as a painted sack of tins, an ammunition box, a tool roll, a linen bag or a mixed knapsack, on every machine, until it is picked up", 'B', "SpillArt,SpillState,ZoneView"));
        list.Add(Vis(a, "world.cleared", "Building cleared", "A chalk cross beside the front door once every zombie that lived in the building is dead, synced to every machine", 'B', "ZoneView,WorldMarkArt,WorldMarkRules"));
        list.Add(Vis(a, "world.safehouse.cache", "Safehouse supply cache", "The cache crate shows supplies in its lid when full and a bare dark inside with the lid propped when emptied, until it refills", 'B', "ContainerStateArt,SafehouseDecor,ZoneView"));
        list.Add(Vis(a, "world.route.ambush", "Route ambush", "Dust and a toppled lit lantern at the node during the warning and after the drum", 'A', "WorldScene,WorldMarkArt"));
        list.Add(Vis(a, "world.route.blocked", "Blocked path", "A pile of rubble and broken planks on the road at the outpost until a player clears it", 'B', "ZoneView,WorldMarkArt"));
        list.Add(Vis(a, "world.route.theft", "Route theft", "Empty crates and scattered boxes on the pavement beside the outpost after thieves empty the stash", 'B', "WorldScene,WorldMarkArt,RoutePlan"));
        list.Add(Vis(a, "world.route.risk", "Route risk", "A post lantern by each linked outpost door, green for low, amber for medium and red for high risk", 'C', "ZoneView,WorldMarkArt,WorldMarkRules"));
        list.Add(Vis(a, "world.quiet.notice", "Quieter note", "After a long hide the same small framed note says the zombies sound quieter and later that it is very quiet, with a skull icon and no chime; the crowd itself walks out of view and is removed, with nothing added to the world", 'A', "HudNoteView"));
        list.Add(Vis(a, "world.horde.notice", "Horde footsteps notes", "The small framed corner note with a skull says there are many footsteps in the distance when a horde is coming, and that they are gone when it is over", 'A', "HudNoteView"));
        list.Add(Vis(a, "world.locations.notice", "New location note", "A small framed note under the toolbar at the top left names a newly learned location with its kind icon for about four seconds, with no sound; nothing appears in the world", 'A', "HudNoteView"));
        list.Add(Vis(a, "world.locations.track", "Tracked location", "The compass needle takes the color of the kind of location with a small sign under the dial (diamond, plus, house, person, flag, square, dot)", 'A', "CompassView"));
        list.Add(Vis(a, "world.infestation", "Infested buildings", "Claw scratches beside the door of buildings holding a few dead, heavy scratches, blood and a cracked window for a horde; hidden dead stay hidden by design", 'B', "ZoneView,WorldMarkArt,WorldMarkRules"));
        list.Add(Vis(a, "world.vehicles.fuel", "Vehicle fuel", "A dial behind the windshield falls with the tank, a red jerry can rides on the rear deck while a spare is carried, a nearly dry engine coughs dark puffs and shudders, and one last cough comes when it runs out. Other machines read the same tank off the wire, so a dry driver is on foot there too", 'A', "GameWorld,FxKind,FuelGauge,FuelGaugeArt,RideMount"));
        list.Add(Vis(a, "world.hostile.camps", "Hostile camps hold sources", "A tent, a skull flag and a lit fire stand at the camp while it holds the district; the tent and flag fade when it is freed and only the cold fire stones stay", 'B', "ZoneView,SocialArt,FireLight"));
        list.Add(Vis(a, "world.hiding", "Hiding", "The screen edges darken while hidden and the marker shows hide or leave", 'A', "GameHud,FigureTellRules"));
        list.Add(Vis(a, "world.secret.found", "Searched secret", "The hiding piece stays slid aside with a dark gap where it stood once the stash is found", 'B', "SecretMoves,ContainerStateArt,ZoneView"));
    }

    private static void WeatherEntries(List<MechanicVisual> list)
    {
        VisualArea a = VisualArea.Weather;
        list.Add(Vis(a, "weather.daynight", "Time of day", "Sky phases, sun and moon, ambient tint and dark interiors at night; every night hour has its own mood (a purple blue dusk glow along the horizon until about 21, deep blue black at midnight, a grey blue glow before dawn) and a bright moon makes the night a little brighter and bluer while a new moon is darker", 'A', "LightRig,DayCycle,SkyView"));
        list.Add(Vis(a, "weather.sky.passing", "Things that cross the sky", "Geese, a helicopter with its searchlight, a patched balloon, a loose kite, a jet trail, bats, shooting stars, a survivor rocket, paper lanterns, a starling murmuration, a dyed smoke signal, a parachute crate, a far searchlight, dry lightning, a weather balloon and circling vultures pass behind the rooftops by day and hour, and fireflies gather about the greenery at dusk, each the same for every player in a street", 'A', "SkyHappenings,SkyHappeningArt,SkyHappeningView,SkyView,FireflyView"));
        list.Add(Vis(a, "weather.moon", "Moon phase", "A moon sprite in the night sky walks through new, crescent, half, gibbous and full over a 30 day month by the day number, then back", 'B', "GroundSky,SkyView,LightRig"));
        list.Add(Vis(a, "weather.sound", "Weather sounds", "Each weather has its own wind and rain loop shaping and its own accent sounds (cicadas, hail on tin, creaking ice, blowing dust, a foghorn), and steps crunch in snow and splash on wet ground", 'A', "AccentPlan,AmbiencePlan,SoundBank"));
        list.Add(Vis(a, "combat.bloodstain", "Blood droplets and stains", "Blood from a hit falls as physical droplets and lies as small flat stains under the figures that dry brown, fade after about 50 seconds and are capped at 36 bursts", 'A', "BurstEffect,BloodStainRules"));
        list.Add(Vis(a, "combat.hitsound", "Blow sounds by weapon", "A blade slices, a pipe or pan rings, a bat thuds and a fist knocks on a landed blow", 'A', "HitSoundRules,SoundBank"));
        list.Add(Vis(a, "weather.rain", "Rain and storm", "Rain streaks, darker light, dark storm cloud lid, and larger darker puddles with a pale rim that grow with the wetness of the ground and dry away slowly after the rain, and figures, props and facades go darker and cooler while wet", 'A', "RainOverlay,RainStyle,WeatherOverlay,WeatherRules,FigureLift"));
        list.Add(Vis(a, "weather.lightning", "Lightning", "A bolt flash in the sky and thunder", 'A', "SkyBoltArt,SkyView"));
        list.Add(Vis(a, "weather.hail", "Hail", "Falling pellets in the rain overlay", 'A', "RainStyle"));
        list.Add(Vis(a, "weather.fog", "Fog", "Edge heavy drifting fog and a grey light, thickest on the Waterfront and thinnest between the Downtown towers", 'A', "WeatherOverlay,WeatherParticles,WeatherRules"));
        list.Add(Vis(a, "weather.heat", "Heatwave", "Shimmer, heat wisps and warm light", 'A', "WeatherOverlay,WeatherParticles"));
        list.Add(Vis(a, "weather.cold", "Cold snap", "Pale wash, cold tint, falling snow, white drifts on the roofs and snow prints under the feet with a pale rim of pushed up snow, and the breath of the player shows as a few tiny grains in front of the mouth outdoors", 'A', "WeatherOverlay,WeatherParticles,WeatherRules,FootprintTrail,BurstEffect"));
        list.Add(Vis(a, "weather.treesway", "Wind in the trees", "Trees and bushes of a street lean a few degrees and back in a strong wind (a windstorm, dust storm or thunderstorm) and stand still in calm air", 'A', "WeatherRules,ZoneView,AmbientLife"));
        list.Add(Vis(a, "weather.wind", "Windstorm", "Leaves and paper blowing, and flags, bunting, banners, washing lines and hanging signs that move three times as fast", 'A', "WeatherParticles,WeatherArt,WeatherRules"));
        list.Add(Vis(a, "weather.dust", "Dust storm", "Dust sprites and a dust devil", 'A', "WeatherParticles"));
        list.Add(Vis(a, "weather.smoke", "Smoke pall", "Grey ash flakes drift down through the air over the street", 'A', "WeatherParticles"));
        list.Add(Vis(a, "weather.blackout", "Blackout", "A darker light and only candles in the windows", 'A', "LightRig,FacadeGlow"));
        list.Add(Vis(a, "weather.windows", "Lit windows and lamps", "Night window lights, and street lamp halos with warm pools on the pavement by lamp kind and district", 'A', "FacadeGlow,LampPlan,NightLights"));
        list.Add(Vis(a, "weather.night.lift", "Night figure lift", "Figures get a faint cool rim at night", 'A', "FigureLift"));
        list.Add(Vis(a, "weather.power", "Power outage light", "Light a little darker and cooler", 'A', "LightRig"));
        list.Add(Vis(a, "weather.moon.bright", "Bright moon", "A large full moon hangs behind the skyline and the open street washes silver blue with its light during a bright moon night", 'A', "SkyMoonArt,SkyView,LightRig,DayCycle"));
        list.Add(Vis(a, "weather.gameplay", "Weather effect on detection and noise", "Zombies at the edge of notice halt and sway with the shrunk range, and the street critters stay calm while a storm or a cold snap blows", 'C', "ZombieAlertRules,CritterRules"));
        list.Add(Vis(a, "weather.fire.rain", "Rain on fire", "Fires and burning patches burn about four tenths lower with a dimmer light and give off rising steam in a downpour", 'A', "FireLight,HazardPatch"));
        list.Add(Vis(a, "weather.power.fence", "Power outage fence", "Warning lamps burn on every post of a live fence with a blue spark along the wires now and then; in an outage the lamps go dark and the sparks stop", 'B', "FenceSpark,SocialArt"));
    }

    private static void EventsEntries(List<MechanicVisual> list)
    {
        VisualArea a = VisualArea.World;
        list.Add(Vis(a, "event.supplydrop", "Supply drop", "A supply crate with a swaying flare plume; once emptied the lid lies off, straw spills out and the flare is gone", 'B', "EventSiteView,ContainerStateArt"));
        list.Add(Vis(a, "event.distress", "Distress signal", "A flare at a building door and extra zombies inside; the flare goes out once the marked cache is searched", 'B', "EventSiteView,GameWorld"));
        list.Add(Vis(a, "event.convoy", "Convoy wreck", "Three wreck props and locked cargo crates", 'B', "EventSiteView"));
        list.Add(Vis(a, "event.migration", "Migration", "A column of zombies marching", 'A', "ZombieActor"));
        list.Add(Vis(a, "event.airdrop", "Airdrop", "A supply plane crosses the sky, the crate swings down under a striped parachute over a growing shadow, lands in a puff of dust with the chute lying slack beside it and lights a flare; once emptied it stands open without the flare", 'B', "EventSiteView,DropVisual,SignalArt,ContainerStateArt"));
        list.Add(Vis(a, "event.dogpack", "Dog pack", "Two or three stray dogs in the street", 'B', "DogActor"));
        list.Add(Vis(a, "event.caravan", "Traders caravan", "A trader stall appears near the anchor", 'B', "TraderActor"));
        list.Add(Vis(a, "event.refugees", "Refugees", "Dropped duffel bags and suitcases along the street, left open once searched", 'B', "EventSiteView,ContainerStateArt"));
        list.Add(Vis(a, "event.lightning.strike", "Lightning strike", "A bolt, sparks and a burning patch", 'A', "SkyBoltArt,PatchVisual"));
        list.Add(Vis(a, "event.looters", "Looter band", "A wreck, a crate and hostile survivors", 'B', "HostileActor,EventSiteView"));
        list.Add(Vis(a, "event.strangers", "Strangers", "A lone survivor or party standing in the street", 'B', "StrangerActor"));
        list.Add(Vis(a, "event.roadside", "Roadside stash", "A wreck and a dropped bag", 'B', "EventSiteView"));
        list.Add(Vis(a, "event.howler", "Howler call", "A howler zombie stands in the street", 'A', "ZombieActor"));
        list.Add(Vis(a, "event.carrion", "Carrion crows", "Crows circle over the dropped bag for two and a half minutes", 'B', "WorldScene"));
        list.Add(Vis(a, "event.wallcollapse", "Wall collapse", "A rubble heap in a dust cloud at the spot where the wall came down", 'B', "WorldScene,WorldMarkArt"));
        list.Add(Vis(a, "event.caralarm", "Car alarm", "A parked car goes off: its hazard lamps blink twice a second, light the road and shake the car", 'B', "LiveCarNode,AlarmLamp"));
        list.Add(Vis(a, "event.gunfire", "Gunfire afar", "A faint muzzle flicker at the screen edge toward far gunfire", 'B', "GameHud"));
        list.Add(Vis(a, "event.bells", "Bells toll", "A church bell swings on a facade bracket at each toll", 'B', "WorldScene,WorldSceneArt"));
        list.Add(Vis(a, "event.generator.hum", "Generator hum", "A shaking generator with exhaust puffs under a lit window", 'B', "WorldScene,WorldSceneArt"));
        list.Add(Vis(a, "event.cues.sixth", "Sixth wave cues", "Flare streak, train light along the skyline, shutter drop, glass shards, siren lamp, dog flock and pipe spray at the spot of each cue", 'B', "WorldScene,WorldSceneRules"));
        list.Add(Vis(a, "event.cues.seventh", "Seventh wave cues", "A warm lit window at a hymn, whistle steam, cracker pops and smoke, scaffold dust, radio glow, dropped pack, roof dust and a rattling cart at the spot of each cue", 'B', "WorldScene,WorldSceneRules"));
        list.Add(Vis(a, "event.cues.ninth", "Ninth wave cues", "Buoy and bell swing, gate shake, fiddle notes, tower sway, chimney dust, pigeon flock, horn lamp, can sway and an owl on a roof at the spot of each cue", 'B', "WorldScene,WorldSceneRules"));
        list.Add(Vis(a, "event.cues.tenth", "Tenth wave cues", "A lit window with curling steam, rolling bottles, a clock face, a manhole lid jumping on steam, a spinning weathervane, a cracking tarp, a barrel fire throwing sparks and a flickering street lamp with moths at the spot of each cue", 'C', "WorldScene,WorldSceneRules,WorldCues"));
        list.Add(Vis(a, "event.cues.late", "Cue reactions for late arrivals", "A reaction still playing shows to a player who joins or walks into its street, picked up where it stands rather than from the start", 'B', "WorldScene,WorldSceneRules,GameWorld"));
        list.Add(Vis(a, "event.quiet", "Quiet director spells", "Street critters and birds go still and calm during a quiet spell", 'C', "CritterRules,AmbientLife"));
    }

    private static void EconomyEntries(List<MechanicVisual> list)
    {
        VisualArea a = VisualArea.Economy;
        list.Add(Vis(a, "econ.items", "Item icons", "Every item has a painted icon in the bag", 'B', "ItemIcons"));
        list.Add(Vis(a, "econ.supply.crate", "Supply crates", "Event crates stand open and rummaged once emptied, for every player", 'B', "EventSiteView,ContainerStateArt"));
        list.Add(Vis(a, "econ.trader.stall", "Trader stall", "A stall with the trader figure and their gear", 'B', "TraderArt,TraderActor"));
        list.Add(Vis(a, "econ.barter", "Barter deals", "What the last buyer paid lies on the stall counter, read from the visit every machine shares", 'B', "TraderActor,TradeVisit"));
        list.Add(Vis(a, "econ.price.wobble", "Daily price wobble", "A chalkboard by the stall shows an arrow up when the day's prices are dear and down when they are kind", 'C', "TraderActor,SocialArt,SocialVisualRules"));
        list.Add(Vis(a, "econ.rep.prices", "Reputation price breaks", "The stall gains bunting, then a flower pot, then a banner as standing grows, and rank pennants hang above it", 'C', "TraderActor,SocialArt,SocialVisualRules"));
        list.Add(Vis(a, "econ.contract.payout", "Contract payout", "Up to three pay crates stand at the foot of the board, one for each of the last jobs handed in", 'B', "ContractBoardView,ContractArt"));
        list.Add(Vis(a, "econ.stash.deposit", "Depositing into the stash", "The lid of the top crate lifts and parcels drop in when stock is put in, for anyone in the room", 'B', "ZoneView,BaseDetailArt"));
        list.Add(Vis(a, "econ.stash.loss", "Stash loss in raids and theft", "The shelves show gaps after a loss: a crate toppled on its side, a slumped sack and straw on the boards", 'B', "BasePropArt,BaseStages"));
        list.Add(Vis(a, "econ.recipes", "Recipes by station tier", "Every recipe needs the prop of its station in the base (stove, bench, forge, loom, armory, lab), and the workbench grows with the stations built around it: a vise once the shop has a forge, loom or armory, then an anvil and a sheet of plans on the wall with the foundry or heavy armory", 'C', "BasePropArt,BaseTally,BaseCatalog"));
        list.Add(Vis(a, "econ.food.raw", "Raw food and cooked dishes", "A survivor eats from a plate: a cooked dish on a plate, raw food on a bare board, with the illness tint after a bad meal", 'A', "BaseCrewRules,BaseDetailArt"));
        list.Add(Vis(a, "econ.fuel", "Fuel cans and rail oil", "The red cans on the fuel store rack and on the car follow the fuel in the stash", 'B', "BasePropArt,BaseStages"));
    }

    private static void SocialEntries(List<MechanicVisual> list)
    {
        VisualArea a = VisualArea.Social;
        list.Add(Vis(a, "social.bark", "Speech bubbles", "Survivors, enemies and traders say lines in a bubble", 'A', "SpeechBubble,OverheadStack"));
        list.Add(Vis(a, "social.dialogue", "Dialogue", "A conversation panel with portraits", 'A', "DialoguePanel,DialogueLayout"));
        list.Add(Vis(a, "social.party", "Party members", "Recruits follow as figures, keep from standing in each other, turn their backs to watch the street while their leader searches, fight with three plain swings and go down", 'A', "PartyActor,PartyRules,SwingRules"));
        list.Add(Vis(a, "social.party.hunger", "Hungry party members", "A recruit who missed a meal stands and walks hunched and asks for food in a speech bubble while a player is near", 'A', "PartyActor,PartyRules,SpeechBubble"));
        list.Add(Vis(a, "social.radio.subtitles", "Harbor Watch broadcasts", "Subtitles in the lower third", 'A', "SubtitleBox"));
        list.Add(Vis(a, "social.crew", "Story crew figures", "Crew figures in the epilogue and story beats", 'A', "CrewActor"));
        list.Add(Vis(a, "social.pets", "Pet befriending", "A pet follows the player and a journal page lists it", 'B', "PetActor,PetTrail"));
        list.Add(Vis(a, "social.recruit", "Recruiting", "A recruit wears an armband in the colour of their role at work in the base and in the party; the building no longer holds them", 'B', "ActorSprite,CrewActor,PartyActor,SocialArt"));
        list.Add(Vis(a, "social.party.command", "Party hold or follow", "Party members told to hold stand planted low and braced until told to follow", 'A', "PartyActor,PartyRules"));
        list.Add(Vis(a, "social.requests", "Survivor requests", "The survivor says what they want out loud in a speech bubble while a player is near and the goal is open", 'B', "CrewActor,SocialVisualRules,SpeechBubble"));
        list.Add(Vis(a, "social.bonds", "Friends and rivals", "Friends stand a gap apart facing each other and leaning in, rivals keep their distance facing away and leaning back", 'A', "CrewActor,SocialStanceRules"));
        list.Add(Vis(a, "social.temperament", "Temperaments", "Loners stand apart facing away from the others and sit to rest; early risers are at their bench before seven and night owls chat into the evening", 'A', "CrewActor,SocialStanceRules"));
        list.Add(Vis(a, "social.standing", "Standing and reputation", "The trader stall is dressed by tier: bunting, a flower pot, then a banner", 'B', "TraderActor,SocialArt,SocialVisualRules"));
        list.Add(Vis(a, "social.factions", "Faction ranks", "Strings of gold, blue and red pennants over the base door and above the trader stall, one pennant for each rank; Ashen camps fly the red skull flag", 'B', "ZoneView,TraderActor,SocialArt"));
        list.Add(Vis(a, "social.warden", "Warden rank effects", "Warden figures patrol the base street at high rank and hold a board on inspection days", 'C', "WardenActor,WardenPatrolRules"));
        list.Add(Vis(a, "social.contract.state", "Contract job state", "The site marker turns done or late as the job state changes", 'C', "ContractMarkers"));
        list.Add(Vis(a, "social.specialist.look", "Specialist identity", "A distinct accessory, outfit and pack per specialist, and a work prop beside them at the base: lab bench, tool box, fuse crate or map table", 'B', "CrewActor,SocialArt,FigureRenderer"));
        list.Add(Vis(a, "social.survivor.hostility", "Hostile standing and elite kills", "Hostile bands wear worn, patched gear as their camps are freed and their elites fall", 'C', "HostileArt,HostileActor"));
        list.Add(Vis(a, "social.relationship.dogs", "Dog hunger and feeding", "A hungry dog standing or sitting about has an empty bowl before its nose, and eats from a full one for several seconds when fed from the stash", 'A', "DogActor,DogRules"));
    }

    private static void ProgressEntries(List<MechanicVisual> list)
    {
        VisualArea a = VisualArea.Progress;
        list.Add(Vis(a, "progress.beacon", "Beacon tower lit", "A lit beacon on the roof", 'B', "BaseMarkerArt,MarkerGlow"));
        list.Add(Vis(a, "progress.epilogue", "Ending", "A full screen epilogue", 'A', "EndingScreen"));
        list.Add(Vis(a, "progress.stats", "Stats", "A slate on the base wall carries chalk tally marks in groups of five: one mark a day survived on the upper rows, one for every ten zombies put down on the lower rows, shown on every machine once the base is taken", 'C', "BaseChalkNode,BaseTally"));
        list.Add(Vis(a, "progress.hints", "Hints", "When a new hint is added to the journal the survivor stops and jots it in a notebook: the paper is lifted and held still until they move on; the hint text itself stays in the Hints page by design", 'C', "PlayerActor,CrewTool,HintPlan"));
        list.Add(Vis(a, "progress.discovery", "Discovery of tabs", "Menu tabs, recipes and projects appear in the menu only once the player has met what they hold, so the accepted interface is the menu itself and the world shows nothing extra by design (a discovery effect would break the immersive rule)", 'C', "DiscoveryRules,MenuShell"));
        list.Add(Vis(a, "progress.days", "Day count and escalation", "Chalk tally groups, pasted and later torn posters, boards over windows and soot above them appear on building fronts as the days pass and the escalation tier rises", 'B', "ZoneView,SocialArt,SocialVisualRules"));
        list.Add(Vis(a, "progress.citydecay", "The city runs down with the days", "From day 4 and further on days 10, 20 and 35 walls darken and gather vines, damp, rust, broken panes, sprouting ledges and missing person notes, posters bleach, leaves, litter, weeds and moss drift on the ground and vehicles rust with grass at their wheels", 'B', "ZoneView,CampaignArt,CampaignLookRules"));
        list.Add(Vis(a, "progress.recovery", "Cleared and held fronts recover, infested ones get worse", "A cleared building, an outpost and the neighbours of the base lose boards and weeds and gain a broom, planters, window boxes, washing and a lantern, with the pavement swept; a building with dead inside gains bloody hand marks, torn hangings, a nest high up and furniture heaped by the door", 'B', "ZoneView,CampaignArt,CampaignLookRules"));
        list.Add(Vis(a, "progress.memorial", "Memorials of the dead", "Where a player or a crew member died a board with their name painted on it stands with flowers and a candle that glows at night; a death indoors is remembered by the front door", 'B', "ZoneView,CampaignArt,MemorialData"));
        list.Add(Vis(a, "progress.notes", "Notes read", "Reading a note lifts the paper in the survivor's hands, and a cork board in the base gets one pinned paper for each different note read, up to twelve, with no readable text", 'C', "BaseChalkNode,BaseTally,PlayerActor"));
        list.Add(Vis(a, "progress.respawn", "Respawn point", "Each player who will wake at a safehouse bed or a bedroll has their things beside it (a rucksack in the colour of their shirt, boots, a framed photograph and a tin lantern), the same on every machine, and rises there with a short get-up clip; an infirmary raises them where they fell and leaves a stained blanket, basin, rags and an open medic satchel on the spot for a few minutes", 'A', "RestKit,RestKitArt,RestKitRules,FieldDressing,FieldDressingArt"));
    }

    // Mechanics added late: people under attack, horde specs, places as fortified homes, doors that shove, hiding in every kind of prop.
    private static void NewSystemsEntries(List<MechanicVisual> list)
    {
        VisualArea a = VisualArea.Social;
        list.Add(Vis(a, "npc.fight", "People fight back", "Traders, place residents, strangers, recruits and survivors swing at the nearest zombie with the same plain swings as the players and step up to it, and flinch with the hurt clip when struck, on every machine", 'A', "NpcBody,NpcLink,ActorSprite,SwingRules"));
        list.Add(Vis(a, "npc.flee", "People run from a crowd", "A person facing more zombies than they can fight runs along the street or room with the walk clip for a few seconds, then walks back to their post and goes on with their work", 'A', "NpcBody,NpcRules,NpcLink"));
        list.Add(Vis(a, "npc.death", "People die", "A fallen person plays the death clip and their body lies in the street or room for twenty seconds, then the figure is gone; the stall of a dead trader is packed up and a place has no one to serve", 'A', "NpcBody,NpcLink,TraderActor,SpecialActor,StrangerActor"));
        list.Add(Vis(a, "dog.down", "Hurt dog lying", "A dog that is knocked down lies flat and panting in a spreading pool, then turns to lick its wound, then props itself on its forelegs with its tail beating before it stands, over its forty seconds and the same on every machine", 'A', "DogActor,DogArt,DogRules,DownedSigns"));
        list.Add(Vis(a, "npc.down", "Specialists knocked down", "A specialist drops with the death clip into a spreading pool, breathing hard and waving, binds the wound with a torn strip after a third of the twenty seconds, pushes up on an elbow and a knee in the last third and rises at half health, so a campaign never loses one; the same on every machine and for late joiners", 'A', "NpcBody,NpcLink,SurvivorActor,DownedSigns,PartyRules"));
        list.Add(Vis(a, "npc.split", "Zombies split over people", "A pack turns on different people: each zombie walks to, faces and swings at the person it picked, so the players, the trader, residents and survivors in a street each draw their own few", 'A', "NpcTargeting,ZombieActor"));
        list.Add(Vis(a, "horde.leader", "Horde leader", "The leader of a horde wears a ragged red cloth knotted at the neck that streams behind it, and its fall breaks the horde up", 'A', "FigureTells,ZombieActor"));
        list.Add(Vis(a, "horde.spec", "Horde kind, size and arrival", "The kinds of a horde are on the street (a crowd of slow walkers, a fast rush, tough brutes or swarmers), it comes from the left, the right or both ends in one to four waves in a tight cluster, a body or a thin stream, and a large one is announced by a low rumble as well as the roar", 'A', "HordeSpecs,HordeSpec,ZombieActor"));
        list.Add(Vis(a, "horde.lure", "Horde lure", "A lured horde walks to a noise down the street with every head turned toward it before its active zombies begin to hunt", 'A', "FigureTells,ZombieActor"));
        list.Add(Vis(a, "horde.aggression", "Horde aggression", "Active zombies come in at the front door behind a spotted player, climb the stairs and ladders at the higher levels, gather at a shut door and bash it with the door wearing down, and go to the spot of a hiding player and search it", 'A', "HordeAggressionRules,ZombieActor,DoorFace"));
        list.Add(Vis(a, "zombie.thinout", "Zombies thin out", "After the player hides, the chasing zombies lose heart one by one: they lower their heads, sigh and walk off down the street, and a small corner note says the dead are growing quieter", 'A', "ZombieActor,FigureTells"));
        list.Add(Vis(a, "door.shove", "Door shuts on someone", "A door closed on an occupant shoves them across the wall with a puff of dust where they stood and a thud from the door", 'A', "DoorPush,GameWorld"));
        list.Add(Vis(a, "place.fortified", "Fortified special places", "Every place is a fortified home: a front with a barricaded door, sandbags, lamps and marks, and a room dressed with home pieces (cots, a stove, a work station, stores) from a seeded fitter that keeps the floor clear and clear of the keeper", 'B', "PlaceHomes,HomeFront,PlaceHomeFitter"));
        list.Add(Vis(a, "place.residents", "Extra place residents", "Seventeen extra residents stand at their work, a window or a guard post in fifteen places, each with a figure, name and talk tree, and fight, flee and fall like the keeper", 'B', "PlaceHands,SpecialActor,NpcBody"));
        list.Add(Vis(a, "hide.occupied.kinds", "Occupied hiding places of every kind", "Wardrobes, lockers, closets, booths, stalls and sheds show a door ajar, crates, dumpsters and containers a propped lid, beds and tents a lumpy blanket, vehicles and boats a door off the latch", 'B', "SocialVisualRules,SocialArt,Shelters"));
        list.Add(Vis(a, "weather.anchored", "Weather anchored to the world", "Rain, snow, dust and leaves shift against the walk of the player so the sprites slide left when the camera moves right (checked by the weather walk scenario)", 'A', "WeatherParticles,WeatherOverlay"));
    }
    // Found by the second audit: field items used with a tool in hand, and the room pieces and details of round eleven.
    private static void AuditTwoEntries(List<MechanicVisual> list)
    {
        VisualArea a = VisualArea.Character;
        list.Add(Vis(a, "field.repairkit", "Repair and patch kits", "The figure works a wrench with sparks over the weapon in hand for a repair kit, and winds a roll of cloth for a patch kit on worn armor, for a second or so", 'A', "FieldUseLook,PlayerActor,BaseDetailArt"));
        list.Add(Vis(a, "field.binoculars", "Binoculars", "The figure lifts a pair of binoculars to the eyes and holds them still while it looks along the street", 'A', "FieldUseLook,PlayerActor,BaseDetailArt"));
        list.Add(Vis(a, "field.compass", "Compass", "The figure holds a small brass compass with a red needle in the palm while it reads it", 'A', "FieldUseLook,PlayerActor,BaseDetailArt"));
        list.Add(Vis(a, "field.paper", "Reading a map or note", "The figure holds a folded map or note up in front of the body while it reads", 'A', "FieldUseLook,PlayerActor,BaseDetailArt"));
        list.Add(Vis(a, "field.medicine", "Using medicine", "The figure winds a roll of bandage while a medicine takes effect, as a food shows a plate at the mouth", 'A', "FieldUseLook,PlayerActor,BaseDetailArt"));
        list.Add(Vis(a, "field.eatdrink", "Eating, drinking and dosing", "Every food and medicine shows in the hand of the figure, for peers too: a bottle tipped to the mouth for a drink, a tin eaten from, a wrapped snack or a few pills lifted to the lips, a syringe held up for a shot, a steaming or raw plate for a dish", 'A', "FieldUseLook,PlayerActor,BaseDetailArt"));
        list.Add(Vis(a, "field.gadgetuse", "Whistle, flare, snare and rod in hand", "The figure puts a whistle to the lips, holds a lit flare or fuse up before the throw, bends over a coil of cord to set a snare, trap or camp, and holds a fishing rod out with the line running from its tip to the bobber, on every machine", 'A', "FieldUseLook,PlayerActor,BaseDetailArt,FishingRig"));
        list.Add(Vis(a, "items.weaponcondition", "Weapon condition in hand", "A melee weapon in hand shows its wear: rust nicks below half condition, a crack and a gouge near breaking, and a dark red smear with drips for 45 seconds after it struck the dead, on the local figure and on peers through the tells wire; a repair paints it clean again", 'A', "ModLook,FigureTellRules,WeaponLooks,FigureWeaponArt,PlayerActor"));
        list.Add(Vis(a, "items.twelfth", "Branded pantry goods", "Ten branded twins of plain goods (harbor beans, peaches, spring water, fizz cola, ginger ale, a granola bar, chowder, a beef stick, a pocket aid tin and an aspirin tub) have their own painted icon, and show the same tin, bottle, snack or pills in the hand as their plain twin", 'B', "ItemCatalogTwelfth,ItemIcons,FieldUseLook"));
        list.Add(Vis(VisualArea.Combat, "combat.weapon.named", "Named weapons", "A named weapon has its own icon, says its name in the bag and carries details of its own in the hand that every player sees through the weapon code: the marshal revolver a brass cylinder and trim, the nail bat spiralling nails and a burnt name, the Calloway rifle brass scope rings, the cleaver a hang loop, the ferryman hook a brass hook, the Governor sabre gold guard and a red tassel, the bull sledge belt bound grip, the sergeant knife a knuckle guard, the warden halberd a spearhead, the revenant edge dark nicks and the station axe a number plate", 'A', "LegendaryRules,WeaponLook,WeaponLooks,FigureWeaponArt"));
        list.Add(Vis(VisualArea.Combat, "combat.weapon.mods", "Fitted weapon mods", "A fitted mod shows on the held weapon on every peer and on its icon in the bag: a scope with brass collars, a muzzle can, a long magazine, a whetted bright edge, a lead weight, riveted straps or studs through the grip, carried by the mod mask beside the weapon code", 'A', "ModLook,WeaponLooks,FigureWeaponArt,ItemIcons"));
        a = VisualArea.World;
        list.Add(Vis(a, "world.rooms.eleventh", "Room pieces of the least varied rooms", "Twenty props (hall tree, boot tray, drip pole, curtain screen, tool tray, folded cots, sandbags, plan table, rope stanchions, bier, memorial table, dryer chair, seedling bench, hat form, strip curtain, fitting step, gauge panel, coiled line, film viewer, ledger stand) in twenty one new layouts that keep the searchable furniture of the room they replace", 'B', "EleventhDecor,PropCatalog,InteriorGenerator"));
        list.Add(Vis(a, "world.rooms.details", "Marks of the quarantine days in rooms", "A worn path, bloody handprints, a taped window, a mattress barricade, a body under a sheet and an abandoned camp appear in rooms more often the more ruined the building", 'B', "EleventhDecor,PropCatalog,InteriorGenerator"));
    }

    // Round fifteen: district wall and roof details, thin room props, gutter marks and the suburban water tower.
    private static void WorldFifteenthEntries(List<MechanicVisual> list)
    {
        VisualArea a = VisualArea.World;
        list.Add(Vis(a, "world.facades.fifteenth", "District wall details and roof pieces", "Each district has two small wall details of its own (a bicycle by a house, a roll grille, a hose cabinet, a pried cash machine, a sanitizer unit, a hazard bin, camouflage netting, a floodlight bracket, a chain hoist, gas cylinders, a drying net, crab traps, a lantern bracket, ivy) and a weather vane, searchlight stand, window cleaning gantry, signal mast or survivor tarp stands on some roofs", 'B', "FacadeVariety,FacadeContext"));
        list.Add(Vis(a, "world.rooms.fifteenth", "Props for the thinnest rooms", "Seventeen props (wet towels, mop and pail, tub of stored water, drying rack, pressing table, pried vault boxes, cash trolley, stacked pews, service number board, alms chest, scratched tally, key hooks, bucket with lid, returns cart, catalog cabinet, radio table, game table) dress bathrooms, laundries, vaults, sanctuaries, cells, libraries and living rooms from a stream of their own", 'B', "FifteenthDecor,PropCatalog,InteriorGenerator"));
        list.Add(Vis(a, "world.ground.fifteenth", "Gutter litter and cordon marks", "Dropped masks and gloves, spent flares with scorch and ash, a ragged line of lime powder and curb litter lie on the ground only in the districts a quarantine would leave them", 'B', "GroundDetailFifteenth,GroundPlan,StreetPropContext"));
        list.Add(Vis(a, "world.sky.landmarks", "Skyline landmarks", "A water tower stands on the far hills of the suburbs and every hospital cross on the skyline stands on a post, so each district has a landmark that shows from its street", 'B', "SkyHorizon,GroundSky"));
    }

    // Round twelve: street vignettes, quarantine cues, hostile gangs and base decor.
    private static void TwelfthEntries(List<MechanicVisual> list)
    {
        VisualArea a = VisualArea.World;
        list.Add(Vis(a, "encounter.twelfth", "Street vignettes of round twelve", "A quarantined family at a fence, a tipped ambulance with a medic, a refugee bus with a driver, a keypad crate with three lit buttons, a shuttered shop with a keeper at the hatch, a dog under rubble, a loudspeaker truck, a burning car, a sniper perch and a memorial wall each stand in the street as props and figures that change after the player acts", 'C', "EncounterPlanner,EncounterPaint,QuarantineFamilyEncounter,TippedAmbulanceEncounter,RefugeeBusEncounter,KeypadDropEncounter,WindowShopEncounter,WallDogEncounter,LoudspeakerTruckEncounter,BurningCarEncounter,SniperPerchEncounter,MemorialWallEncounter"));
        list.Add(Vis(a, "event.twelfth", "Quarantine cues", "A searchlight beam sweeps from a roof at night, a tannoy horn crackles on a pole, a burn pit sends smoke over the roofs, a drone crosses the sky with a blinking red light, a transformer sparks on its pole and a boarded door shakes under blows, each with its own sound and a small pull on the dead", 'C', "WorldCues,WorldSceneRules,WorldScene,SoundBank"));
        list.Add(Vis(VisualArea.Combat, "hostile.gangs", "Hostile gangs", "A toll crew in orange vests and hard hats, poachers in leather with hunting packs, burners with gas cans and wardens in riot helmets each look different from the plain raiders and fight their own way: the toll crew holds its stretch of road, poachers run when hurt, burners hit harder and wardens hold the block", 'C', "HostileGangs,HostileGang,HostileArt,HostileActor"));
        list.Add(Vis(VisualArea.Base, "base.decor", "Base decor", "A pot rail in the kitchen, a coal bin at the forge, a wood stack by the hearth, a pin map in the radio room, a medicine cabinet in the infirmary, a scarecrow in the garden, a dog bowl at the kennel and a roster board in the bunk room appear only once their project is built", 'C', "BaseCatalog,BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(VisualArea.Base, "base.dressing", "Base yard and room dressing", "A wheelbarrow in the garden, a slag bucket at the foundry, a chopping block at the smokehouse, a straw target at the training yard, a wash tub by the rain collector, a brazier at the gatehouse, water jugs by the purifier, a mop bucket in the infirmary, ammo tins in the armory and a row of boots in the bunk room appear only once their project is built", 'C', "BaseCatalog,BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(VisualArea.World, "world.tunnel.scenes", "Tunnel scenes and props", "Tunnels show a collapsed section, a flooded stretch, a refugee camp, a seat barricade stand and a maintenance siding, with carts, handcars, a broken escalator, fare gates, tents, sleeping bags, rat nests, hanging cables, drips, emergency lamps and station signs and posters", 'C', "StreetUndergroundProps,DistrictDressing,StreetPropCatalog"));
        list.Add(Vis(VisualArea.World, "world.alley.fixtures", "Alley fixtures", "Alley openings show a puddle, a cat, rats or a cardboard bed on the ground between the neighbouring buildings", 'C', "BackdropAlleys"));
        list.Add(Vis(VisualArea.World, "world.roof.dressing", "Roof dressing", "Roofs carry a helipad and crashed helicopter, skylights, dish arrays, clotheslines, a hotel frame, a flagpole, radar, a sniper nest, rain barrels, a wind turbine or a brazier by building kind, on the facade roof line and on the walkable roof", 'C', "FacadeVariety,RoofLayout,RoofWorkProps"));
        list.Add(Vis(VisualArea.World, "world.place.emblem", "Place emblems", "Each lived-in special place hangs a small board beside its door with the shape of its trade in its own paint color", 'C', "SocialArt,PlaceHomes,HomeFront"));
    }

    // Round twelve night, weather and hit feedback.
    private static void NightLightEntries(List<MechanicVisual> list)
    {
        VisualArea a = VisualArea.World;
        list.Add(Vis(a, "world.streetlights", "Working and dead streetlights", "A few lamp posts per street still burn with a warm or cool pool on the pavement, most stay dark, and a lamp over a front door on a battery or gas gives a pool of its own; floodlights in Industrial yards, red emergency lamps in Medical and Military, dock lamps on the Waterfront and gas lanterns in Old Town, never more than 24 lights in a view", 'A', "NightLights,LampPlan,AmbientLife"));
        list.Add(Vis(a, "world.neon.spill", "Neon sign spill", "A lit neon blade sign throws a pool of its own colour on the pavement below that flickers with the tube", 'A', "AmbientLife,AmbientPlan"));
        list.Add(Vis(a, "world.emergency.lamps", "Emergency lamps", "A red lamp that swells slowly under once a second and stays steady when flashing is reduced", 'A', "NightLights,LampPlan"));
        list.Add(Vis(VisualArea.Character, "char.footprints", "Footprints", "Each step leaves a flat print of the surface under the foot: snow, mud, wet paving, dust or blood from a stain stepped in, fading by surface and never more than 28 at a time", 'A', "FootprintRules,FootprintTrail"));
        list.Add(Vis(VisualArea.Character, "char.peer.parity", "Other players show what the local player shows", "Every other player in the zone leaves footprints, kicks up step dust, breathes in the cold, bleeds, shivers, drips and sweats, bends to the same work, flakes armor, swings with a sound, and their blows, deeds, doors and cries are heard, from the tells, position and clip their machine sends and the host relays", 'B', "PlayerWire,FigureTellRules,OwnSoundRules,FootprintTrail,PlayerActor"));
        list.Add(Vis(VisualArea.Combat, "combat.glass.shards", "Glass shards", "Pale shards fall and lie on the ground when a bottle breaks or a glass trap springs, and splinters of wood fly twice more when a door breaks", 'A', "FxKind,BurstEffect"));
        list.Add(Vis(a, "weather.snow.roofs", "Snow on roofs", "A cold snap dusts the roofs with white drifts along the parapet and thin patches that melt away after the weather ends", 'A', "ZoneView,WeatherRules"));
        list.Add(Vis(a, "weather.snow.streets", "Snow on the street", "A cold snap dusts the road with a pale bluish wash, a drift along the curb and thin patches that melt away after the weather ends; steps press soft bluish dents with a pale lip into it, and none show on bare asphalt before the dusting settles", 'A', "AmbientLife,FootprintRules,FootprintTrail,GameWorld"));
    }

    // Round fourteen: the adaptive score and the menu presentation.
    private static void MusicMenuEntries(List<MechanicVisual> list)
    {
        VisualArea a = VisualArea.World;
        list.Add(Vis(a, "audio.score", "Adaptive score", "A quiet synthesized score on its own Music bus: a low drone and slow bell plucks in a minor key that changes with the district, a low pulse that rises with the zombies hunting the player, a dissonant swell for a horde or a raid, a soft heartbeat at low health or while hiding, a warm pad at the base at night and resolved chords at the ending, three layers at most with fades of three to six seconds and long silences between", 'A', "MusicPlan,MusicBank,MusicDirector"));
        list.Add(Vis(VisualArea.Progress, "menu.backdrop", "Menu pictures and title", "The main menu shows a street, the base at night, a rooftop at dusk, the harbour at dawn or a rainy street by the hour and the launch, each with drifting smoke, birds or flickering windows, under a painted blood red title with drips and claw scratches", 'A', "MenuScenes,SceneArt,SceneView,TitleArt,MenuBackdrop"));
        list.Add(Vis(VisualArea.Progress, "menu.endings", "Ending pictures", "The epilogue stands over a painted picture chosen by how the game went: the base at dawn with its people on the roof, the beacon alight over the dark city, an empty street with one figure walking away or a hill of small candles", 'A', "EndingScreen,SceneArt,EpilogueBuilder"));
        list.Add(Vis(VisualArea.Progress, "menu.flavour", "Loading lines and death screen", "The loading screen shows a quiet line of world flavour under its bar and the death screen fades the picture to near black under a vignette with one quiet line", 'A', "LoadingLines,DeathLines,HudVignette"));
        list.Add(Vis(VisualArea.Progress, "menu.achievement.icons", "Achievement icons", "Every earned achievement shows its own small icon, a painted motif in one of six frames and eight metals, and the feats still to earn are dark blank plates", 'A', "AchievementIcons,AchievementCatalog"));
        list.Add(Vis(VisualArea.Character, "char.creator.options", "Character creator options", "The character editor offers hats, eyewear, tops, legwear, footwear, neckwear, a pack and a lanky, stout or broad build that show on the preview, the figure and other players", 'A', "CharacterEditor,CharacterPreview,AppearanceDraft"));
    }

    // Round sixteen, people and animals: hands at the plant and the barrel, a tool for every held action, new calm chores, new street animals and loops, birds that break cover at a shot, and a guard dog that stands.
    private static void LifeSixteenEntries(List<MechanicVisual> list)
    {
        VisualArea a = VisualArea.World;
        list.Add(Vis(a, "world.forage.hands", "Hands at the plant and the barrel", "Picking a plant holds a wicker basket under the leaves while the plant sways and a few leaves drift down into it, and drawing rain water dips a tin bucket into the barrel, for the player and for every peer through the work byte; a barrel holding water has its tin bucket standing beside it, a rusted downpipe ends over its mouth and a drop falls off it into the water while it rains", 'B', "ForageNode,ForageLook,ForageArt,PlayerActor,BaseDetailArt"));
        list.Add(Vis(a, "action.heldtools", "A tool in the hands for every held action", "Stripping a wreck or prying a crate works a crowbar that throws sparks, a lock is worked with thin picks or a crowbar, a blockage is cleared with a shovel, a snare or trap is handled with a coil of cord, a stray or a pet is met with an open hand, a dog is fed from a bowl, a manor meal is eaten from a steaming dish and the gate is mended with a hammer, each shown to peers through the work byte and dropped at once when the hold is broken", 'B', "FieldUseLook,BaseDetailArt,PlayerActor,GameWorld"));
        list.Add(Vis(VisualArea.Social, "npc.idle.chores", "Calm chores of the quarantine", "Waiting people eat from a bowl at the noon and evening tables, mend a garment with needle and thread by day, clean a rifle with a rag (guards most), read a folded street map with a finger on the route and rub their hands against the cold in the small hours; after dark the readers and menders work by the light of a candle", 'B', "NpcIdleRules,NpcIdle,FigureAnimator,FigureRenderer"));
        list.Add(Vis(a, "world.critters.sixteen", "Cormorants, roosters and roaches", "Cormorants stand with their wings spread to dry along the waterfront by day and croak now and then, a rooster crows among the hens of the yards and old streets at first light, and cockroaches scuttle about the bins after dark with a faint skitter, each culled by distance and placed from a stream of its own", 'B', "AmbientCritters,CritterRules,CritterArt,AmbientLife"));
        list.Add(Vis(a, "world.loops.sixteen", "Flies, moths and a cat on the roof", "A cloud of flies circles a sheeted body or a heap of rubbish in the daylight with a faint buzz, moths flutter round the head of a street lamp that still burns after dark, and a cat sits on the ridge of a house or a shop and mews now and then", 'B', "AmbientLoops,AmbientLoopArt,LoopNode,AmbientLife"));
        list.Add(Vis(a, "world.critters.flush", "Birds break cover at a shot", "A gunshot in the street sends the pigeons, sparrows, gulls, crows and cormorants within five hundred pixels into the air at once, away from the muzzle, with a flurry of wings, and they come back when it is quiet again", 'B', "AmbientCritter,CritterRules,AmbientLife,GameWorld"));
        list.Add(Vis(a, "world.critters.voices", "Street animals call", "Cats mew, pigeons coo, crows caw, gulls cry, rats squeak, hens cluck and sparrows chirp now and then while they are about, fading with the distance and never loud enough for the dead to follow", 'B', "CritterRules,CritterCall,AmbientCritter,SoundBank"));
        list.Add(Vis(a, "pet.dog.guard.stand", "A dog on guard stands, a hurt dog limps", "A dog told to guard a spot, and the dogs at the base gate, stand with their heads up where a dog told to stay sits; a dog that has lost over half its health limps with a slower stride and a dip on every other step, and lies down when it falls", 'B', "DogActor,DogRules,DogCommandRules"));
    }

    // Round sixteen interface: the pause screen, condition icons and the death title.
    // The needs of the body: hunger, thirst, tiredness, cold, heat, fever and bad wounds.
    private static void SurvivalEntries(List<MechanicVisual> list)
    {
        VisualArea a = VisualArea.Character;
        list.Add(Vis(a, "survival.hunger", "Hunger", "A hungry survivor hunches and, standing still, holds their stomach as it growls; they mutter about it, and the Character page shows how fed they are", 'A', "SurvivalState,PlayerActor,FigureAnimator,SpeechBubble"));
        list.Add(Vis(a, "survival.thirst", "Thirst", "A thirsty survivor keeps their head low and, standing still, puts a hand to a dry throat", 'A', "SurvivalState,PlayerActor,FigureAnimator"));
        list.Add(Vis(a, "survival.rest", "Tiredness", "A tired survivor slumps, slows and yawns with an arm stretched up; at the worst the sight dips into slow blinks", 'A', "SurvivalState,PlayerActor,FigureAnimator,FigureTellRules"));
        list.Add(Vis(a, "survival.cold", "Cold", "Breath shows and the figure shivers; freezing turns them blue, shaking and hugging their arms with chattering teeth, and a pale frost creeps in from the screen edges. A winter coat and a thermos from the bag are put on", 'A', "ClimateRules,FigureTellRules,PlayerActor"));
        list.Add(Vis(a, "survival.heat", "Heat", "Sweat runs; overheating turns the face red, the survivor wipes their brow and an orange haze edges the screen. A canteen from the bag is slung at the hip", 'A', "ClimateRules,FigureTellRules,PlayerActor"));
        list.Add(Vis(a, "survival.wet", "Wet clothes", "Rain without rain gear and wading soak the figure, which drips and stays dark until it dries indoors or by a fire", 'A', "SurvivalState,FigureTells"));
        list.Add(Vis(a, "survival.fever", "Fever", "A flushed, sweating figure that hugs itself and coughs, with a dull red edge to the sight", 'A', "SurvivalState,FigureTellRules,PlayerActor"));
        list.Add(Vis(a, "survival.festering", "Festering wound", "A stained rag on the arm with flies round it and a drip now and then; standing still they nurse the arm", 'A', "SurvivalState,FigureTells,PlayerActor"));
        list.Add(Vis(a, "survival.fire.warmth", "Warming at a fire", "A survivor standing idle by a campfire, a barrel fire, a camp fire, a brazier or a heater turns to it and holds both hands out; one sitting by a campfire takes turns holding theirs to the flames", 'A', "PlayerActor,FigureAnimator,GestureArt,PropFires"));
        list.Add(Vis(a, "survival.fire.steam", "Drying by a fire", "Pale steam lifts off the wet clothes of anyone standing or sitting by a fire, for every player", 'A', "PlayerActor,FigureTells"));
        list.Add(Vis(a, "survival.sleep", "Sleep and naps", "Resting on a bed, a cot, a bedroll or a bed at a place, the figure lies down under a blanket for a moment, on every machine", 'A', "PlayerActor,IdleArt"));
        list.Add(Vis(a, "survival.serving", "Served at a counter", "A hot plate, a bowl or a cup handed over a counter or taken from the base table is held in the hands as it is eaten or drunk", 'A', "PlaceRules,PlayerActor,BaseCrewRules"));
    }

    private static void InterfaceSixteenEntries(List<MechanicVisual> list)
    {
        VisualArea a = VisualArea.Progress;
        list.Add(Vis(a, "menu.pause.screen", "The pause screen", "Esc dims the world behind a painted gold title over six plain buttons (Resume, Save game, Character, Game menu, Settings, Leave to menu) with a brass lit focus the keys and a gamepad move, a key list beside them when the interface has room, Save game saying Game saved and Leave to menu asking once before it leaves", 'A', "PauseMenu,PauseLayout,TitleArt,GameHud"));
        list.Add(Vis(VisualArea.Character, "menu.condition.icons", "Condition icons on the character page", "Each condition that is on (sick, wounded, badly hurt, bleeding, mending, clotted, rested, warm, steady, numb, jittery, drowsy) has its own painted icon and plain line on the Character page, and a condition that is not on is not listed", 'A', "MenuIcons,CharacterModel,CharacterPage"));
        list.Add(Vis(a, "menu.death.title", "The death title", "The death screen shows YOU DIED in the painted blood red lettering of the title with drips, and the Respawn button takes the key focus once it can be used", 'A', "TitleArt,GameHud,DeathLines"));
    }

    // Round seventeen: lights of rooms, light from windows, what searching and living leave behind, sounds that follow what is there.
    private static void InteriorsSeventeenEntries(List<MechanicVisual> list)
    {
        VisualArea a = VisualArea.World;
        list.Add(Vis(a, "interior.lights", "What burns in a room", "Rooms that still have light show it from a thing in the room (candles on altars and stands, an oil lantern, a shaded floor lamp, a stuttering fluorescent tube, monitor and television screens, a neon sign, a red emergency lamp); homes and the base keep nearly every room lit, mains lights go out in a blackout and all of them are faint by day", 'A', "RoomLights,RoomLamp,RoomLightArt,ZoneView"));
        list.Add(Vis(a, "facade.window.spill", "Light out of the windows", "At night a lit window low on a front throws a warm patch on the pavement below it, a building somebody holds always has lit windows (also through a blackout with a generator) and smashed glass shows at most a candle through the ragged hole", 'A', "WindowLights,FacadeGlow,ZoneView"));
        list.Add(Vis(a, "container.search.litter", "A searched piece leaves a mess", "A searched container in a room has what it held pulled onto the floor in front of it (papers, clothes, tins, packing, dressings, tools or glass by its kind), seen by every peer", 'A', "LitterArt,ZoneView"));
        list.Add(Vis(a, "interior.traces", "Signs of who was in a room", "A bedroll and a cooking pot, both varying, lie where somebody has been living, and a trail of blood runs from a doorway into some rooms of buildings nobody holds", 'B', "RoomTraces,RoomTraceArt,ZoneView"));
        list.Add(Vis(a, "sound.follows.world", "Sounds follow what is there", "A swing sounds by the weapon, a search by the kind of container, loot by what goes into the bag, a door by what it is made of, a zombie by its kind, far gunfire by the district, and rooms and tunnels echo by their size and furnishing", 'A', "SoundPicks,SoundBank,AudioBuses,GameWorld"));
    }

    // Round sixteen: worn stations, roof bases, the work of making things, car lamps and tracks, lamp light in puddles.
    private static void BaseSixteenEntries(List<MechanicVisual> list)
    {
        VisualArea a = VisualArea.World;
        list.Add(Vis(a, "base.wear", "Stations wear with the days", "From day 8 and again from day 25 the stove, forge, workbench and armory show soot, oil stains, scratches, spare tins and clutter, the same on every machine from the day count; stakes and twine stand over the garden beds, the tool wall fills with tools as the shop gains stations and the generator gains a cable coil, a spare can and a solar panel as more power users hang on it", 'B', "BaseTally,BasePropArt,GameWorld"));
        list.Add(Vis(a, "base.roof.variants", "A roof base looks like a roof", "A base on a roof grows its beds in plastic tubs on pallets, keeps its rain in blue drums and fences with tin sheets over sandbags where the manor yard has wooden beds, barrels and a stake palisade", 'B', "BasePropArt,BaseLayoutPlan"));
        list.Add(Vis(a, "base.craft.spare", "Materials a craft kept", "When the crafting skill, the tool wall or gear in the bag keeps a material, the spare piece is left lying on the station beside the finished item, on every machine", 'A', "ZoneView,CraftWork,GameWorld"));
        list.Add(Vis(a, "base.craft.work", "Making a thing at a station", "Making a recipe bends the maker to the tool of the station (ladle, flask, cloth, wrench or hammer) while the station steams or throws sparks, then the finished item lies on the station for a few seconds, a different icon for every recipe, and a peer in the zone sees the same through the host (RpcMadeAsk, RpcMadeShown)", 'B', "CraftWork,ZoneView,GameWorld"));
        list.Add(Vis(a, "transport.lamps", "Lamps of the rides", "A car shows headlights in the dark, a boat a bow lantern and a handcar a pole lamp, and they burn by day underground", 'B', "RideMount,TransportArt,MarkerGlow"));
        list.Add(Vis(a, "transport.tires", "Tyre tracks", "A car rolling over mud, wet paving, snow or dust draws twin tracks behind it that fade like footprints; dry asphalt keeps none", 'A', "FootprintTrail,FootprintRules,GameWorld"));
        list.Add(Vis(a, "weather.puddle.lamps", "Lamp light in puddles", "At night a lit street lamp shows in a nearby puddle as a short warm streak leaning toward it", 'A', "AmbientLife,LampPlan"));
    }

    // Cover that would hide what matters turns see-through.
    private static void OcclusionEntries(List<MechanicVisual> list)
    {
        list.Add(Vis(VisualArea.World, "camera.occlusion", "Cover that hides turns see-through", "A parked vehicle, tall street prop, low partition wall or tall piece of furniture drawn over the player, a person or zombie nearby or the thing the action marker aims at fades smoothly to about a third and comes back once it hides nothing; only the player looking sees it", 'A', "OcclusionRules,ZoneView,CrossWall"));
    }

    // What a player carries, drinks and has done to them, and places that changed.
    private static void CarriedStateEntries(List<MechanicVisual> list)
    {
        VisualArea a = VisualArea.Character;
        list.Add(Vis(a, "cond.rested", "Rested", "A bright sweat band round the forehead while food, drink or a place's hot meal has breath coming back faster, on every machine", 'A', "FigureTells,FigureTellRules"));
        list.Add(Vis(a, "cond.steady", "Steady", "A brass keepsake on a red cord over the chest while calm nerves or a blessing last, on every machine", 'A', "FigureTells,FigureTellRules"));
        list.Add(Vis(a, "cond.tended", "Tended by a medic", "A hurt player inside the base with a medic on the roster wears a dressing on the arm while the medic's care heals them", 'A', "FigureTells,GameWorld"));
        list.Add(Vis(a, "gear.rain", "Poncho and umbrella", "In rain a carried poncho is worn over the clothes with the hood up on a bare head, or else a carried umbrella is held up over the figure", 'A', "FigureTellRules,FigureTells,PlayerActor"));
        list.Add(Vis(a, "gear.cold", "Winter coat and thermos", "In a cold snap a carried winter coat is pulled on and a carried thermos steams at the hip", 'A', "FigureTellRules,FigureTells,PlayerActor"));
        list.Add(Vis(a, "gear.heat", "Canteen", "In a heat wave a carried canteen is slung on a strap at the hip", 'A', "FigureTellRules,FigureTells"));
        list.Add(Vis(VisualArea.World, "world.forage.stripped", "Stripped wreck", "A wreck stripped for scrap has a wheel lying off it, a stack of bricks, a levered panel, torn wiring and bolts at its foot", 'B', "ForageNode,ForageArt"));
        list.Add(Vis(VisualArea.Economy, "econ.trader.closing", "Trader about to leave", "In the last minute of a visit the trader stoops over the goods and roped sacks and a strapped crate with the rolled awning cloth stand at the stall, on every machine", 'C', "TraderActor,TraderArt,TradeVisit"));
    }

    // What a figure wears for its numbers: skill perks, bag gear and the work of a survivor.
    private static void WornNumberEntries(List<MechanicVisual> list)
    {
        VisualArea a = VisualArea.Character;
        list.Add(Vis(a, "skill.marks", "Skill perks on the figure", "From level 5 (mechanics 3) each skill adds one thing to the figure and a second at level 10: bracer then steel plating, satchel then bigger pack, footwraps then cowl, bandages then a red cross band, tool belt then apron, bandolier then a second strap, wire coil then goggles, on every machine", 'A', "FigureKit,FigureKitRules,FigureRenderer,PlayerWire"));
        list.Add(Vis(a, "gear.worn", "Gear carried in the bag", "Gloves, boots, felt socks, waders, a medic's bag, a tool roll, a whetstone, grip wrap, a cook pot and, in a cold snap, hand warmers are drawn on the figure of whoever carries them, on every machine", 'A', "FigureKit,FigureKitRules,FigureRenderer,PlayerWire"));
        list.Add(Vis(VisualArea.Social, "social.survivor.trade", "Matching trade works double", "A recruit whose trade matches the job (or a soldier in a party) works in the clothes of that trade: straw hat, medic cap, leather apron, hard hat or helmet and webbing", 'A', "FigureKitRules,CrewActor,DefenderActor,PartyActor"));
        list.Add(Vis(VisualArea.Social, "social.survivor.loyalty", "Loyal survivor", "A survivor whose request was met wears a gold neckerchief and strikes faster at their work", 'A', "FigureKitRules,CrewActor"));
    }

    // Round eighteen: more looks for what repeated most.
    private static void VarietyEighteenEntries(List<MechanicVisual> list)
    {
        VisualArea a = VisualArea.World;
        list.Add(Vis(a, "variety.vehicle.liveries", "Vehicles of the districts", "Parked cars, vans and trucks come in twelve plain looks each and part of them wear a livery of their district (olive army trucks, medical vans, fish reefers, bakery vans, courier and drum trucks), burned wrecks are crushed, half burned or on blocks, all within the same size", 'A', "StreetLivery,VehicleLiveries,VehicleExtras,StreetVehicles,ZoneView"));
        list.Add(Vis(a, "variety.zombie.styles", "The dead do not look cloned", "Each ordinary zombie is drawn in one of three styles picked from its id on every peer: other hair, build of hair and sex, other civilian clothes, or the district clothes grimier, faded or in another colorway", 'A', "ZombieOutfits,ArtLibrary,ZombieActor"));
        list.Add(Vis(a, "variety.walls.trees", "Walls, trees and bins vary", "Graffiti walls carry eight different tags, billboards are torn, boarded or pasted over, murals show different scenes, trees stand bare or turned and bins and dumpsters come in six colors", 'A', "StreetTags,StreetArt,StreetStructures,StreetEighthNature,StreetFurniture"));
        list.Add(Vis(a, "variety.wall.decor", "Eight of each wall decoration", "Room pictures, posters, calendars and clocks each come in eight designs, so neighbouring rooms rarely repeat", 'A', "WallVariety,InteriorArt,ArtLibrary"));
        list.Add(Vis(a, "world.vending", "Broken vending machines", "A machine of a room or sidewalk is levered open with a crash of glass: its window stands knocked in with jagged teeth, bare coils, a caught packet and a fallen can, the bin flap hangs loose and cans, a packet and shards lie at its foot, on every machine; double machines of the sidewalk stand sold out or already broken into", 'A', "VendingRules,VendingArt,ContainerStateArt,LitterArt,ZoneView"));
        list.Add(Vis(a, "world.trashcans", "Trash cans tipped out", "A street trash can that is not burning can be tipped out once: it keels over, lands with a clatter and dust, and stays lying on its side with its lid rolled off, a sack slumped from its mouth and paper, a tin, a peel and a bottle spilled on the paving, for everyone and in the save", 'A', "TrashCanRules,TrashCanArt,ZoneView"));
    }

    // Round seventeen, people and stories: new vignettes and cues, the wares of places, what is asked and brought, and the contact radio.
    private static void StorySeventeenEntries(List<MechanicVisual> list)
    {
        list.Add(Vis(VisualArea.World, "encounter.seventeenth", "Street vignettes of round seventeen", "A triage tent with a nurse, a basket on a rope from a rooftop, a humming drinks machine, a stalled car with a parent beside it, a pigeon loft cart, a tarp filling rain jugs, a pedal charger with its lamps, a ferryman at a deck, a disinfection arch and a postman's cart each stand in the street and look different before, during and after the choice made there", 'C', "EncounterPlanner,EncounterPaint,TriageTentEncounter,RopeBasketEncounter,VendingMachineEncounter,StalledCarEncounter,PigeonLoftEncounter,RainCatcherEncounter,PedalChargerEncounter,FerryDockEncounter,DisinfectionArchEncounter,PostalCartEncounter"));
        list.Add(Vis(VisualArea.World, "event.seventeenth", "Convoy, flare, surge and raid", "A convoy of trucks rolls down the lane and drops a ration crate, a flare climbs and hangs over the roofs lighting the street red and leaves a smoking casing, street lamps swell and burst in a power surge and leave glass and embers, and looters break a shopfront and leave the shutter hanging, each with its own sound and pull on the dead", 'C', "WorldCues,WorldSceneRules,WorldScene,SoundBank"));
        list.Add(Vis(VisualArea.Social, "places.station", "Work stations and wares", "The counter of every special place carries the tool of its trade and a tray of the very goods it deals in, and a good whose deals are used up for the day is gone from the tray until the next day; a keeper with no counter has a small trestle beside them", 'C', "PlaceStationArt,PlaceWares,DeliverableArt,ZoneView"));
        list.Add(Vis(VisualArea.Social, "social.request.deliverable", "What a survivor asks for", "A survivor with a request has the wanted item chalked on a card beside an empty crate, or a slate for a task; once it is done a full crate tied with a ribbon, or a slate with a tick, stands there", 'C', "CrewActor,RequestState,DeliverableArt"));
        list.Add(Vis(VisualArea.Economy, "econ.job.wanted", "Goods wanted by taken jobs", "A note of the item a taken fetch or rush job asks for is pinned to the job board with a stroke for each one, beside the pay crates of finished jobs", 'C', "ContractBoardView,DeliverableArt"));
        list.Add(Vis(VisualArea.Base, "base.radio.contact", "The contact radio", "A field radio stands on a shelf in the base; while a broadcast is on the air its handset swings from the cord, the dial is lit and a lamp winks once a second", 'C', "ContactRadioView,ContactRadioArt,GameWorld"));
    }
}
