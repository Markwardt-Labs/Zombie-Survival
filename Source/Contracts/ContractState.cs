namespace Markwardt.ZombieSurvival;

/// <summary>The board of the day, the jobs taken and the reputation of the players. The host decides, every machine mirrors.</summary>
public sealed class ContractState
{
    private readonly List<Contract> offers = [];

    private readonly List<Contract> active = [];

    /// <summary>Gets the jobs on the board now.</summary>
    public IReadOnlyList<Contract> Offers => offers;

    /// <summary>Gets the jobs that were taken.</summary>
    public IReadOnlyList<Contract> Active => active;

    /// <summary>Gets the number of the day the board was written for, or minus one.</summary>
    public int Day { get; private set; } = -1;

    /// <summary>Gets the reputation points earned.</summary>
    public int Reputation { get; private set; }

    /// <summary>Gets how many jobs were handed in.</summary>
    public int Completed { get; private set; }

    /// <summary>Gets how many jobs were given up.</summary>
    public int Abandoned { get; private set; }

    /// <summary>Gets how many jobs ran out of time.</summary>
    public int Failed { get; private set; }

    /// <summary>Gets the number the next job gets.</summary>
    public int NextId { get; private set; } = 1;

    /// <summary>Gets the reputation level, from 1 to 10.</summary>
    public int Level => ContractRules.LevelOf(Reputation);

    /// <summary>Gets whether no more jobs may be taken.</summary>
    public bool Full => active.Count >= Slots;

    /// <summary>Gets or sets how many jobs may be taken at once; the host raises it with a courier post.</summary>
    public int Slots { get; set; } = ContractRules.MaxActive;

    /// <summary>Returns the job with an id, taken or on the board.</summary>
    public Contract? Find(int id)
        => active.FirstOrDefault(c => c.Id == id) ?? offers.FirstOrDefault(c => c.Id == id);

    /// <summary>Returns the taken job with an id.</summary>
    public Contract? FindActive(int id)
        => active.FirstOrDefault(c => c.Id == id);

    /// <summary>Takes the numbers for a new board and replaces the offers of the day.</summary>
    public void NewBoard(int day, IEnumerable<Contract> jobs)
    {
        Day = day;
        offers.Clear();
        foreach (Contract job in jobs)
        {
            job.Id = NextId++;
            offers.Add(job);
        }
    }

    /// <summary>Takes a job off the board; returns it, or null when it is not there or the player has too many.</summary>
    public Contract? Accept(int id)
    {
        Contract? job = offers.FirstOrDefault(c => c.Id == id);
        if (job == null || Full)
        {
            return null;
        }

        offers.Remove(job);
        active.Add(job);
        return job;
    }

    /// <summary>Gives a taken job up. Nothing is lost but the job.</summary>
    public bool Abandon(int id)
    {
        Contract? job = FindActive(id);
        if (job == null)
        {
            return false;
        }

        active.Remove(job);
        Abandoned++;
        return true;
    }

    /// <summary>Lets a taken job run out.</summary>
    public void Fail(Contract job)
    {
        if (active.Remove(job))
        {
            Failed++;
        }
    }

    /// <summary>Finishes a taken job and adds its reputation; returns whether the player reached a new level.</summary>
    public bool Complete(Contract job)
    {
        if (!active.Remove(job))
        {
            return false;
        }

        int before = Level;
        Completed++;
        Reputation += job.Reputation;
        return Level > before;
    }

    /// <summary>Adds reputation points that did not come from a job, such as a favour told in a talk.</summary>
    public void AddReputation(int points)
        => Reputation = Math.Max(0, Reputation + points);

    /// <summary>Counts the time down on every taken job.</summary>
    public void Tick(float dt)
    {
        foreach (Contract job in active)
        {
            job.Left = Math.Max(0f, job.Left - dt);
        }
    }

    /// <summary>Returns the saved form.</summary>
    public ContractData ToData()
        => new() { Day = Day, Offers = offers.Select(c => c.Copy()).ToList(), Active = active.Select(c => c.Copy()).ToList(), Reputation = Reputation, Completed = Completed, Abandoned = Abandoned, Failed = Failed, NextId = NextId };

    /// <summary>Replaces everything with a saved state.</summary>
    public void Load(ContractData data)
    {
        offers.Clear();
        active.Clear();
        offers.AddRange(data.Offers.Select(c => c.Copy()));
        active.AddRange(data.Active.Select(c => c.Copy()));
        Day = data.Day;
        Reputation = Math.Max(0, data.Reputation);
        Completed = data.Completed;
        Abandoned = data.Abandoned;
        Failed = data.Failed;
        NextId = Math.Max(data.NextId, offers.Concat(active).Select(c => c.Id + 1).DefaultIfEmpty(1).Max());
    }
}
