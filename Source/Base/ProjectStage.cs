namespace Markwardt.ZombieSurvival;

/// <summary>What the base knows of one project, enough to pick the look of its site: whether it can be built yet, whether the stash holds its cost, whether it is built, and the power and hour it runs by.</summary>
/// <param name="Built">Whether the project is built.</param>
/// <param name="Unlocked">Whether the player has met its requirements and can see it in the list.</param>
/// <param name="Funded">Whether the stash holds the whole cost.</param>
/// <param name="Generator">Whether the generator is built.</param>
/// <param name="Outage">Whether a power outage is on.</param>
/// <param name="Hour">The hour of the day, 0 to 24.</param>
/// <param name="Researching">Whether the laboratory has research running.</param>
public readonly record struct ProjectState(bool Built, bool Unlocked, bool Funded, bool Generator, bool Outage, float Hour, bool Researching);

/// <summary>The pure rules of how far a base project has come, drawn as a staked plot, a pile of stock, the finished prop and the prop at work. Cosmetic only; the stage is derived from state every peer already holds.</summary>
public static class ProjectStage
{
    /// <summary>The stage of a project nobody has met the requirements for: nothing is drawn, so nothing is given away.</summary>
    public static readonly int Hidden = 0;

    /// <summary>The stage of a project that can be built: a staked plot.</summary>
    public static readonly int Staked = 1;

    /// <summary>The stage of a project whose cost is in the stash: the stock piled on the plot.</summary>
    public static readonly int Stocked = 2;

    /// <summary>The stage of a built project.</summary>
    public static readonly int Built = 3;

    /// <summary>The stage of a built project at work: lit, smoking or humming.</summary>
    public static readonly int Working = 4;

    /// <summary>The number of stages.</summary>
    public static readonly int Count = 5;

    private static readonly HashSet<string> powered =
    [
        BaseProjects.Generator, BaseProjects.ElectricFence, BaseProjects.Turret, BaseProjects.RadioRoom, BaseProjects.Laboratory,
        BaseProjects.Floodlights, BaseProjects.CourierPost, BaseProjects.RadioNetwork, BaseProjects.SirenArray, BaseProjects.BeaconTower, BaseProjects.BeaconLink,
    ];

    /// <summary>Returns the stage of a project: 0 hidden, 1 staked, 2 stocked, 3 built and 4 built and at work. A built project is never lower than 3, whatever else is true.</summary>
    public static int Of(string projectId, ProjectState state)
    {
        if (state.Built)
        {
            return Active(projectId, state) && Powered(projectId, state) ? Working : Built;
        }

        if (!state.Unlocked)
        {
            return Hidden;
        }

        return state.Funded ? Stocked : Staked;
    }

    /// <summary>Returns whether a built project is in use at the hour: stoves at the meals, benches and forges in the workday, the laboratory while research runs, the hearth in the evening, everything else around the clock.</summary>
    public static bool Active(string projectId, ProjectState state)
    {
        if (!state.Built)
        {
            return false;
        }

        float hour = state.Hour;
        return projectId switch
        {
            "kitchen" or "hearthroom" => hour is (>= 5.5f and < 8.5f) or (>= 11.5f and < 13.5f) or (>= 17f and < 19.5f),
            "bakeoven" => hour is >= 5f and < 9f,
            "feasttable" => hour is >= 17f and < 20f,
            "workbench" or "forge" or "foundry" or "loom" or "whetstonebench" or "repairrack" or "toolwall" or "salvageyard" or "smokehouse" or "ciderpress" => hour is >= 7f and < 18f,
            "laboratory" => state.Researching,
            "trainingyard" or "trainingdummy" => hour is >= 8f and < 17f,
            "armory" or "heavyarmory" => hour is >= 8f and < 17f,
            "floodlights" or "lanternrack" => hour >= 18f || hour < 6f,
            _ => true,
        };
    }

    /// <summary>Returns whether a built project has what it runs on: a project that needs power is dark in an outage unless the generator is built.</summary>
    public static bool Powered(string projectId, ProjectState state)
        => state.Built && (!NeedsPower(projectId) || !state.Outage || state.Generator);

    /// <summary>Returns whether a project runs on power.</summary>
    public static bool NeedsPower(string projectId)
        => powered.Contains(projectId);

    /// <summary>Returns whether the plot of a project is drawn at all: only once it can be built or is built, so an unknown project is never shown.</summary>
    public static bool Visible(string projectId, ProjectState state)
        => Of(projectId, state) > Hidden;
}
