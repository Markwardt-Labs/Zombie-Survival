namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of what the comfort projects put into the base storage with every harvest (a harvest is <see cref="SurvivorRoster.FarmInterval"/> seconds).</summary>
public static class ProjectGoods
{
    /// <summary>The clean water of the rain collector for each harvest, in a dry spell.</summary>
    public static readonly float RainWater = 0.34f;

    /// <summary>The herbs of the greenhouse for each harvest.</summary>
    public static readonly float GreenhouseHerbs = 0.34f;

    /// <summary>The scrap of the salvage yard for each harvest.</summary>
    public static readonly float YardScrap = 0.2f;

    /// <summary>The share of the harvests of a salvage yard that also bring a gear or a fitting.</summary>
    public static readonly float YardPartsChance = 0.12f;

    /// <summary>Returns the clean water the rain collector gathers in a harvest: twice as much in a storm, and with the barrel network half as much again in a dry spell and three times in a storm.</summary>
    public static float Water(bool collector, bool raining, bool network = false)
        => collector ? RainWater * (raining ? (network ? 3f : 2f) : (network ? 1.5f : 1f)) : 0f;

    /// <summary>Returns the scrap a salvage yard strips in a harvest.</summary>
    public static float Scrap(bool yard)
        => yard ? YardScrap : 0f;

    /// <summary>Returns the herbs the greenhouse grows in a harvest.</summary>
    public static float Herbs(bool greenhouse)
        => greenhouse ? GreenhouseHerbs : 0f;

    /// <summary>Returns the extra chance a craft keeps its materials from the tool wall.</summary>
    public static float ToolWallSave(bool toolWall)
        => toolWall ? 0.08f : 0f;

    /// <summary>Returns the factor on how long a hot cup or meal lasts with a hearth room.</summary>
    public static float HearthFactor(bool hearth)
        => hearth ? 1.5f : 1f;

    /// <summary>Returns the factor on how long a cut bleeds with a dressing station.</summary>
    public static float BleedFactor(bool station)
        => station ? 0.67f : 1f;

    /// <summary>Returns how many traps a player may keep out with or without a trap shed.</summary>
    public static int TrapLimit(bool shed)
        => TrapRules.MaxPerPlayer + (shed ? 2 : 0);

    /// <summary>Returns how many jobs can be kept at once: one more with a courier post.</summary>
    public static int JobSlots(bool courierPost)
        => ContractRules.MaxActive + (courierPost ? 1 : 0);

    /// <summary>Returns the days a courier post adds to the long jobs of the board.</summary>
    public static float CourierDays(bool courierPost)
        => courierPost ? 1f : 0f;

    /// <summary>The honey of the apiary for each harvest.</summary>
    public static readonly float ApiaryHoney = 0.15f;

    /// <summary>The beans of the root cellar for each harvest.</summary>
    public static readonly float CellarBeans = 0.2f;

    /// <summary>The beans of the farm expansion for each harvest.</summary>
    public static readonly float FarmBeans = 0.5f;

    /// <summary>The herbs of the farm expansion for each harvest.</summary>
    public static readonly float FarmHerbs = 0.2f;

    /// <summary>The extra chance that a blow does not wear a melee weapon with a whetstone bench.</summary>
    public static readonly float WhetstoneSave = 0.14f;

    /// <summary>The share of the armor wear that is left with an armor rack.</summary>
    public static readonly float RackWear = 0.8f;

    /// <summary>The factor on how long a flashlight lasts with a lantern rack.</summary>
    public static readonly float LanternLife = 1.33f;

    /// <summary>The hard cider of the cider press for each harvest.</summary>
    public static readonly float PressCider = 0.12f;

    /// <summary>The salt pork of the salt box for each harvest.</summary>
    public static readonly float BoxPork = 0.12f;

    /// <summary>The chamomile of the herb loft for each harvest.</summary>
    public static readonly float LoftChamomile = 0.15f;

    /// <summary>The factor on the reach of a dog's nose with a dog run.</summary>
    public static readonly float RunReach = 1.25f;

    /// <summary>The factor on the weight of dress against rain and cold with a drying rack.</summary>
    public static readonly float RackDress = 1.1f;

    /// <summary>Returns the hard cider the cider press makes in a harvest.</summary>
    public static float Cider(bool press)
        => press ? PressCider : 0f;

    /// <summary>Returns the salt pork the salt box adds to a harvest.</summary>
    public static float Pork(bool box)
        => box ? BoxPork : 0f;

    /// <summary>Returns the chamomile the herb loft adds to a harvest.</summary>
    public static float Chamomile(bool loft)
        => loft ? LoftChamomile : 0f;

    /// <summary>Returns the factor on how far a dog sniffs out stashes.</summary>
    public static float DogReach(bool run)
        => run ? RunReach : 1f;

    /// <summary>Returns the factor on the dress against rain and cold.</summary>
    public static float DressFactor(bool rack)
        => rack ? RackDress : 1f;

    /// <summary>Returns the honey the apiary makes in a harvest.</summary>
    public static float Honey(bool apiary)
        => apiary ? ApiaryHoney : 0f;

    /// <summary>Returns the beans the root cellar and the farm expansion add to a harvest.</summary>
    public static float ExtraBeans(bool cellar, bool expansion)
        => (cellar ? CellarBeans : 0f) + (expansion ? FarmBeans : 0f);

    /// <summary>Returns the herbs the farm expansion adds to a harvest.</summary>
    public static float ExpansionHerbs(bool expansion)
        => expansion ? FarmHerbs : 0f;

    /// <summary>Returns the extra chance that a blow spares the weapon, from the whetstone bench.</summary>
    public static float WhetstoneWearSaved(bool bench)
        => bench ? WhetstoneSave : 0f;

    /// <summary>Returns the factor on the wear of worn armor: a fifth less with an armor rack.</summary>
    public static float ArmorWear(bool rack)
        => rack ? RackWear : 1f;

    /// <summary>Returns the factor on the health that medicine gives with an apothecary shelf.</summary>
    public static float MedicineHeal(bool shelf)
        => shelf ? 1.1f : 1f;

    /// <summary>Returns the factor on the experience of every skill with a training dummy.</summary>
    public static float SkillXp(bool dummy)
        => dummy ? 1.1f : 1f;

    /// <summary>Returns the factor on how fast a flashlight burns: a quarter longer with a lantern rack.</summary>
    public static float FlashlightDrain(bool rack)
        => rack ? 1f / LanternLife : 1f;

    /// <summary>Returns the factor on how long a bedroll rest heals: a quarter more with rest cots.</summary>
    public static float RestHeal(bool cots)
        => cots ? 1.25f : 1f;

    /// <summary>Returns the factor on how long strangers and traders stay: half again with a market stall.</summary>
    public static float StayFactor(bool stall)
        => stall ? 1.5f : 1f;

    /// <summary>Returns the factor on the weight of the events that bring strangers and traders: much more with the radio network.</summary>
    public static float VisitorWeight(WorldEventKind kind, bool network)
        => network && kind is WorldEventKind.Strangers or WorldEventKind.TradersCaravan or WorldEventKind.Refugees ? 1.8f : 1f;

}
