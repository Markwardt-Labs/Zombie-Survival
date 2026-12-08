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
    };

    private static readonly string[] rushItems = ["bandage", "painkillers", "antiseptic", "beans", "water", "meal", "tourniquet", "chickensoup", "hotcocoa"];

    private static readonly string[][] fetchTiers =
    [
        ["planks", "nails", "scrap", "cloth"],
        ["planks", "nails", "scrap", "wire", "tape", "rope", "quickpatch"],
        ["gears", "wire", "electronics", "sheet", "fittings", "battery", "arrow"],
        ["electronics", "sheet", "gears", "bricks", "battery", "chemicals", "arrow", "pressuredressing"],
    ];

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
        Contract job = new() { Kind = kind, Seed = random.Int(1, 1000000), Total = Days * (kind == ContractKind.Defend ? 3f : kind == ContractKind.Rush ? 0.75f : 2f) };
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
                job.Look = SurvivorLook.Random(random).Encode();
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
            case ContractKind.Rush:
                job.Item = random.Pick(rushItems);
                job.Count = Math.Max(2, (int)MathF.Round((2 + random.Int(0, 3) + (group / 2)) * targets));
                break;
        }

        SetReward(job, group, pay, random);
        return job;
    }

    /// <summary>Returns the kind a hunt marks, from the seed of the job: a brute, and from the third group sometimes a howler or a ripper. It is empty for a brute.</summary>
    public static string HuntTarget(int seed, int group)
    {
        int roll = Math.Abs(seed) % 6;
        return group >= 4 && roll == 0 ? "ripper" : group >= 3 && roll is 1 or 2 ? "howler" : string.Empty;
    }

    /// <summary>Returns the zombie kind a hunt marks.</summary>
    public static ZombieKind HuntKind(Contract job)
        => job.Item switch { "ripper" => ZombieKind.Ripper, "howler" => ZombieKind.Howler, _ => ZombieKind.Brute };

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
        IReadOnlyList<District> options = kind is ContractKind.Survey or ContractKind.Salvage or ContractKind.Recover or ContractKind.Hold
            ? context.Sites.Where(s => s.Value.Count >= (kind == ContractKind.Survey ? 3 : 1)).Select(s => s.Key).Order().ToList()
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
            ContractKind.Rush => [(random.Pick(medicine), random.Int(2, 3)), (random.Pick(materials), random.Int(4, 7)), (ammo, random.Int(6, 12))],
            _ => [(random.Pick(materials), random.Int(6, 11)), (group >= 2 ? "gears" : "scrap", random.Int(2, 5))],
        };
    }
}
