namespace Markwardt.ZombieSurvival;

/// <summary>Writes the board of a day from the seed: three different jobs, the same on every machine for the same seed, day, campaign group and difficulty.</summary>
public static class ContractPlan
{
    /// <summary>Gets the seconds a taken job lasts: two days, three for a defense.</summary>
    public static readonly float Days = DayCycle.DayLength;

    private static readonly Dictionary<ContractKind, int> reputation = new()
    {
        [ContractKind.Clear] = 12,
        [ContractKind.Fetch] = 8,
        [ContractKind.Deliver] = 10,
        [ContractKind.Escort] = 18,
        [ContractKind.Hunt] = 22,
        [ContractKind.Survey] = 10,
        [ContractKind.Defend] = 16,
        [ContractKind.Salvage] = 12,
        [ContractKind.Recover] = 11,
        [ContractKind.Hold] = 14,
        [ContractKind.Sweep] = 15,
        [ContractKind.Rush] = 14,
        [ContractKind.Scout] = 13,
        [ContractKind.Nest] = 20,
        [ContractKind.Strip] = 14,
        [ContractKind.Medevac] = 16,
        [ContractKind.Chaperone] = 20,
        [ContractKind.Patrol] = 12,
        [ContractKind.Bounty] = 24,
        [ContractKind.Resupply] = 9,
        [ContractKind.Stakeout] = 15,
        [ContractKind.Cache] = 13,
        [ContractKind.Canvass] = 11,
        [ContractKind.Cull] = 17,
        [ContractKind.Haul] = 10,
        [ContractKind.Vigil] = 19,
        [ContractKind.Courier] = 13,
        [ContractKind.Reclaim] = 14,
        [ContractKind.RationRun] = 10,
        [ContractKind.SupperRun] = 12,
        [ContractKind.PantryReclaim] = 14,
        [ContractKind.QuietWatch] = 12,
        [ContractKind.KitchenCanvass] = 11,
        [ContractKind.SwarmBounty] = 22,
        [ContractKind.GasBounty] = 24,
        [ContractKind.PlateBounty] = 28,
    };

    private static readonly string[] rushItems = ["bandage", "painkillers", "antiseptic", "beans", "water", "meal", "tourniquet", "chickensoup", "hotcocoa"];

    private static readonly string[][] medevacItems =
    [
        ["bandage", "painkillers", "antiseptic"],
        ["antiseptic", "pressuredressing", "iodine", "painkillers"],
        ["medkit", "iodine", "pressuredressing", "adrenaline", "clottingpowder"],
    ];

    private static readonly string[][] resupplyItems =
    [
        ["beans", "bandage", "water", "bar"],
        ["soup", "bandage", "jerky", "oatcake", "antiseptic"],
        ["meal", "smokedsausage", "yarrowpoultice", "honeycake", "painkillers"],
    ];

    private static readonly string[][] haulItems =
    [
        ["planks", "nails", "scrap"],
        ["planks", "nails", "bricks", "wire"],
        ["sheet", "bricks", "gears", "wire", "fittings"],
        ["sheet", "bricks", "gears", "fittings", "electronics"],
    ];

    private static readonly string[][] fetchTiers =
    [
        ["planks", "nails", "scrap", "cloth"],
        ["planks", "nails", "scrap", "wire", "tape", "rope", "quickpatch"],
        ["gears", "wire", "electronics", "sheet", "fittings", "battery", "arrow"],
        ["electronics", "sheet", "gears", "bricks", "battery", "chemicals", "arrow", "pressuredressing"],
    ];

    private static readonly string[] rations = ["eggs", "potatoes", "flour", "rawbacon", "herbs", "honey"];

    private static readonly string[][] parcels =
    [
        ["bandage", "beans", "water", "painkillers"],
        ["bandage", "antiseptic", "soup", "battery", "iodine"],
        ["antiseptic", "medkit", "meal", "battery", "chickensoup"],
    ];

    /// <summary>Returns the job kinds the world can offer now.</summary>
    public static List<ContractKind> Available(ContractContext context)
    {
        List<ContractKind> kinds = [ContractKind.Fetch];
        if (context.Districts.Count > 0)
        {
            kinds.Add(ContractKind.Clear);
            kinds.Add(ContractKind.Hunt);
        }

        if (context.Sites.Any(s => s.Value.Count >= 3))
        {
            kinds.Add(ContractKind.Survey);
        }

        if (context.Sites.Any(s => s.Value.Count >= 2))
        {
            kinds.Add(ContractKind.Scout);
        }

        if (context.Sites.Any(s => s.Value.Count >= 1))
        {
            kinds.Add(ContractKind.Strip);
        }

        if (context.Districts.Count > 0 && context.Group >= 2)
        {
            kinds.Add(ContractKind.Nest);
        }

        if (context.Sites.Any(s => s.Value.Count >= 3))
        {
            kinds.Add(ContractKind.Patrol);
        }

        if (context.Districts.Count > 0 && context.Group >= 3)
        {
            kinds.Add(ContractKind.Bounty);
        }

        kinds.Add(ContractKind.Resupply);
        if (context.Sites.Any(s => s.Value.Count >= 1))
        {
            kinds.Add(ContractKind.Stakeout);
            kinds.Add(ContractKind.Cache);
        }

        kinds.Add(ContractKind.Haul);
        if (context.Districts.Count > 0 && context.Group >= 2)
        {
            kinds.Add(ContractKind.Cull);
        }

        if (context.Sites.Any(s => s.Value.Count >= 3))
        {
            kinds.Add(ContractKind.Canvass);
        }

        if (context.Group >= 2 && context.Sites.Any(s => s.Value.Count >= 1))
        {
            kinds.Add(ContractKind.Vigil);
            kinds.Add(ContractKind.Reclaim);
        }

        if (context.Outposts.Count > 0)
        {
            kinds.Add(ContractKind.Medevac);
            kinds.Add(ContractKind.Courier);
        }

        if (context.Destinations.Count > 0 && context.Group >= 2)
        {
            kinds.Add(ContractKind.Chaperone);
        }

        if (context.Sites.Any(s => s.Value.Count >= 1))
        {
            kinds.Add(ContractKind.Salvage);
            kinds.Add(ContractKind.Recover);
            kinds.Add(ContractKind.Hold);
        }

        if (context.Districts.Count > 0)
        {
            kinds.Add(ContractKind.Sweep);
        }

        kinds.Add(ContractKind.Rush);
        AddNinth(kinds, context);

        if (context.Outposts.Count > 0)
        {
            kinds.Add(ContractKind.Deliver);
        }

        if (context.Destinations.Count > 0)
        {
            kinds.Add(ContractKind.Escort);
        }

        if (context.CanDefend)
        {
            kinds.Add(ContractKind.Defend);
        }

        return kinds;
    }

    // Adds the kinds of the ninth round that the context allows: kitchen jobs from the second group, the bounties on the new kinds as they unlock.
    private static void AddNinth(List<ContractKind> kinds, ContractContext context)
    {
        kinds.Add(ContractKind.RationRun);
        if (context.Group >= 2 && context.Outposts.Count > 0)
        {
            kinds.Add(ContractKind.SupperRun);
        }

        if (context.Sites.Any(s => s.Value.Count >= 1))
        {
            kinds.Add(ContractKind.QuietWatch);
            if (context.Group >= 2)
            {
                kinds.Add(ContractKind.PantryReclaim);
            }
        }

        if (context.Group >= 2 && context.Sites.Any(s => s.Value.Count >= 3))
        {
            kinds.Add(ContractKind.KitchenCanvass);
        }

        if (context.Districts.Count > 0)
        {
            if (context.Group >= 3)
            {
                kinds.Add(ContractKind.SwarmBounty);
            }

            if (context.Group >= 4)
            {
                kinds.Add(ContractKind.GasBounty);
            }

            if (context.Group >= 5)
            {
                kinds.Add(ContractKind.PlateBounty);
            }
        }
    }

    /// <summary>Returns the three jobs of a day. Ids are given when the board is taken up by the state.</summary>
    public static List<Contract> Board(ContractContext context)
    {
        SeededRandom random = SeededRandom.From(context.Seed, 970, context.Day);
        List<ContractKind> pool = Available(context);
        List<Contract> jobs = [];
        while (jobs.Count < ContractRules.BoardSize && pool.Count > 0)
        {
            int at = random.Weighted(pool.Select(k => k == ContractKind.Defend ? 0.6f : 1f).ToList());
            ContractKind kind = pool[at];
            pool.RemoveAt(at);
            jobs.Add(Create(kind, context, random));
        }

        return jobs;
    }

    /// <summary>Returns a job of a kind with its target and reward.</summary>
    public static Contract Create(ContractKind kind, ContractContext context, SeededRandom random)
    {
        float targets = context.Difficulty switch { DifficultyLevel.Easy => 0.8f, DifficultyLevel.Hard => 1.25f, DifficultyLevel.Nightmare => 1.5f, _ => 1f };
        float pay = context.Difficulty switch { DifficultyLevel.Easy => 0.9f, DifficultyLevel.Hard => 1.2f, DifficultyLevel.Nightmare => 1.45f, _ => 1f };
        int group = Math.Clamp(context.Group, 1, 6);
        Contract job = new() { Kind = kind, Seed = random.Int(1, 1000000), Total = Days * DaysOf(kind, context) };
        job.Left = job.Total;
        job.District = PickDistrict(context, random, kind);
        switch (kind)
        {
            case ContractKind.Clear:
                job.Count = Math.Max(4, (int)MathF.Round((6 + (group * 2) + random.Int(0, 5)) * targets));
                break;
            case ContractKind.Fetch:
                job.Item = random.Pick(fetchTiers[Math.Min(group, fetchTiers.Length) - 1]);
                job.Count = Math.Max(2, (int)MathF.Round((4 + random.Int(0, 5)) * targets));
                break;
            case ContractKind.Deliver:
                job.Item = random.Pick(parcels[Math.Min(group, parcels.Length) - 1]);
                job.Count = random.Int(2, 5);
                job.Building = random.Pick(context.Outposts);
                break;
            case ContractKind.Escort:
                bool female = random.Chance(0.5f);
                job.Person = random.Pick(female ? SurvivorNames.Female : SurvivorNames.Male);
                job.Look = Traveller(SurvivorLook.Random(random)).Encode();
                job.Building = random.Pick(context.Destinations);
                break;
            case ContractKind.Hunt:
                job.Item = HuntTarget(job.Seed, group);
                break;
            case ContractKind.Survey:
                job.Spots = PickSpots(context, job.District, random, 3);
                break;
            case ContractKind.Salvage:
            case ContractKind.Recover:
                job.Spots = PickSpots(context, job.District, random, 1);
                break;
            case ContractKind.Hold:
                job.Spots = PickSpots(context, job.District, random, 1);
                job.Count = Math.Max(30, (int)MathF.Round((40 + (group * 8) + random.Int(0, 20)) * targets));
                break;
            case ContractKind.Sweep:
                job.Count = Math.Max(3, (int)MathF.Round((4 + group + random.Int(0, 4)) * targets));
                break;
            case ContractKind.Scout:
                job.Spots = PickSpots(context, job.District, random, 2);
                break;
            case ContractKind.Nest:
                job.Count = Math.Max(8, (int)MathF.Round((8 + (group * 2) + random.Int(0, 5)) * targets));
                break;
            case ContractKind.Strip:
                job.Spots = PickSpots(context, job.District, random, 1);
                break;
            case ContractKind.Medevac:
                job.Item = random.Pick(medevacItems[Math.Min(group, medevacItems.Length) - 1]);
                job.Count = random.Int(2, 5);
                job.Building = random.Pick(context.Outposts);
                break;
            case ContractKind.Chaperone:
                bool woman = random.Chance(0.5f);
                job.Person = random.Pick(woman ? SurvivorNames.Female : SurvivorNames.Male);
                job.Look = Traveller(SurvivorLook.Random(random)).Encode();
                job.Building = random.Pick(context.Destinations);
                break;
            case ContractKind.Patrol:
                job.Spots = PickSpots(context, job.District, random, 3);
                break;
            case ContractKind.Bounty:
                job.Item = BountyTarget(job.Seed, group);
                break;
            case ContractKind.Resupply:
                job.Item = random.Pick(resupplyItems[Math.Min(group, resupplyItems.Length) - 1]);
                job.Count = Math.Max(2, (int)MathF.Round((3 + random.Int(0, 4)) * targets));
                break;
            case ContractKind.Stakeout:
                job.Spots = PickSpots(context, job.District, random, 1);
                job.Count = Math.Max(60, (int)MathF.Round((75 + (group * 10) + random.Int(0, 25)) * targets));
                break;
            case ContractKind.Cache:
                job.Spots = PickSpots(context, job.District, random, 1);
                break;
            case ContractKind.Canvass:
                job.Spots = PickSpots(context, job.District, random, 3);
                break;
            case ContractKind.Cull:
                job.Count = Math.Max(8, (int)MathF.Round((12 + (group * 3) + random.Int(0, 7)) * targets));
                break;
            case ContractKind.Haul:
                job.Item = random.Pick(haulItems[Math.Min(group, haulItems.Length) - 1]);
                job.Count = Math.Max(6, (int)MathF.Round((9 + random.Int(0, 6)) * targets));
                break;
            case ContractKind.Vigil:
                job.Spots = PickSpots(context, job.District, random, 1);
                job.Count = Math.Max(90, (int)MathF.Round((110 + (group * 12) + random.Int(0, 30)) * targets));
                break;
            case ContractKind.Courier:
                job.Item = random.Pick(parcels[Math.Min(group, parcels.Length) - 1]);
                job.Count = random.Int(1, 3);
                job.Building = random.Pick(context.Outposts);
                break;
            case ContractKind.Reclaim:
                job.Spots = PickSpots(context, job.District, random, 1);
                break;
            case ContractKind.RationRun:
                job.Item = random.Pick(rations);
                job.Count = Math.Max(4, (int)MathF.Round((6 + random.Int(0, 4)) * targets));
                break;
            case ContractKind.SupperRun:
                job.Item = random.Pick(ItemCatalogNinth.DishIds);
                job.Count = random.Int(2, 4);
                job.Building = random.Pick(context.Outposts);
                break;
            case ContractKind.PantryReclaim:
                job.Spots = PickSpots(context, job.District, random, 1);
                break;
            case ContractKind.QuietWatch:
                job.Spots = PickSpots(context, job.District, random, 1);
                job.Count = Math.Max(45, (int)MathF.Round((55 + (group * 6) + random.Int(0, 15)) * targets));
                break;
            case ContractKind.KitchenCanvass:
                job.Spots = PickSpots(context, job.District, random, 3);
                break;
            case ContractKind.SwarmBounty:
                job.Item = "swarmer";
                break;
            case ContractKind.GasBounty:
                job.Item = "miasma";
                break;
            case ContractKind.PlateBounty:
                job.Item = "juggernaut";
                break;
            case ContractKind.Rush:
                job.Item = random.Pick(rushItems);
                job.Count = Math.Max(2, (int)MathF.Round((2 + random.Int(0, 3) + (group / 2)) * targets));
                break;
        }

        SetReward(job, group, pay, random);
        return job;
    }

    /// <summary>Returns the days a job of a kind lasts: two, three for a defense, three quarters for a rush, half a day and a bit for a medicine run, two and a half for a chaperoned walk and a day and a half for a scout. A courier post adds a day to the long jobs.</summary>
    public static float DaysOf(ContractKind kind, ContractContext context)
    {
        float days = kind switch
        {
            ContractKind.Defend => 3f,
            ContractKind.Rush => 0.75f,
            ContractKind.Courier => 0.8f,
            ContractKind.Vigil => 2.5f,
            ContractKind.Medevac => 0.6f,
            ContractKind.Chaperone => 2.5f,
            ContractKind.Scout => 1.5f,
            _ => 2f,
        };

        return kind is ContractKind.Rush or ContractKind.Medevac ? days : days + context.ExtraDays;
    }

    /// <summary>Returns the kind a hunt marks, from the seed of the job: a brute, and from the third group sometimes a howler or a ripper. It is empty for a brute.</summary>
    public static string HuntTarget(int seed, int group)
    {
        int roll = Math.Abs(seed) % 6;
        return group >= 4 && roll == 0 ? "ripper" : group >= 3 && roll is 1 or 2 ? "howler" : string.Empty;
    }

    /// <summary>Returns the zombie kind a bounty marks, from the seed of the job: a lurker, then a rotter from the third group and a mauler from the fourth.</summary>
    public static string BountyTarget(int seed, int group)
    {
        int roll = Math.Abs(seed) % 3;
        return group >= 4 && roll == 0 ? "mauler" : group >= 3 && roll == 1 ? "rotter" : "lurker";
    }

    /// <summary>Returns the zombie kind a hunt marks.</summary>
    public static ZombieKind HuntKind(Contract job)
        => job.Item switch { "ripper" => ZombieKind.Ripper, "howler" => ZombieKind.Howler, "lurker" => ZombieKind.Lurker, "rotter" => ZombieKind.Rotter, "mauler" => ZombieKind.Mauler, "swarmer" => ZombieKind.Swarmer, "miasma" => ZombieKind.Miasma, "juggernaut" => ZombieKind.Juggernaut, _ => ZombieKind.Brute };

    /// <summary>Returns the reward of a job. It grows with the group and the difficulty, and the reputation level of the players adds more at hand in.</summary>
    public static void SetReward(Contract job, int group, float pay, SeededRandom random)
    {
        float scale = (1f + (0.22f * (group - 1))) * pay;
        job.Reputation = (int)MathF.Round(reputation[job.Kind] * (1f + (0.12f * (group - 1))) * pay);
        job.Reward = [];
        foreach ((string item, int amount) in Stacks(job.Kind, group, random))
        {
            job.Reward[item] = Math.Max(1, (int)MathF.Round(amount * scale));
        }
    }

    /// <summary>Returns the reward of a job for a reputation level, with the bonus of the level added.</summary>
    public static Dictionary<string, int> PaidReward(Contract job, int level)
    {
        float bonus = 1f + ContractRules.RewardBonus(level);
        return job.Reward.ToDictionary(r => r.Key, r => Math.Max(1, (int)MathF.Round(r.Value * bonus)));
    }

    private static District PickDistrict(ContractContext context, SeededRandom random, ContractKind kind)
    {
        IReadOnlyList<District> options = kind is ContractKind.PantryReclaim or ContractKind.QuietWatch or ContractKind.KitchenCanvass or ContractKind.Survey or ContractKind.Salvage or ContractKind.Recover or ContractKind.Hold or ContractKind.Scout or ContractKind.Strip or ContractKind.Patrol or ContractKind.Stakeout or ContractKind.Cache or ContractKind.Canvass or ContractKind.Vigil or ContractKind.Reclaim
            ? context.Sites.Where(s => s.Value.Count >= (kind is ContractKind.Survey or ContractKind.Patrol or ContractKind.Canvass ? 3 : kind == ContractKind.Scout ? 2 : 1)).Select(s => s.Key).Order().ToList()
            : context.Districts;
        if (options.Count == 0)
        {
            return District.Suburbs;
        }

        int reach = context.Group + 1;
        return options[random.Weighted(options.Select(d => 1f / (1f + Math.Max(0, (int)d - reach))).ToList())];
    }

    private static List<ContractSpot> PickSpots(ContractContext context, District district, SeededRandom random, int count)
    {
        List<ContractSpot> candidates = [.. context.Sites.GetValueOrDefault(district) ?? []];
        random.Shuffle(candidates);
        List<ContractSpot> picked = [];
        foreach (ContractSpot spot in candidates)
        {
            if (picked.All(p => p.Zone != spot.Zone || Math.Abs(p.X - spot.X) > 700f))
            {
                picked.Add(spot.Copy());
            }

            if (picked.Count == count)
            {
                break;
            }
        }

        foreach (ContractSpot spot in candidates.Where(c => picked.All(p => p.Zone != c.Zone || p.X != c.X)))
        {
            if (picked.Count >= count)
            {
                break;
            }

            picked.Add(spot.Copy());
        }

        return picked;
    }

    private static List<(string Item, int Amount)> Stacks(ContractKind kind, int group, SeededRandom random)
    {
        string[] materials = group <= 1 ? ["planks", "nails", "scrap", "cloth"] : group == 2 ? ["scrap", "wire", "tape", "gears", "nails"] : ["gears", "electronics", "sheet", "wire", "fittings"];
        string[] medicine = group <= 2 ? ["bandage", "painkillers", "antiseptic"] : ["antiseptic", "medkit", "adrenaline", "bandage"];
        string[] food = ["beans", "soup", "jerky", "bar", "meal"];
        string ammo = group <= 2 ? "ammo_9mm" : random.Pick(["ammo_9mm", "ammo_rifle", "ammo_shell", "bolt"]);
        return kind switch
        {
            ContractKind.Clear => [(ammo, random.Int(8, 15)), (random.Pick(medicine), random.Int(1, 3))],
            ContractKind.Fetch => [(random.Pick(materials), random.Int(4, 8)), (random.Pick(food), random.Int(2, 4))],
            ContractKind.Deliver => [(random.Pick(medicine), random.Int(2, 4)), (random.Pick(food), random.Int(2, 4))],
            ContractKind.Escort => [(ammo, random.Int(10, 18)), (random.Pick(medicine), random.Int(2, 4))],
            ContractKind.Hunt => [(group >= 3 ? "adrenaline" : "medkit", 1), (ammo, random.Int(12, 20)), (random.Pick(materials), random.Int(3, 6))],
            ContractKind.Survey => [(random.Pick(materials), random.Int(5, 9)), (random.Pick(food), random.Int(2, 4))],
            ContractKind.Defend => [("sandbags", random.Int(4, 8)), (random.Pick(materials), random.Int(4, 8)), (ammo, random.Int(8, 14))],
            ContractKind.Recover => [(random.Pick(medicine), random.Int(1, 3)), (random.Pick(food), random.Int(2, 4)), (random.Pick(materials), random.Int(2, 5))],
            ContractKind.Hold => [(ammo, random.Int(10, 18)), (random.Pick(materials), random.Int(3, 6))],
            ContractKind.Sweep => [(ammo, random.Int(8, 14)), (random.Pick(medicine), random.Int(1, 3)), ("flare", random.Int(1, 2))],
            ContractKind.Scout => [(random.Pick(materials), random.Int(3, 6)), ("mapfragment", 1), (random.Pick(food), random.Int(1, 3))],
            ContractKind.Nest => [(ammo, random.Int(12, 20)), (random.Pick(medicine), random.Int(2, 3)), ("flare", random.Int(1, 3))],
            ContractKind.Strip => [(group >= 2 ? "gears" : "scrap", random.Int(3, 6)), ("springs", random.Int(1, 3)), (random.Pick(materials), random.Int(2, 5))],
            ContractKind.Medevac => [(random.Pick(food), random.Int(3, 5)), (random.Pick(materials), random.Int(3, 6)), (random.Pick(medicine), random.Int(1, 2))],
            ContractKind.Chaperone => [(ammo, random.Int(12, 20)), (random.Pick(medicine), random.Int(2, 4)), (random.Pick(materials), random.Int(3, 6))],
            ContractKind.Patrol => [(random.Pick(materials), random.Int(4, 8)), (random.Pick(food), random.Int(2, 4)), ("flare", random.Int(1, 2))],
            ContractKind.Bounty => [(group >= 3 ? "pressuredressing" : "bandage", random.Int(2, 4)), (ammo, random.Int(10, 18)), (random.Pick(materials), random.Int(3, 6))],
            ContractKind.Resupply => [(random.Pick(materials), random.Int(4, 8)), (random.Pick(medicine), random.Int(1, 3))],
            ContractKind.Stakeout => [(ammo, random.Int(10, 16)), (random.Pick(food), random.Int(2, 4)), (random.Pick(materials), random.Int(3, 6))],
            ContractKind.Cache => [(random.Pick(medicine), random.Int(1, 3)), (random.Pick(materials), random.Int(3, 6)), (random.Pick(food), random.Int(2, 4))],
            ContractKind.Canvass => [(random.Pick(food), random.Int(2, 4)), (random.Pick(medicine), random.Int(1, 2)), (random.Pick(materials), random.Int(3, 6))],
            ContractKind.Cull => [(ammo, random.Int(14, 24)), (random.Pick(medicine), random.Int(2, 4)), ("flare", random.Int(1, 2))],
            ContractKind.Haul => [(random.Pick(food), random.Int(3, 5)), (ammo, random.Int(6, 12)), (random.Pick(medicine), random.Int(1, 2))],
            ContractKind.Vigil => [(ammo, random.Int(12, 20)), (random.Pick(food), random.Int(3, 5)), (random.Pick(medicine), random.Int(1, 3))],
            ContractKind.Courier => [(random.Pick(food), random.Int(2, 4)), (random.Pick(materials), random.Int(4, 7)), (ammo, random.Int(6, 10))],
            ContractKind.Reclaim => [(random.Pick(materials), random.Int(4, 7)), (random.Pick(medicine), random.Int(1, 3)), (ammo, random.Int(6, 12))],
            ContractKind.RationRun => [(random.Pick(food), random.Int(3, 5)), (random.Pick(materials), random.Int(3, 6)), (random.Pick(medicine), random.Int(1, 2))],
            ContractKind.SupperRun => [(random.Pick(food), random.Int(2, 4)), (random.Pick(medicine), random.Int(1, 3)), (ammo, random.Int(6, 10))],
            ContractKind.PantryReclaim => [(random.Pick(food), random.Int(3, 5)), (random.Pick(materials), random.Int(3, 6)), (random.Pick(medicine), random.Int(1, 2))],
            ContractKind.QuietWatch => [(ammo, random.Int(8, 14)), (random.Pick(food), random.Int(2, 4)), (random.Pick(materials), random.Int(3, 5))],
            ContractKind.KitchenCanvass => [(random.Pick(food), random.Int(3, 5)), (random.Pick(medicine), random.Int(1, 2)), (random.Pick(materials), random.Int(3, 6))],
            ContractKind.SwarmBounty or ContractKind.GasBounty or ContractKind.PlateBounty => [(group >= 3 ? "pressuredressing" : "bandage", random.Int(2, 4)), (ammo, random.Int(10, 18)), (random.Pick(materials), random.Int(3, 6))],
            ContractKind.Rush => [(random.Pick(medicine), random.Int(2, 3)), (random.Pick(materials), random.Int(4, 7)), (ammo, random.Int(6, 12))],
            _ => [(random.Pick(materials), random.Int(6, 11)), (group >= 2 ? "gears" : "scrap", random.Int(2, 5))],
        };
    }

    // The wardrobe has a stream seeded by the look, so the draws of the jobs do not shift.
    private static SurvivorLook Traveller(SurvivorLook person)
        => person.WithWardrobe(SeededRandom.From((person.Shirt * 31) + person.Pant + (person.HairStyle * 997), 724));
}
