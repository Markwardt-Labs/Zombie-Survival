namespace Markwardt.ZombieSurvival;

/// <summary>The recruited survivors, their roles and what their work is worth. Roles open up as sources connect to the base network.</summary>
public sealed class SurvivorRoster(CampaignState campaign)
{
    /// <summary>The seconds between harvests of a farmer.</summary>
    public static readonly float FarmInterval = 90f;

    /// <summary>The seconds between meals.</summary>
    public static readonly float MealInterval = 180f;

    /// <summary>The health a medic restores each second to each player inside the base.</summary>
    public static readonly float MedicHealPerSecond = 1f;

    /// <summary>The number of missed meals after which a survivor leaves.</summary>
    public static readonly int LeaveAfterMissed = 3;

    /// <summary>The beans the Garden Beds project adds to every harvest, on top of the farmers.</summary>
    public static readonly float GardenBeans = 0.5f;

    /// <summary>The beans the Smokehouse adds to every harvest.</summary>
    public static readonly float SmokehouseBeans = 0.25f;

    /// <summary>The beans the Greenhouse adds to every harvest.</summary>
    public static readonly float GreenhouseBeans = 0.5f;

    /// <summary>How many times more the medics heal with the Infirmary alone, and with the Recovery Ward as well.</summary>
    public static readonly float InfirmaryHealing = 2f;

    /// <summary>How many times the medics heal with the Infirmary and the Recovery Ward.</summary>
    public static readonly float WardHealing = 3f;

    /// <summary>The number of survivors the base holds with no food source.</summary>
    public static readonly int BaseCapacity = 2;

    /// <summary>The extra survivors the base holds once the food source is connected.</summary>
    public static readonly int FoodCapacity = 3;

    /// <summary>The extra survivors the Bunk Room holds.</summary>
    public static readonly int BunkCapacity = 2;

    private static readonly string[] mealOrder = ["beans", "bar", "soda", "water"];

    private readonly List<SurvivorMember> members = [];

    private readonly HashSet<int> recruited = [];

    private readonly HashSet<int> lost = [];

    private readonly HashSet<int> fallen = [];

    public IReadOnlyList<SurvivorMember> Members => members;

    /// <summary>Gets everyone recruited, specialists included. They all eat.</summary>
    public int Count => members.Count;

    /// <summary>Gets the number of regular survivors, which is what the capacity limits.</summary>
    public int RegularCount => members.Count(m => m.Specialist == null);

    /// <summary>Gets the recruited specialists, who are separate from the capacity.</summary>
    public IEnumerable<SurvivorMember> Specialists => members.Where(m => m.Specialist != null);

    /// <summary>Gets the number of recruited specialists.</summary>
    public int SpecialistCount => members.Count(m => m.Specialist != null);

    /// <summary>Gets how many survivors the base can feed: a few to begin with, more with the food source and one per claimed outpost.</summary>
    public int Capacity => BaseCapacity + (campaign.IsConnected(SourceKind.Food) ? FoodCapacity : 0) + campaign.Outposts.Count + (campaign.HasProject(BaseProjects.BunkRoom) ? BunkCapacity : 0);

    public bool IsFull => RegularCount >= Capacity;

    /// <summary>Gets the number of guards at work, a soldier counting double. For the raid system.</summary>
    public int GuardStrength => Total(SurvivorRole.Guard);

    /// <summary>Gets the crafting speed from the crafters at work, a carpenter counting double. For the crafting system.</summary>
    public int CraftSpeed => Total(SurvivorRole.Crafter);

    /// <summary>Gets the engineering level from the engineers at work, a mechanic counting double, plus 2 for an engineer specialist. For the crafting system.</summary>
    public int EngineerLevel => Total(SurvivorRole.Engineer) + (HasSpecialist(Specialist.Engineer) ? SpecialistCatalog.EngineerLevel : 0);

    /// <summary>Gets the beans the farmers and the garden bring in each <see cref="FarmInterval"/>.</summary>
    public int FarmYield => (int)MathF.Round(FarmYieldExact, MidpointRounding.AwayFromZero);

    /// <summary>Gets the beans of each harvest with the extra work of loyal survivors and the Garden Beds project, not rounded.</summary>
    public float FarmYieldExact => Exact(SurvivorRole.Farmer) + (campaign.HasProject(BaseProjects.Garden) ? GardenBeans : 0f) + (campaign.HasProject(BaseProjects.Smokehouse) ? SmokehouseBeans : 0f) + (campaign.HasProject(BaseProjects.Greenhouse) ? GreenhouseBeans : 0f);

    /// <summary>Gets or sets the extra share of work a survivor does, such as 0.25 for the loyal ones. The requests set it.</summary>
    public Func<SurvivorMember, float> LoyaltyBonus { get; set; } = _ => 0f;

    /// <summary>Gets the health each player inside the base regains per second from the medics, doubled by the infirmary.</summary>
    public float MedicHealing => Exact(SurvivorRole.Medic) * MedicHealPerSecond * (campaign.HasProject(BaseProjects.RecoveryWard) ? WardHealing : campaign.HasProject(BaseProjects.Infirmary) ? InfirmaryHealing : 1f);

    /// <summary>Returns whether a trade does double work in a role.</summary>
    public static bool Matches(SurvivorTrade trade, SurvivorRole role)
        => (trade, role) switch
        {
            (SurvivorTrade.Cook or SurvivorTrade.Farmer, SurvivorRole.Farmer) => true,
            (SurvivorTrade.Nurse, SurvivorRole.Medic) => true,
            (SurvivorTrade.Mechanic, SurvivorRole.Engineer) => true,
            (SurvivorTrade.Carpenter, SurvivorRole.Crafter) => true,
            (SurvivorTrade.Soldier, SurvivorRole.Guard) => true,
            (SurvivorTrade.Scout, SurvivorRole.Outpost) => true,
            _ => false,
        };

    /// <summary>Returns whether an encounter was ever recruited.</summary>
    public bool HasRecruited(int id)
        => recruited.Contains(id);

    /// <summary>Returns whether a waiting survivor died before being recruited.</summary>
    public bool IsLost(int id)
        => lost.Contains(id);

    /// <summary>Returns whether an encounter is no longer waiting to be recruited: recruited before or dead.</summary>
    public bool IsGone(int id)
        => recruited.Contains(id) || lost.Contains(id);

    /// <summary>Records that a waiting survivor died. Returns false when they were already recruited or dead. They never return and cannot be recruited.</summary>
    public bool Lose(int id)
        => !recruited.Contains(id) && lost.Add(id);

    /// <summary>Returns whether a person (<see cref="NpcKeys.Of"/>) died.</summary>
    public bool HasFallen(int key)
        => fallen.Contains(key);

    /// <summary>Gets how many people died.</summary>
    public int FallenCount => fallen.Count;

    /// <summary>Records that a person died. Returns false when they were already dead.</summary>
    public bool Fall(int key)
        => fallen.Add(key);

    /// <summary>Returns the survivor with an id, if on the roster.</summary>
    public SurvivorMember? Find(int id)
        => members.FirstOrDefault(m => m.Id == id);

    /// <summary>Returns whether a specialist of a kind is recruited and still here.</summary>
    public bool HasSpecialist(Specialist specialist)
        => members.Any(m => m.Specialist == specialist);

    /// <summary>Adds an encounter to the roster as an idle survivor. Fails when it was recruited before or the base is full; a specialist ignores the capacity.</summary>
    public bool Add(SurvivorEncounter encounter)
    {
        if (IsGone(encounter.Id) || (encounter.Specialist == null && IsFull) || (encounter.Specialist is { } kind && HasSpecialist(kind)))
        {
            return false;
        }

        recruited.Add(encounter.Id);
        members.Add(new SurvivorMember { Id = encounter.Id, Name = encounter.Name, Trade = encounter.Trade, Personality = encounter.Personality, Look = encounter.Look.Encode(), Specialist = encounter.Specialist });
        return true;
    }

    /// <summary>Sends a survivor away. They are never recruited again.</summary>
    public bool Remove(int id)
        => members.RemoveAll(m => m.Id == id) > 0;

    /// <summary>Returns why a role cannot be given to a survivor right now, or null when it can.</summary>
    public string? RoleBlocker(SurvivorRole role, SurvivorMember? member = null, string? leader = null)
        => role switch
        {
            SurvivorRole.Crafter => SourceBlocker(SourceKind.Materials),
            SurvivorRole.Medic => SourceBlocker(SourceKind.Medicine),
            SurvivorRole.Farmer => SourceBlocker(SourceKind.Food),
            SurvivorRole.Engineer => SourceBlocker(SourceKind.Parts),
            SurvivorRole.Outpost => FreeOutposts(member).Any() ? null : "Needs an outpost without a keeper",
            SurvivorRole.Party => leader != null && PartyOf(leader).Count(m => m != member) >= PartyRules.MaxMembers ? $"A party holds {PartyRules.MaxMembers} survivors" : null,
            _ => null,
        };

    /// <summary>Returns whether a survivor is doing their job, which a missing source or outpost stops. A specialist always is.</summary>
    public bool IsWorking(SurvivorMember member)
        => member.Specialist != null
            || member.Role == SurvivorRole.Party
            || (member.Role != SurvivorRole.Idle
            && (member.Role == SurvivorRole.Outpost ? campaign.Outposts.Contains(member.Outpost) : RoleBlocker(member.Role, member) == null));

    /// <summary>Gives a survivor a role if it is open. A survivor sent to an outpost takes the one asked for, or else the first without a keeper.</summary>
    public bool TrySetRole(int id, SurvivorRole role, int outpost = -1, string? leader = null)
    {
        SurvivorMember? member = Find(id);
        if (member == null || member.Specialist != null || (role == SurvivorRole.Party && string.IsNullOrEmpty(leader)) || RoleBlocker(role, member, leader) != null)
        {
            return false;
        }

        List<int> free = FreeOutposts(member).ToList();
        member.Leader = role == SurvivorRole.Party ? leader! : string.Empty;
        member.Role = role;
        member.Outpost = role == SurvivorRole.Outpost ? (free.Contains(outpost) ? outpost : free[0]) : -1;
        return true;
    }

    /// <summary>Returns the next open role after the current one, wrapping around.</summary>
    public SurvivorRole NextRole(SurvivorMember member, string? leader = null)
    {
        if (member.Specialist != null)
        {
            return member.Role;
        }

        int count = Enum.GetValues<SurvivorRole>().Length;
        for (int step = 1; step <= count; step++)
        {
            SurvivorRole role = (SurvivorRole)(((int)member.Role + step) % count);
            if (RoleBlocker(role, member, leader) == null)
            {
                return role;
            }
        }

        return member.Role;
    }

    /// <summary>Returns the next outpost a survivor could keep after the one they keep now.</summary>
    public int NextOutpost(SurvivorMember member)
    {
        List<int> free = FreeOutposts(member).ToList();
        if (free.Count == 0)
        {
            return -1;
        }

        int at = free.IndexOf(member.Outpost);
        return free[(at + 1) % free.Count];
    }

    /// <summary>Returns the claimed outposts a survivor could keep: those with no keeper other than the survivor.</summary>
    public IEnumerable<int> FreeOutposts(SurvivorMember? member)
        => campaign.Outposts.Order().Where(o => members.All(m => m.Role != SurvivorRole.Outpost || m.Outpost != o || m == member));

    /// <summary>Returns the survivors travelling with a player, in the order they joined.</summary>
    public IEnumerable<SurvivorMember> PartyOf(string leader)
        => members.Where(m => m.Role == SurvivorRole.Party && m.Leader == leader).OrderBy(m => m.Id);

    /// <summary>Returns the survivor keeping an outpost, if any.</summary>
    public SurvivorMember? Keeper(int building)
        => members.FirstOrDefault(m => m.Role == SurvivorRole.Outpost && m.Outpost == building);

    /// <summary>Returns whether an outpost has a survivor keeping it.</summary>
    public bool IsManned(int building)
        => campaign.Outposts.Contains(building) && Keeper(building) != null;

    /// <summary>Returns how well an outpost is watched: nothing when empty, one for a survivor and two for a scout.</summary>
    public int OutpostWatch(int building)
        => Keeper(building) is { } keeper && campaign.Outposts.Contains(building) ? Weight(keeper) : 0;

    /// <summary>Returns what a survivor's work counts for: nothing when not working, one, or two in a role that matches the trade.</summary>
    public int Weight(SurvivorMember member)
        => !IsWorking(member) ? 0 : (Matches(member.Trade, member.Role) ? 2 : 1);

    /// <summary>Sends survivors home from outposts that are no longer claimed. Returns whether anything changed.</summary>
    public bool Validate()
    {
        bool changed = false;
        foreach (SurvivorMember member in members.Where(m => m.Role == SurvivorRole.Outpost && !campaign.Outposts.Contains(m.Outpost)))
        {
            member.Role = SurvivorRole.Idle;
            member.Outpost = -1;
            changed = true;
        }

        return changed;
    }

    /// <summary>Feeds the roster from a stash, one item for every two survivors. Those who go hungriest eat first; a survivor leaves after too many missed meals. Foul water makes a fed survivor miss the meal with the given chance.</summary>
    public MealResult Feed(Dictionary<string, int> stash, float sickChance = 0f, Func<float>? roll = null)
    {
        MealResult result = new();
        if (members.Count == 0)
        {
            return result;
        }

        int needed = (members.Count + 1) / 2;
        int taken = 0;
        foreach (string id in mealOrder)
        {
            int take = Math.Min(needed - taken, stash.GetValueOrDefault(id));
            if (take > 0)
            {
                stash[id] -= take;
                result.Eaten[id] = take;
                taken += take;
            }
        }

        int fed = Math.Min(members.Count, taken * 2);
        foreach ((SurvivorMember member, int rank) in members.OrderByDescending(m => m.Missed).Select((m, i) => (m, i)).ToList())
        {
            bool sick = rank < fed && sickChance > 0f && roll != null && roll() < sickChance;
            if (rank < fed && !sick)
            {
                member.Missed = 0;
                member.Sick = false;
            }
            else if (++member.Missed >= LeaveAfterMissed)
            {
                members.Remove(member);
                result.Left.Add(member);
            }
            else if (sick)
            {
                member.Sick = true;
                result.Sick.Add(member);
            }
            else
            {
                member.Sick = false;
                result.Hungry.Add(member);
            }
        }

        return result;
    }

    /// <summary>Returns the saved form.</summary>
    public SurvivorData ToData()
        => new() { Members = members.Select(Copy).ToList(), Recruited = recruited.Order().ToList(), Lost = lost.Order().ToList(), Fallen = fallen.Order().ToList() };

    /// <summary>Replaces the roster with a saved one.</summary>
    public void Load(SurvivorData data)
    {
        members.Clear();
        recruited.Clear();
        lost.Clear();
        fallen.Clear();
        foreach (SurvivorMember member in data.Members)
        {
            members.Add(Copy(member));
            recruited.Add(member.Id);
        }

        foreach (int id in data.Recruited)
        {
            recruited.Add(id);
        }

        foreach (int id in data.Lost)
        {
            lost.Add(id);
        }

        foreach (int key in data.Fallen)
        {
            fallen.Add(key);
        }
    }

    private static SurvivorMember Copy(SurvivorMember member)
        => new() { Id = member.Id, Name = member.Name, Trade = member.Trade, Personality = member.Personality, Look = member.Look, Role = member.Role, Specialist = member.Specialist, Outpost = member.Outpost, Leader = member.Leader, Missed = member.Missed, Sick = member.Sick };

    private string? SourceBlocker(SourceKind kind)
        => campaign.IsConnected(kind) ? null : $"Needs the {SourceCatalog.Of(kind).Name} source connected";

    private int Total(SurvivorRole role)
        => (int)MathF.Round(Exact(role), MidpointRounding.AwayFromZero);

    private float Exact(SurvivorRole role)
        => members.Where(m => m.Role == role).Sum(m => Weight(m) * (1f + LoyaltyBonus(m)));
}
