namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Adds experience to a skill of the local player, for automated runs.</summary>
    public void DebugGrantXp(SkillKind kind, int xp)
        => GrantXp(kind, xp);

    /// <summary>Recruits survivors to the roster with no role, for automated runs. Returns how many joined.</summary>
    public int DebugRecruit(int count)
    {
        int joined = 0;
        foreach (SurvivorEncounter encounter in Encounters.Where(e => !Survivors.HasRecruited(e.Id)).Take(count))
        {
            joined += Survivors.Add(encounter) ? 1 : 0;
        }

        BroadcastSurvivors();
        return joined;
    }

    /// <summary>Opens one request of each of three kinds for the first survivors on the roster, one nearly out of time, for automated runs.</summary>
    public void DebugAddRequests()
    {
        SurvivorMember[] asking = Survivors.Members.Take(3).ToArray();
        BuildingInfo target = City.Buildings.First(b => !b.IsManor && b.Infestation != Infestation.Empty);
        BuildingInfo visit = City.Buildings.First(b => !b.IsManor && b.Id != target.Id);
        SurvivorRequest[] made =
        [
            new() { Kind = RequestKind.Fetch, Item = "beans", Count = 4, Left = 1100f, Total = 1300f, Reward = new Dictionary<string, int> { ["scrap"] = 5, ["battery"] = 2 } },
            new() { Kind = RequestKind.Clear, Building = target.Id, Left = 95f, Total = 1200f, Reward = new Dictionary<string, int> { ["medkit"] = 1, ["bandage"] = 3, ["wire"] = 4 } },
            new() { Kind = RequestKind.Scout, Building = visit.Id, Left = 640f, Total = 1000f, Reward = new Dictionary<string, int> { ["rope"] = 3, ["adrenaline"] = 1 } },
        ];
        for (int i = 0; i < made.Length && i < asking.Length; i++)
        {
            made[i].Id = Requests.TakeId();
            made[i].Member = asking[i].Id;
            made[i].Name = asking[i].Name;
            Requests.Add(made[i]);
        }

        BroadcastRequests();
    }

    /// <summary>Reads notes of each kind straight into the journal, for automated runs.</summary>
    public void DebugReadNotes(params int[] indices)
    {
        foreach (int index in indices)
        {
            int building = NoteCatalog.Get(index).Kind == NoteKind.Map ? NoteRules.MapTarget(Seed, index, Encounters.Where(e => !Survivors.HasRecruited(e.Id)).Select(e => e.Home).ToList()) : -1;
            Journal.Add(index, building);
        }

        Hud.RefreshJournal();
    }
}
