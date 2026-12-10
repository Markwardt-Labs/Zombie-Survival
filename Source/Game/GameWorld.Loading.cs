namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly LoadSequence load = new();

    private Task<(CityMap City, List<EncounterPlan> Plans)>? cityTask;

    private LoadProgress? cityProgress;

    private CityMap? readyCity;

    /// <summary>The encounters planned on the worker thread beside the city, for the city in <see cref="readyCity"/>.</summary>
    private List<EncounterPlan>? readyPlans;

    private Queue<(string Name, Action Run)>? buildSteps;

    private int buildStepCount;

    private readonly List<(int Peer, string Name, string Look)> pendingJoins = [];

    /// <summary>The frame rate cap while the loading screen shows, so a nearly empty screen does not take a core from the worker threads (most of all with software rendering).</summary>
    private static readonly int loadingFps = 30;

    private int loadingMaxFps = -1;

    /// <summary>Gets the stage the loading screen is at.</summary>
    public LoadStage LoadStage => load.Stage;

    /// <summary>Starts generating the city on a worker thread so the window keeps drawing the loading screen, and starts the art the first frames need painting beside it. The city only depends on the seed, so it is the same one the synchronous <see cref="CityMap.Generate(int, LoadProgress?)"/> makes.</summary>
    private void BeginCityLoad(int seed)
    {
        load.Start();
        if (loadingMaxFps < 0)
        {
            loadingMaxFps = Engine.MaxFps;
            Engine.MaxFps = loadingFps;
        }

        LoadProgress progress = new() { Cooperative = true };
        cityProgress = progress;
        cityTask = WorkerPool.Art.Run(() =>
        {
            CityMap generated = CityMap.Generate(seed, progress);
            generated.ClearStagedBlockers();
            return (generated, generated.PlannedEncounters.ToList());
        });
        ArtLibrary.PrepareGround();
        ArtLibrary.PrepareSurvivor(session.Look, WeaponStyle.None);
        PrepareSounds();
        Hud.ShowConnecting(load.Message);
    }

    /// <summary>Runs while the world is not built: follows the city worker, then sets the world up a slice of the frame at a time so the loading screen keeps moving.</summary>
    private void TickLoading()
    {
        if (load.Stage == LoadStage.Generating && cityTask != null)
        {
            load.ReportGeneration(cityProgress?.Fraction ?? 0f);
            if (cityTask.IsCompleted)
            {
                (readyCity, readyPlans) = cityTask.GetAwaiter().GetResult();
                cityTask = null;
                load.CityReady();
                StartupTrace.Mark("city generated");
                ZoneView.PrefetchAround(readyCity, readyCity.Zones[readyCity.StartZone], readyCity.Start.X);
                if (IsHost)
                {
                    buildSteps = new Queue<(string Name, Action Run)>(BuildSteps(Seed, session.Save, readyCity));
                    buildStepCount = buildSteps.Count;
                }
                else
                {
                    RpcId(1, nameof(RpcJoin), session.PlayerName, session.Look.Encode());
                }
            }
        }
        else if (load.Stage == LoadStage.Building && buildSteps != null)
        {
            BuildBudget budget = new(BuildBudget.FrameMilliseconds * 3);
            while (buildSteps.Count > 0 && (budget.HasTime || buildSteps.Count == buildStepCount))
            {
                (string name, Action run) = buildSteps.Dequeue();
                using (StartupTrace.Begin($"build step {name}"))
                {
                    run();
                }

                load.ReportBuilding(1f - ((float)buildSteps.Count / buildStepCount));
            }

            if (buildSteps.Count == 0)
            {
                buildSteps = null;
                load.WorldBuilt();
                StartupTrace.Mark("world ready");
                HostAnswerJoins();
            }
        }

        if (!load.IsDone)
        {
            string message = load.Stage == LoadStage.Building && !IsHost ? "Joining the game..." : load.Message;
            Hud.ShowLoading(message, load.Progress);
        }
    }

    /// <summary>Runs once the world is built: waits until the stretch of street the screen shows exists, then fades the loading screen out and lets the art prewarm begin.</summary>
    private void TickReveal(bool screenReady)
    {
        if (load.Stage == LoadStage.Revealing && screenReady)
        {
            load.ScreenReady();
            SnapCameraNow();
            RestoreFrameRate();
            Hud.FinishLoading();
            StartupTrace.Mark("screen revealed");
        }
    }

    public override void _ExitTree()
        => RestoreFrameRate();

    private void RestoreFrameRate()
    {
        if (loadingMaxFps >= 0)
        {
            Engine.MaxFps = loadingMaxFps;
            loadingMaxFps = -1;
        }
    }

    /// <summary>Returns the city for a seed: the one already generated in the background when there is one, otherwise a new one made on the spot.</summary>
    private CityMap TakeCity(int seed)
    {
        CityMap city;
        if (readyCity is { } ready && ready.Seed == seed)
        {
            city = ready;
        }
        else
        {
            city = CityMap.Generate(seed);
            city.ClearStagedBlockers();
        }

        readyPlans = ReferenceEquals(city, readyCity) ? readyPlans : null;
        readyCity = null;
        return city;
    }

    /// <summary>Builds the whole world at once on the calling thread, for a client whose welcome arrives after the city is made.</summary>
    private void BuildWorld(int seed, SaveData? save)
    {
        foreach ((string name, Action run) in BuildSteps(seed, save, TakeCity(seed)))
        {
            using (StartupTrace.Begin($"build step {name}"))
            {
                run();
            }
        }

        load.Start();
        load.CityReady();
        load.WorldBuilt();
    }

    /// <summary>Lists the pieces of building the world from a city in the order they must run, each small enough to share a frame with others.</summary>
    private List<(string Name, Action Run)> BuildSteps(int seed, SaveData? save, CityMap city)
    {
        List<(string Name, Action Run)> steps =
        [
            ("city", () =>
            {
                Seed = seed;
                City = city;
                foreach (ZoneInfo zone in City.Zones)
                {
                    zone.DoorShut = id => !Door(id).Passable;
                }
            }),
            ("campaign", InitCampaign),
            ("survivors", InitSurvivors),
            ("safehouses", InitSafehouses),
            ("encounters", InitEncounters),
            ("contracts", InitContracts),
            ("secrets", InitSecrets),
            ("places", InitPlaces),
            ("scenes", InitRoomScenes),
            ("indoor hazards", InitIndoorHazards),
            ("locations", InitLocations),
            ("requests", InitRequests),
            ("hostiles", InitHostiles),
            ("elites", InitElites),
            ("animals", InitAnimals),
            ("foraging", InitForaging),
            ("days", InitDailySites),
        ];
        if (save != null)
        {
            steps.Add(("save", () => ApplySave(save)));
        }

        steps.Add(("player", () =>
        {
            built = true;
            if (IsHost)
            {
                AddLocalPlayer();
                StartHostSystems();
                PlaceRemains();
            }
        }
        ));
        return steps;
    }

    /// <summary>Lets the players who asked to join while the host was still loading in now.</summary>
    private void HostAnswerJoins()
    {
        if (!IsHost)
        {
            return;
        }

        foreach ((int peer, string name, string look) in pendingJoins)
        {
            if (Multiplayer.GetPeers().Contains(peer))
            {
                HostJoin(peer, name, look);
            }
        }

        pendingJoins.Clear();
    }
}
