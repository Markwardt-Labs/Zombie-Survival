namespace Markwardt.ZombieSurvival;

/// <summary>How a simulated roster fared over some hours.</summary>
/// <param name="Members">Everyone on the roster at the start.</param>
/// <param name="Farmers">How many of them farmed.</param>
/// <param name="Left">How many had left by the end because they went hungry.</param>
/// <param name="Stash">The food items left in the stash at the end.</param>
/// <param name="UpkeepPerMinute">The food items the roster eats in a minute.</param>
/// <param name="FarmPerMinute">The food items the farms and the garden bring in a minute.</param>
/// <param name="FirstMissedMinute">The minute of the first missed meal, or null when no meal was ever missed.</param>
public sealed record UpkeepOutcome(int Members, int Farmers, int Left, float Stash, float UpkeepPerMinute, float FarmPerMinute, float? FirstMissedMinute)
{
    /// <summary>Gets whether the roster stayed whole and fed.</summary>
    public bool Sustained => Left == 0 && FirstMissedMinute == null;
}

/// <summary>Models the survivors' food: what a roster eats against what farmers, the garden and the food found in containers bring in, with the real roster rules running the meals and the farms.</summary>
public static class UpkeepModel
{
    /// <summary>The food items a roster starts with in the stash in the simulation, enough for a few meals.</summary>
    public static readonly float StartingStash = 12f;

    /// <summary>The share of containers' food that reaches the stash as beans, bars, soda or water, which is all the roster eats. The rest of the food loot is soup, tea, jerky and the like that players keep for themselves.</summary>
    public static readonly float EdibleShare = 1f;

    /// <summary>The share of survivors whose trade is farmer or cook, who count double at the farm.</summary>
    public static readonly float MatchingShare = 2f / 7f;

    /// <summary>The minutes of play per simulated step.</summary>
    private static readonly float step = 0.5f;

    /// <summary>Returns the food items a roster of a size eats in a minute.</summary>
    public static float UpkeepPerMinute(int members)
        => (members + 1) / 2 * 60f / SurvivorRoster.MealInterval;

    /// <summary>Returns the beans the farmers and the garden bring in per minute on average: a farmer counts double when their trade is farmer or cook, two in seven.</summary>
    public static float FarmPerMinute(int farmers, bool garden)
        => ((farmers * (1f + MatchingShare)) + (garden ? SurvivorRoster.GardenBeans : 0f)) * 60f / SurvivorRoster.FarmInterval;

    /// <summary>Returns how many farmers a roster needs to feed itself from the farms and the garden alone.</summary>
    public static int FarmersNeeded(int members, bool garden)
    {
        int farmers = 0;
        while (FarmPerMinute(farmers, garden) < UpkeepPerMinute(members))
        {
            farmers++;
        }

        return farmers;
    }

    /// <summary>Returns the roster of a base in the late game: every place the food source gives and one survivor per outpost claimed, plus the four specialists.</summary>
    public static int FullRoster(int outposts = 6)
        => SurvivorRoster.BaseCapacity + SurvivorRoster.FoodCapacity + outposts + 4;

    /// <summary>Returns the food per minute that the containers of the city bring in for a looter, from the beans, bars, soda and water found, when the looter spends a share of their time on it.</summary>
    public static float LootFoodPerMinute(LootSurvey survey, float share)
        => survey.Districts.Values.Where(d => RouteModel.GroupOf(d.District) <= 2).Average(d => RouteModel.SearchesPerMinute(d) * new[] { "beans", "bar", "soda", "water" }.Sum(i => d.PerSearch.GetValueOrDefault(i))) * share * EdibleShare;

    /// <summary>Runs a roster for some minutes with the real roster rules: farmers harvest every farm interval, everyone eats every meal interval, and food found in containers arrives at a steady rate.</summary>
    public static UpkeepOutcome Simulate(int regular, int specialists, int farmers, bool garden, float lootPerMinute, float minutes, int rotation = 0)
    {
        (SurvivorRoster roster, CampaignState campaign) = MakeRoster(Math.Max(0, regular - SurvivorRoster.BaseCapacity - SurvivorRoster.FoodCapacity));
        SurvivorTrade[] trades = Enum.GetValues<SurvivorTrade>();
        for (int i = 0; i < regular + specialists; i++)
        {
            Specialist? specialist = i >= regular ? (Specialist)(i - regular) : null;
            if (specialist != null && roster.HasSpecialist(specialist.Value))
            {
                continue;
            }

            roster.Add(new SurvivorEncounter { Id = i + 1, Zone = 0, Position = Vector2.Zero, Name = $"Person{i}", Trade = trades[(i + rotation) % trades.Length], Personality = string.Empty, Look = new SurvivorLook(), Cost = [], Specialist = specialist });
        }

        int farming = 0;
        foreach (SurvivorMember member in roster.Members.Where(m => m.Specialist == null).OrderBy(m => m.Id))
        {
            if (farming < farmers && roster.TrySetRole(member.Id, SurvivorRole.Farmer))
            {
                farming++;
            }
        }

        if (garden)
        {
            campaign.AddProject(BaseProjects.Garden);
        }

        int members = roster.Count;
        Dictionary<string, int> stash = new() { ["beans"] = (int)StartingStash };
        float loot = 0f;
        float farmTimer = 0f;
        float mealTimer = 0f;
        float farmCarry = 0f;
        float? firstMissed = null;
        for (float minute = 0f; minute < minutes; minute += step)
        {
            loot += lootPerMinute * step;
            int found = (int)loot;
            loot -= found;
            stash["beans"] += found;
            farmTimer += step * 60f;
            if (farmTimer >= SurvivorRoster.FarmInterval)
            {
                farmTimer -= SurvivorRoster.FarmInterval;
                farmCarry += roster.FarmYieldExact;
                int yield = (int)farmCarry;
                farmCarry -= yield;
                stash["beans"] += yield;
            }

            mealTimer += step * 60f;
            if (mealTimer >= SurvivorRoster.MealInterval)
            {
                mealTimer -= SurvivorRoster.MealInterval;
                MealResult meals = roster.Feed(stash);
                if (firstMissed == null && (meals.Hungry.Count > 0 || meals.Left.Count > 0))
                {
                    firstMissed = minute;
                }
            }
        }

        return new UpkeepOutcome(members, farming, members - roster.Count, stash.Values.Sum(), UpkeepPerMinute(members), roster.FarmYieldExact * 60f / SurvivorRoster.FarmInterval, firstMissed);
    }

    /// <summary>Runs the roster once for each way the trades can line up with the places in it, and returns the worst outcome: the most survivors gone, then the earliest hunger. A roster that holds in the worst line up holds whatever the trades are.</summary>
    public static UpkeepOutcome SimulateWorst(int regular, int specialists, int farmers, bool garden, float lootPerMinute, float minutes)
        => Enumerable.Range(0, Enum.GetValues<SurvivorTrade>().Length)
            .Select(r => Simulate(regular, specialists, farmers, garden, lootPerMinute, minutes, r))
            .OrderByDescending(o => o.Left).ThenBy(o => o.FirstMissedMinute ?? float.MaxValue).ThenBy(o => o.Stash).First();

    private static (SurvivorRoster Roster, CampaignState Campaign) MakeRoster(int outposts)
    {
        List<Vector2> points = [Vector2.Zero, new Vector2(100f, 0f)];
        for (int i = 0; i < outposts; i++)
        {
            points.Add(new Vector2(200f + (100f * i), 0f));
        }

        CampaignState campaign = new(new Dictionary<SourceKind, int> { [SourceKind.Food] = 1 }, id => points[id]);
        campaign.SetBase(0);
        for (int i = 0; i < outposts; i++)
        {
            campaign.AddOutpost(2 + i);
        }

        return (new SurvivorRoster(campaign), campaign);
    }
}
