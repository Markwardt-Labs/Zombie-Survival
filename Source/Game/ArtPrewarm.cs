namespace Markwardt.ZombieSurvival;

/// <summary>Builds the art the game paints lazily before it is needed, one piece at a time in the first seconds after the world is ready: the zombie sprite sheets of every kind, the survivor sheets for each weapon look and the views of the zones nearest the player. Without it the first zombie of each kind and the first visit to a zone cost a hitch of up to half a second in the middle of play.</summary>
public sealed partial class ArtPrewarm : Node
{
    /// <summary>How many looks of each zombie kind the game picks from.</summary>
    public static readonly int Variants = 5;

    /// <summary>The seconds between two steps, so each hitch stands alone.</summary>
    public static readonly float Spacing = 0.12f;

    private readonly Queue<Action> steps = [];

    private float wait = 1.5f;

    private bool ranLast;

    /// <summary>Creates the prewarm for a world; <paramref name="neighbors"/> are the zones worth building views for.</summary>
    public ArtPrewarm(GameWorld world, SurvivorLook look, IEnumerable<(int Zone, float X)> neighbors)
    {
        foreach ((int zone, float x) in neighbors.Take(4))
        {
            steps.Enqueue(() => world.EnsureView(zone).UpdateChunks(x));
        }

        ZombieKind[] common = [ZombieKind.Walker, ZombieKind.Runner, ZombieKind.Brute];
        foreach (ZombieKind kind in common.Concat(Enum.GetValues<ZombieKind>().Where(k => !common.Contains(k))))
        {
            steps.Enqueue(() => ArtLibrary.Zombie(kind, 0));
        }

        foreach (WeaponStyle style in Enum.GetValues<WeaponStyle>())
        {
            steps.Enqueue(() => ArtLibrary.Survivor(look, style));
        }

        foreach (int variant in Enumerable.Range(1, Variants - 1))
        {
            foreach (ZombieKind kind in common)
            {
                steps.Enqueue(() => ArtLibrary.Zombie(kind, variant));
            }
        }

        foreach (int variant in Enumerable.Range(1, Variants - 1))
        {
            foreach (ZombieKind kind in Enum.GetValues<ZombieKind>().Where(k => !common.Contains(k)))
            {
                steps.Enqueue(() => ArtLibrary.Zombie(kind, variant));
            }
        }
    }

    /// <summary>Gets how many steps are left.</summary>
    public int Remaining => steps.Count;

    public override void _Process(double delta)
    {
        wait -= (float)delta;
        if (wait > 0f)
        {
            return;
        }

        if (steps.Count == 0)
        {
            QueueFree();
            return;
        }

        bool busy = !ranLast && delta > 0.04;
        ranLast = false;
        if (busy)
        {
            wait = 0.4f;
            return;
        }

        steps.Dequeue()();
        ranLast = true;
        wait = Spacing;
    }
}
