namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly MarketMemory market = new();

    private readonly HashSet<string> legendFound = [];

    private readonly Dictionary<string, int> livingCounters = [];

    private readonly HashSet<RaidType> raidTypesRepelled = [];

    private readonly HashSet<string> sharedFeats = [];

    private readonly HashSet<string> sentFeats = [];

    private bool dressedCounted;

    /// <summary>Gets the local player's record of the deals they made, for the journal.</summary>
    public BarterLog Barter { get; } = new();

    /// <summary>Gets how the people of the city see the players: the reputation, the size of the base and what they have done.</summary>
    public Standing CurrentStanding
        => Contracts == null || Survivors == null || Campaign == null || Elites == null ? Standing.None : new Standing(Contracts.Level, Survivors.Count, Elites.Killed.Count, Progress.Raids, Campaign.Outposts.Count);

    /// <summary>Returns the lines the watchtower reports on the Base page, or nothing while there is none.</summary>
    public IEnumerable<string> WatchReport()
        => Campaign.HasProject(BaseProjects.Watchtower) ? WatchRules.Report(Progress.Districts, ZombieGroup) : [];

    /// <summary>Returns a counter of the living world systems.</summary>
    public int LivingCount(string name)
        => livingCounters.GetValueOrDefault(name);

    private void CountLiving(string name, int amount = 1)
        => livingCounters[name] = livingCounters.GetValueOrDefault(name) + amount;

    private LivingData ToLivingData()
        => new() { Market = market.ToData(), Legendary = legendFound.Order().ToList(), Counters = new Dictionary<string, int>(livingCounters), RaidTypes = raidTypesRepelled.Select(t => t.ToString()).Order().ToList(), Shared = sharedFeats.Order().ToList() };

    private void LoadLiving(LivingData? data)
    {
        market.Load(data?.Market);
        legendFound.Clear();
        livingCounters.Clear();
        raidTypesRepelled.Clear();
        sharedFeats.Clear();
        if (data == null)
        {
            return;
        }

        legendFound.UnionWith(data.Legendary.Where(ItemCatalogLegendary.Has));
        sharedFeats.UnionWith(data.Shared.Where(FeatShareRules.Accepts));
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
        stats[PlayStat.Legendary] = LegendaryRules.All.Count(AnyHeld);
        stats[PlayStat.Standing] = (int)CurrentStanding.Tier;
        stats[PlayStat.OptionalProjects] = BaseProjects.All.Count(p => p.Optional && Campaign.HasProject(p.Id));
        stats[PlayStat.Throws] = LivingCount("throws");
        stats[PlayStat.BleedKills] = LivingCount("bleedkills");
        stats[PlayStat.BombKills] = LivingCount("bombkills");
        stats[PlayStat.Dazed] = LivingCount("dazed");
        stats[PlayStat.Pinned] = LivingCount("pinned");
        stats[PlayStat.LanternsSet] = LivingCount("lanterns");
        stats[PlayStat.Errands] = LivingCount("errands");
        stats[PlayStat.CampfireMeals] = LivingCount("campfiremeals");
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
        stats[PlayStat.Remedies] = ItemCatalogSixth.RemedyIds.Count(AnyHeld);
        stats[PlayStat.PostProjects] = BaseProjects.All.Count(p => p.PostVictory && Campaign.HasProject(p.Id));
        stats[PlayStat.GarrisonRank] = GarrisonRules.Rank(Campaign.HasProject(BaseProjects.Garrison), Progress.Raids);
        stats[PlayStat.SeventhArms] = ItemCatalogSeventh.HeldIds.Count(AnyHeld);
        stats[PlayStat.SeventhWear] = ItemCatalogSeventh.ArmorIds.Count(AnyHeld);
        stats[PlayStat.SeventhRemedies] = ItemCatalogSeventh.RemedyIds.Count(AnyHeld);
        stats[PlayStat.Dressed] = LivingCount("dressed");
        stats[PlayStat.DogTricks] = LivingCount("dogtricks");
        stats[PlayStat.SeventhCues] = LivingCount("seventhcues");
        stats[PlayStat.Visitors] = LivingCount("visitors");
        stats[PlayStat.QuietDays] = LivingCount("quietdays");
        stats[PlayStat.Inspections] = LivingCount("inspections");
        stats[PlayStat.AftermathRaids] = LivingCount("aftermathraids");
        stats[PlayStat.RumorsHeard] = Rumors.Heard.Select(h => FeatShareRules.RumorPrefix + h.Key).Union(sharedFeats.Where(k => k.StartsWith(FeatShareRules.RumorPrefix, StringComparison.Ordinal))).Count();
        stats[PlayStat.Escalation] = EscalationRules.Tier(DayNumber);
        stats[PlayStat.TraderRank] = TraderRank;
        stats[PlayStat.WardenRank] = WardenRank;
        stats[PlayStat.AshenRank] = AshenRank;
        stats[PlayStat.SeventhProjects] = BaseProjects.SeventhIds.Count(Campaign.HasProject);
        stats[PlayStat.SeventhJobs] = LivingCount("seventhjobs");
        stats[PlayStat.SeventhPlaces] = PlacesFound(30, 35);
        stats[PlayStat.NinthArms] = ItemCatalogNinth.HeldIds.Count(AnyHeld);
        stats[PlayStat.NinthWear] = ItemCatalogNinth.ArmorIds.Count(AnyHeld);
        stats[PlayStat.NinthGear] = ItemCatalogNinth.GearIds.Count(AnyHeld);
        stats[PlayStat.NinthDishes] = ItemCatalogNinth.DishIds.Count(AnyHeld);
        stats[PlayStat.NinthRemedies] = ItemCatalogNinth.RemedyIds.Count(AnyHeld);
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
        stats[PlayStat.NinthPlaces] = PlacesFound(36, 41);
        stats[PlayStat.NinthProjects] = BaseProjects.NinthIds.Count(Campaign.HasProject);
        stats[PlayStat.TenthFoods] = ItemCatalogTenth.FoodIds.Count(AnyHeld);
        stats[PlayStat.TenthTools] = ItemCatalogTenth.ToolIds.Count(AnyHeld);
        stats[PlayStat.TenthItems] = ItemCatalogTenth.Ids.Count(AnyHeld);
        stats[PlayStat.TenthUsed] = LivingCount("tenthused");
        stats[PlayStat.TenthFinds] = LivingCount("tenthfinds");
        stats[PlayStat.TenthCues] = LivingCount("tenthcues");
        stats[PlayStat.GardenHarvests] = LivingCount("harvests");
        stats[PlayStat.SupplyCalls] = LivingCount("supplycalls");
        stats[PlayStat.Hauls] = LivingCount("hauls");
        stats[PlayStat.PacksRouted] = LivingCount("packsrouted");
        stats[PlayStat.FeralsFed] = LivingCount("feralsfed");
        stats[PlayStat.DensSearched] = LivingCount("denssearched");
        stats[PlayStat.Keepsakes] = LivingCount("keepsakes");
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

    // Whether any player of this game has held an item.
    private bool AnyHeld(string item)
        => Discoveries.HasSeen(item) || sharedFeats.Contains(item);

    private IEnumerable<string> LocalFoundKeys()
        => KnownPlaces().Where(p => RumorCatalog.Rank(p.Stage) >= 1).Select(p => FeatShareRules.FoundPrefix + p.Location.Key);

    // The special places of a range that any player has found.
    private int PlacesFound(int first, int last)
        => LocalFoundKeys().Union(sharedFeats.Where(k => k.StartsWith(FeatShareRules.FoundPrefix, StringComparison.Ordinal)))
            .Count(k => SpecialCatalog.Find(k[FeatShareRules.FoundPrefix.Length..]) is { } place && place.Id >= first && place.Id <= last);

    // Adds to a counter of a feat from whichever machine the deed was done on.
    private void NoteFeat(string counter)
    {
        if (IsHost)
        {
            CountLiving(counter);
        }
        else
        {
            RpcId(1, nameof(RpcNoteFeat), counter);
        }
    }

    // A client tells the host once about each thing it holds, has heard or has found that a feat counts.
    private void ShareFeats(IEnumerable<string> held)
    {
        if (IsHost)
        {
            return;
        }

        string[] fresh = held.Where(FeatShareRules.CountsHeld).Concat(Rumors.Heard.Select(h => FeatShareRules.RumorPrefix + h.Key)).Concat(LocalFoundKeys()).Where(sentFeats.Add).ToArray();
        if (fresh.Length > 0)
        {
            RpcId(1, nameof(RpcShareFeats), string.Join('|', fresh));
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcShareFeats(string keys)
    {
        if (IsHost && built)
        {
            sharedFeats.UnionWith(keys.Split('|').Take(400).Where(FeatShareRules.Accepts));
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcNoteFeat(string counter)
    {
        if (!IsHost || !built || !FeatShareRules.Counts(counter))
        {
            return;
        }

        if (counter == FeatShareRules.Dressed)
        {
            // Rough weather counts once, however many players dressed for it.
            if (dressedCounted)
            {
                return;
            }

            dressedCounted = true;
        }

        CountLiving(counter);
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
