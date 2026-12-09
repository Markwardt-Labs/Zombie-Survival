namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private int bondKey = int.MinValue;

    private readonly Dictionary<int, (bool Friend, bool Rival)> bondCache = [];

    private IReadOnlyList<(int A, int B, Bond Bond)> bondPairs = [];

    private int lostSeen = -1;

    private float eggCarry;

    private float potatoCarry;

    private float flourCarry;

    private double baseEventBarkUntil;

    private BarkSituation baseEventBark;

    // The bonds of a survivor with the rest of the roster, cached until the roster changes. The same on every machine, since they come from the seed and the roster alone.
    private (bool Friend, bool Rival) BondsOf(SurvivorMember member)
    {
        HashCode key = new();
        key.Add(Seed);
        foreach (SurvivorMember other in Survivors.Members)
        {
            key.Add(other.Id);
            key.Add(other.Personality);
        }

        int current = key.ToHashCode();
        if (current != bondKey)
        {
            bondKey = current;
            bondCache.Clear();
            bondPairs = RelationRules.Pairs(Seed, [.. Survivors.Members.Select(m => (m.Id, TemperamentRules.Of(m.Personality)))]);
            foreach ((int a, int b, Bond bond) in bondPairs)
            {
                foreach (int id in new[] { a, b })
                {
                    (bool friend, bool rival) = bondCache.GetValueOrDefault(id);
                    bondCache[id] = (friend || bond == Bond.Friends, rival || bond == Bond.Rivals);
                }
            }
        }

        return bondCache.GetValueOrDefault(member.Id);
    }

    // The bond between two survivors of the roster, none when they have none.
    private Bond BondBetween(int a, int b)
    {
        BondsOf(Survivors.Members.First());
        (int low, int high) = a < b ? (a, b) : (b, a);
        foreach ((int pa, int pb, Bond bond) in bondPairs)
        {
            if (pa == low && pb == high)
            {
                return bond;
            }
        }

        return Bond.None;
    }

    // What a survivor does at an hour, with the bonds they have shaping their idle time.
    private RoutineActivity RoutineOf(SurvivorMember member, float hour)
    {
        (bool friend, bool rival) = BondsOf(member);
        return ScuffleHolds(member.Id, hour) ? RoutineActivity.Chatting : BaseCrewRules.SpecialistActivity(member.Specialist, RelationRules.Shape(RoutinePlan.Activity(member.Id, member.Role, member.Trade, hour, TemperamentRules.Of(member.Personality)), friend, rival), hour);
    }

    // Notes the sound of a base event, so the survivors in the room speak of it for a while.
    private void NoteBaseEvent(string name)
    {
        BarkSituation? situation = name switch
        {
            "toast" => BarkSituation.Feast,
            "funeralbell" => BarkSituation.Funeral,
            "scuffle" => BarkSituation.Fight,
            "weddingchime" => BarkSituation.Wedding,
            _ => null,
        };
        if (situation is { } chosen)
        {
            baseEventBark = chosen;
            baseEventBarkUntil = playTime + 10.0;
        }

        if (name == "scuffle")
        {
            ArmScuffle();
        }

        BaseDayLook look = name switch
        {
            "toast" => BaseDayLook.Feast,
            "funeralbell" => BaseDayLook.Funeral,
            "weddingchime" => BaseDayLook.Wedding,
            _ => BaseDayLook.None,
        };
        if (look != BaseDayLook.None)
        {
            SetBaseDayLook(look);
        }
    }

    // Rolls the people side of the day at the base once at dawn: a feast, a funeral, a fight or a wedding, which lift the mood and nothing else (host only).
    private void HostNinthDay(int day)
    {
        if (Campaign.Base < 0)
        {
            return;
        }

        int lostNow = Survivors.ToData().Lost.Count;
        bool funeral = lostSeen >= 0 && lostNow > lostSeen;
        lostSeen = lostNow;
        List<SurvivorMember> members = [.. Survivors.Members.Where(m => m.Role != SurvivorRole.Party)];
        if (members.Count == 0)
        {
            return;
        }

        IReadOnlyList<(int A, int B, Bond Bond)> pairs = RelationRules.Pairs(Seed, [.. members.Select(m => (m.Id, TemperamentRules.Of(m.Personality)))]);
        bool wedding = pairs.Any(p => p.Bond == Bond.Friends && RelationRules.WeddingDay(Seed, p.A, p.B) == day);
        bool rivals = pairs.Any(p => p.Bond == Bond.Rivals);
        int dishes = Manor.Stash.Where(s => BaseEventRules.IsDish(s.Key)).Sum(s => s.Value);
        bool table = Campaign.HasProject(BaseProjects.FeastTable);
        float fightFactor = BaseEventRules.FightFactor(Campaign.HasProject(BaseProjects.BunkCurtains), HasSpecialist(Specialist.Demolitions));
        BaseEventKind kind = BaseEventRules.Roll(Seed, day, members.Count, dishes, funeral, wedding, rivals, table, fightFactor);
        if (kind == BaseEventKind.None)
        {
            return;
        }

        BroadcastCue(BaseEventRules.Sound(kind), 0.7f);
        switch (kind)
        {
            case BaseEventKind.Feast:
                CountLiving("feasts");
                break;
            case BaseEventKind.Funeral:
                CountLiving("funerals");
                break;
            case BaseEventKind.Fight:
                CountLiving("fights");
                break;
            default:
                CountLiving("weddings");
                break;
        }

        int relief = BaseEventRules.Relief(kind, Campaign.HasProject(BaseProjects.Memorial), table);
        if (relief > 0 && members.Any(m => m.Missed > 0))
        {
            foreach (SurvivorMember member in members)
            {
                member.Missed = Math.Max(0, member.Missed - relief);
            }

            BroadcastSurvivors();
        }
    }

    // Puts what the hen house, the potato bed and the bake oven made in this harvest into the storage (host only) and returns whether anything went in.
    private bool DepositNinthGoods()
    {
        eggCarry += NinthGoods.Eggs(Campaign.HasProject(BaseProjects.HenHouse));
        potatoCarry += NinthGoods.Potatoes(Campaign.HasProject(BaseProjects.PotatoBed));
        flourCarry += NinthGoods.Flour(Campaign.HasProject(BaseProjects.BakeOven));
        bool stored = false;
        foreach ((string item, int amount) in new[] { ("eggs", (int)eggCarry), ("potatoes", (int)potatoCarry), ("flour", (int)flourCarry) })
        {
            if (amount > 0)
            {
                Manor.Deposit(item, amount);
                stored = true;
            }
        }

        eggCarry -= (int)eggCarry;
        potatoCarry -= (int)potatoCarry;
        flourCarry -= (int)flourCarry;
        return stored;
    }
}
