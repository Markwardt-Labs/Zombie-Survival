namespace Markwardt.ZombieSurvival;

/// <summary>The stages a world goes through from the start of a new game to the first shown frame.</summary>
public enum LoadStage
{
    /// <summary>Nothing has begun.</summary>
    Idle,

    /// <summary>The city is generated on a worker thread while the loading screen shows.</summary>
    Generating,

    /// <summary>The city is done and the game's systems, the player and the first zone are set up one slice per frame.</summary>
    Building,

    /// <summary>The world is playable and waits for the stretch of street the screen shows to be built, so nothing pops in at the edges when the loading screen goes.</summary>
    Revealing,

    /// <summary>The loading screen is gone.</summary>
    Done,
}

/// <summary>Tracks the loading stages of a world and the progress and message to show for them. A stage can only move forward, one step at a time; a call that does not fit the current stage is ignored.</summary>
public sealed class LoadSequence
{
    private static readonly float generatingShare = 0.7f;

    private static readonly float buildingShare = 0.2f;

    private float generated;

    private float built;

    /// <summary>Gets the current stage.</summary>
    public LoadStage Stage { get; private set; }

    /// <summary>Gets whether loading is over.</summary>
    public bool IsDone => Stage == LoadStage.Done;

    /// <summary>Gets the progress from 0 to 1, which never goes back.</summary>
    public float Progress => Stage switch
    {
        LoadStage.Idle => 0f,
        LoadStage.Generating => generatingShare * generated,
        LoadStage.Building => generatingShare + (buildingShare * built),
        LoadStage.Revealing => generatingShare + buildingShare,
        _ => 1f,
    };

    /// <summary>Gets the text for the loading screen.</summary>
    public string Message => Stage switch
    {
        LoadStage.Generating => "Building the city...",
        LoadStage.Building => "Setting up the survivors...",
        LoadStage.Revealing => "Almost there...",
        _ => string.Empty,
    };

    /// <summary>Begins generating the city.</summary>
    public void Start()
    {
        if (Stage == LoadStage.Idle)
        {
            Stage = LoadStage.Generating;
        }
    }

    /// <summary>Records how far city generation is, from 0 to 1.</summary>
    public void ReportGeneration(float fraction)
    {
        if (Stage == LoadStage.Generating)
        {
            generated = Math.Max(generated, Math.Clamp(fraction, 0f, 1f));
        }
    }

    /// <summary>Records that the city is generated and setting up can begin.</summary>
    public void CityReady()
    {
        if (Stage == LoadStage.Generating)
        {
            generated = 1f;
            Stage = LoadStage.Building;
        }
    }

    /// <summary>Records how far setting up is, from 0 to 1.</summary>
    public void ReportBuilding(float fraction)
    {
        if (Stage == LoadStage.Building)
        {
            built = Math.Max(built, Math.Clamp(fraction, 0f, 1f));
        }
    }

    /// <summary>Records that the world is playable.</summary>
    public void WorldBuilt()
    {
        if (Stage == LoadStage.Building)
        {
            built = 1f;
            Stage = LoadStage.Revealing;
        }
    }

    /// <summary>Records that everything the screen shows is built.</summary>
    public void ScreenReady()
    {
        if (Stage == LoadStage.Revealing)
        {
            Stage = LoadStage.Done;
        }
    }
}
