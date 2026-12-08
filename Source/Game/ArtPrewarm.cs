namespace Markwardt.ZombieSurvival;

/// <summary>Has the art the game paints lazily ready before it is needed: the zombie sprite sheets of every kind, the survivor sheets for each weapon look and the views of the zones nearest the player. Painting happens on worker threads, a few pieces at a time; the main thread only makes the textures and builds the views, within a small time budget each frame, so the first seconds of play stay smooth and a first zombie or first visit to a zone costs no hitch.</summary>
public sealed partial class ArtPrewarm : Node
{
    /// <summary>How many looks of each zombie kind the game picks from.</summary>
    public static readonly int Variants = 5;

    /// <summary>How many pieces of art paint in the background at once.</summary>
    public static readonly int MaxPainting = 3;

    /// <summary>The milliseconds of main thread work allowed each frame.</summary>
    public static readonly double FrameMilliseconds = 4.0;

    /// <summary>The frame length in seconds above which a frame is left alone, so the prewarm never adds to a hitch.</summary>
    public static readonly double BusyFrame = 0.05;

    private readonly PrewarmQueue queue = new();

    private float wait = 0.3f;

    /// <summary>Creates the prewarm for a world; <paramref name="neighbors"/> are the zones worth building views for.</summary>
    public ArtPrewarm(GameWorld world, SurvivorLook look, IEnumerable<(int Zone, float X)> neighbors)
    {
        foreach ((int zone, float x) in neighbors.Take(4))
        {
            Func<bool> ready = () => true;
            queue.Add(
                () =>
                {
                    ZoneInfo info = world.City.Zones[zone];
                    ready = ArtLibrary.Batch(() =>
                    {
                        if (info.IsRoom)
                        {
                            ArtLibrary.PrepareRoom(info, world.City);
                        }
                        else if (info.IsStreetLike)
                        {
                            world.EnsureView(zone).PrefetchAround(x);
                        }
                    });
                },
                () => ready(),
                () => world.EnsureView(zone).UpdateChunks(x));
        }

        ZombieKind[] common = [ZombieKind.Walker, ZombieKind.Runner, ZombieKind.Brute];
        foreach (ZombieKind kind in common.Concat(Enum.GetValues<ZombieKind>().Where(k => !common.Contains(k))))
        {
            AddZombie(kind, 0);
        }

        foreach (WeaponStyle style in Enum.GetValues<WeaponStyle>())
        {
            queue.Add(() => ArtLibrary.PrepareSurvivor(look, style), () => ArtLibrary.SurvivorReady(look, style), () => ArtLibrary.Survivor(look, style));
        }

        foreach (int variant in Enumerable.Range(1, Variants - 1))
        {
            foreach (ZombieKind kind in common)
            {
                AddZombie(kind, variant);
            }
        }

        foreach (int variant in Enumerable.Range(1, Variants - 1))
        {
            foreach (ZombieKind kind in Enum.GetValues<ZombieKind>().Where(k => !common.Contains(k)))
            {
                AddZombie(kind, variant);
            }
        }
    }

    /// <summary>Gets how many steps are left.</summary>
    public int Remaining => queue.Remaining;

    public override void _Process(double delta)
    {
        wait -= (float)delta;
        if (wait > 0f || delta > BusyFrame)
        {
            return;
        }

        if (queue.Remaining == 0)
        {
            QueueFree();
            return;
        }

        using (StartupTrace.Begin("ArtPrewarm tick"))
        {
            queue.Tick(new BuildBudget(FrameMilliseconds), MaxPainting);
        }
    }

    private void AddZombie(ZombieKind kind, int variant)
        => queue.Add(() => ArtLibrary.PrepareZombie(kind, variant), () => ArtLibrary.ZombieReady(kind, variant), () => ArtLibrary.Zombie(kind, variant));
}
