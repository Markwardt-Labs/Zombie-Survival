namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly MarketMemory market = new();

    private readonly HashSet<string> legendFound = [];

    private readonly Dictionary<string, int> livingCounters = [];

    private readonly HashSet<RaidType> raidTypesRepelled = [];

    /// <summary>Gets the local player's record of the deals they made, for the journal.</summary>
    public BarterLog Barter { get; } = new();

    /// <summary>Gets how the people of the city see the players: the reputation, the size of the base and what they have done.</summary>
    public Standing CurrentStanding
        => Contracts == null || Survivors == null || Campaign == null || Elites == null ? Standing.None : new Standing(Contracts.Level, Survivors.Count, Elites.Killed.Count, Progress.Raids, Campaign.Outposts.Count);

    /// <summary>Gets the raid types the base has held against.</summary>
    public IReadOnlySet<RaidType> RaidTypesRepelled => raidTypesRepelled;

    /// <summary>Returns the lines the watchtower reports on the map, or nothing while there is none.</summary>
    public IEnumerable<string> WatchReport()
        => Campaign.HasProject(BaseProjects.Watchtower) ? WatchRules.Report(Progress.Districts, ZombieGroup) : [];

    /// <summary>Returns a counter of the living world systems.</summary>
    public int LivingCount(string name)
        => livingCounters.GetValueOrDefault(name);

    private void CountLiving(string name, int amount = 1)
        => livingCounters[name] = livingCounters.GetValueOrDefault(name) + amount;

    private LivingData ToLivingData()
        => new() { Market = market.ToData(), Legendary = legendFound.Order().ToList(), Counters = new Dictionary<string, int>(livingCounters), RaidTypes = raidTypesRepelled.Select(t => t.ToString()).Order().ToList() };

    private void LoadLiving(LivingData? data)
    {
        market.Load(data?.Market);
        legendFound.Clear();
        livingCounters.Clear();
        raidTypesRepelled.Clear();
        if (data == null)
        {
            return;
        }

        legendFound.UnionWith(data.Legendary.Where(ItemCatalogLegendary.Has));
        foreach (KeyValuePair<string, int> pair in data.Counters.Where(c => c.Value > 0))
        {
            livingCounters[pair.Key] = pair.Value;
        }

        foreach (string name in data.RaidTypes)
        {
            if (Enum.TryParse(name, out RaidType type) && type != RaidType.Standard && Enum.IsDefined(type))
            {
                raidTypesRepelled.Add(type);
            }
        }
    }

    /// <summary>Adds the counters of the living world to the stats the feats read (host only).</summary>
    private void AddLivingStats(Dictionary<PlayStat, int> stats)
    {
        stats[PlayStat.RaidTypes] = raidTypesRepelled.Count;
        stats[PlayStat.SpecialRaids] = LivingCount("specialraids");
        stats[PlayStat.Rests] = LivingCount("rests");
        stats[PlayStat.Barters] = LivingCount("barters");
        stats[PlayStat.Strangers] = LivingCount("strangers");
        stats[PlayStat.Legendary] = LegendaryRules.All.Count(Discoveries.HasSeen);
        stats[PlayStat.Standing] = (int)CurrentStanding.Tier;
        stats[PlayStat.OptionalProjects] = BaseProjects.All.Count(p => p.Optional && Campaign.HasProject(p.Id));
        stats[PlayStat.Throws] = LivingCount("throws");
        stats[PlayStat.BleedKills] = LivingCount("bleedkills");
        stats[PlayStat.TrapsSprung] = LivingCount("trapssprung");
        stats[PlayStat.HowlersKilled] = Progress.KindKills.GetValueOrDefault(ZombieKind.Howler);
        stats[PlayStat.RippersKilled] = Progress.KindKills.GetValueOrDefault(ZombieKind.Ripper);
        stats[PlayStat.Recovered] = LivingCount("recovered");
        stats[PlayStat.ProwlersKilled] = Progress.KindKills.GetValueOrDefault(ZombieKind.Prowler);
        stats[PlayStat.SludgeKilled] = Progress.KindKills.GetValueOrDefault(ZombieKind.Sludge);
        stats[PlayStat.NewJobs] = LivingCount("newjobs");
        stats[PlayStat.NewCues] = LivingCount("newcues");
        stats[PlayStat.LurkersKilled] = Progress.KindKills.GetValueOrDefault(ZombieKind.Lurker);
        stats[PlayStat.RottersKilled] = Progress.KindKills.GetValueOrDefault(ZombieKind.Rotter);
        stats[PlayStat.MaulersKilled] = Progress.KindKills.GetValueOrDefault(ZombieKind.Mauler);
        stats[PlayStat.SixthCues] = LivingCount("sixthcues");
        stats[PlayStat.Remedies] = ItemCatalogSixth.RemedyIds.Count(Discoveries.HasSeen);
        stats[PlayStat.PostProjects] = BaseProjects.All.Count(p => p.PostVictory && Campaign.HasProject(p.Id));
        stats[PlayStat.GarrisonRank] = GarrisonRules.Rank(Campaign.HasProject(BaseProjects.Garrison), Progress.Raids);
        stats[PlayStat.SeventhArms] = ItemCatalogSeventh.HeldIds.Count(Discoveries.HasSeen);
        stats[PlayStat.SeventhWear] = ItemCatalogSeventh.ArmorIds.Count(Discoveries.HasSeen);
        stats[PlayStat.SeventhRemedies] = ItemCatalogSeventh.RemedyIds.Count(Discoveries.HasSeen);
        stats[PlayStat.Dressed] = LivingCount("dressed");
        stats[PlayStat.DogTricks] = LivingCount("dogtricks");
        stats[PlayStat.SeventhCues] = LivingCount("seventhcues");
        stats[PlayStat.Visitors] = LivingCount("visitors");
        stats[PlayStat.QuietDays] = LivingCount("quietdays");
        stats[PlayStat.Inspections] = LivingCount("inspections");
        stats[PlayStat.AftermathRaids] = LivingCount("aftermathraids");
        stats[PlayStat.RumorsHeard] = Rumors.Heard.Count;
        stats[PlayStat.Escalation] = EscalationRules.Tier(DayNumber);
        stats[PlayStat.TraderRank] = TraderRank;
        stats[PlayStat.WardenRank] = WardenRank;
        stats[PlayStat.AshenRank] = AshenRank;
        stats[PlayStat.SeventhProjects] = BaseProjects.SeventhIds.Count(Campaign.HasProject);
        stats[PlayStat.SeventhJobs] = LivingCount("seventhjobs");
        stats[PlayStat.SeventhPlaces] = KnownPlaces().Count(p => p.Location.Id is >= 30 and <= 35 && RumorCatalog.Rank(p.Stage) >= 1);
        stats[PlayStat.NinthArms] = ItemCatalogNinth.HeldIds.Count(Discoveries.HasSeen);
        stats[PlayStat.NinthWear] = ItemCatalogNinth.ArmorIds.Count(Discoveries.HasSeen);
        stats[PlayStat.NinthGear] = ItemCatalogNinth.GearIds.Count(Discoveries.HasSeen);
        stats[PlayStat.NinthDishes] = ItemCatalogNinth.DishIds.Count(Discoveries.HasSeen);
        stats[PlayStat.NinthRemedies] = ItemCatalogNinth.RemedyIds.Count(Discoveries.HasSeen);
        stats[PlayStat.Cooked] = LivingCount("cooked");
        stats[PlayStat.Feasts] = LivingCount("feasts");
        stats[PlayStat.Funerals] = LivingCount("funerals");
        stats[PlayStat.Weddings] = LivingCount("weddings");
        stats[PlayStat.SwarmersKilled] = Progress.KindKills.GetValueOrDefault(ZombieKind.Swarmer);
        stats[PlayStat.MiasmasKilled] = Progress.KindKills.GetValueOrDefault(ZombieKind.Miasma);
        stats[PlayStat.JuggernautsKilled] = Progress.KindKills.GetValueOrDefault(ZombieKind.Juggernaut);
        stats[PlayStat.NinthFinds] = LivingCount("ninthfinds");
        stats[PlayStat.NinthCues] = LivingCount("ninthcues");
        stats[PlayStat.NinthJobs] = LivingCount("ninthjobs");
        stats[PlayStat.NinthPlaces] = KnownPlaces().Count(p => p.Location.Id is >= 36 and <= 41 && RumorCatalog.Rank(p.Stage) >= 1);
        stats[PlayStat.NinthProjects] = BaseProjects.NinthIds.Count(Campaign.HasProject);
        stats[PlayStat.TenthFoods] = ItemCatalogTenth.FoodIds.Count(Discoveries.HasSeen);
        stats[PlayStat.TenthTools] = ItemCatalogTenth.ToolIds.Count(Discoveries.HasSeen);
        stats[PlayStat.TenthItems] = ItemCatalogTenth.Ids.Count(Discoveries.HasSeen);
        stats[PlayStat.TenthUsed] = LivingCount("tenthused");
        stats[PlayStat.TenthFinds] = LivingCount("tenthfinds");
        stats[PlayStat.TenthCues] = LivingCount("tenthcues");
        int marks = 0;
        int mech = 0;
        foreach (PlayerActor player in Players.Values)
        {
            SkillSet set = SkillsOf(player.PeerId);
            marks = Math.Max(marks, set.Level(SkillKind.Marksmanship));
            mech = Math.Max(mech, set.Level(SkillKind.Mechanics));
        }

        stats[PlayStat.MarksLevel] = marks;
        stats[PlayStat.MechLevel] = mech;
    }

    // Notes the end of a raid for the feats that count the types.
    private void NoteRaidRepelled(RaidType type)
    {
        if (type != RaidType.Standard)
        {
            raidTypesRepelled.Add(type);
            CountLiving("specialraids");
        }
    }

    // Takes a named weapon out of the world once, returning it as loot when it was not found before.
    private (string Id, int Count)? ClaimLegend(string? id)
        => id != null && legendFound.Add(id) ? (id, 1) : null;

    private void NoteDeal(TradeOffer offer)
    {
        market.Note(offer.Give.Item, offer.Give.Count, 0, DayNumber);
        foreach (TradeStack stack in offer.Ask)
        {
            market.Note(stack.Item, 0, stack.Count, DayNumber);
        }

        CountLiving("barters");
    }

    /// <summary>Returns the offers of a trader for a visit: the base deals, the discount of the contract level, then the day's wobble, scarcity, bulk and standing.</summary>
    private List<TradeOffer> PricedOffers(int visit, District district)
        => TradeMarket.Reprice(ContractRules.Discount(TradePlan.Offers(Seed, visit, district, DayNumber, TraderStock.Chance(Campaign.HasProject(BaseProjects.TradeBoard), SpecialistEffects.SpecialsBonus(HasSpecialist(Specialist.Scout)))), Contracts.Level), Seed, DayNumber, market, CurrentStanding);
}
