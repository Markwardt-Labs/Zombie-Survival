namespace Markwardt.ZombieSurvival;

/// <summary>Every bundle lying in the world and the rules of putting things down and picking them up. Bundles never expire; they are merged when close and capped in number. The host owns them.</summary>
public sealed class SpillState
{
    public static readonly int MaxBundles = 48;

    public static readonly int MaxStacks = 40;

    public static readonly float MergeX = 28f;

    public static readonly float MergeY = 14f;

    public static readonly float ReachX = 22f;

    public static readonly float ReachY = 16f;

    /// <summary>The distance the host still accepts a pick up from, since it knows a client's position a little late.</summary>
    public static readonly float HostReach = 64f;

    private readonly List<SpillBundle> bundles = [];

    private int nextId = 1;

    /// <summary>Gets the bundles, the oldest first.</summary>
    public IReadOnlyList<SpillBundle> Bundles => bundles;

    /// <summary>Gets a number that changes with every change, so the pictures know when to follow.</summary>
    public int Version { get; private set; }

    /// <summary>Returns the stacks that hold the given counts of items; unknown ids and empty counts are left out.</summary>
    public static List<ItemStack> Stacks(IEnumerable<(string Id, int Count)> items)
        => [.. items.Where(i => i.Count > 0 && ItemCatalog.Exists(i.Id)).SelectMany(i => ItemCatalog.Get(i.Id).MaxStack > 1 ? [ItemStack.Create(i.Id, i.Count)] : Enumerable.Range(0, i.Count).Select(_ => ItemStack.Create(i.Id)))];

    /// <summary>Returns the stacks that name a known item and hold at least one, for lists read from a save or a peer.</summary>
    public static List<ItemStack> Valid(IEnumerable<ItemStack?>? items)
        => [.. (items ?? []).Where(s => s is { Count: > 0 } && s.Id != null && ItemCatalog.Exists(s.Id)).Select(s => s!)];

    /// <summary>Returns the spot for a bundle: just ahead of the feet where there is room to stand, else at the feet.</summary>
    public static Vector2 Spot(ZoneInfo zone, Vector2 feet, bool facingRight)
    {
        Vector2 ahead = feet + new Vector2(facingRight ? 12f : -12f, 2f);
        return zone.CanStandBody(ahead) ? ahead : feet;
    }

    /// <summary>Returns whether a player at a position can reach a bundle.</summary>
    public static bool Reaches(SpillBundle bundle, Vector2 position)
        => Math.Abs(bundle.X - position.X) <= ReachX && Math.Abs(bundle.Y - position.Y) <= ReachY;

    /// <summary>Returns whether the bag has room for anything in a bundle.</summary>
    public static bool CanTake(SpillBundle bundle, Inventory bag)
        => bundle.Items.Any(s => bag.RoomFor(s.Id) > 0);

    /// <summary>Returns whether the bag has room for all of a bundle.</summary>
    public static bool TakesAll(SpillBundle bundle, Inventory bag)
    {
        Inventory trial = new();
        trial.Load(bag.ToData());
        return bundle.Items.All(s => trial.Put(s) == 0);
    }

    /// <summary>Returns the look of a bundle: that of its kind of item when all are of one kind, else a mixed sack.</summary>
    public static SpillLook LookOf(IReadOnlyList<ItemStack> items)
    {
        List<SpillLook> looks = [.. items.Select(s => s.Id.StartsWith("ammo_", StringComparison.Ordinal) || s.Id is "arrow" or "bolt" or "slingstone" ? SpillLook.Ammo : s.Def.Kind switch
        {
            ItemKind.Food => SpillLook.Food,
            ItemKind.Medicine => SpillLook.Medicine,
            ItemKind.Weapon or ItemKind.Tool => SpillLook.Tools,
            _ => SpillLook.Mixed,
        }).Distinct()];
        return looks.Count == 1 ? looks[0] : SpillLook.Mixed;
    }

    /// <summary>Returns the bundle with an id, or null.</summary>
    public SpillBundle? Find(int id)
        => bundles.Find(b => b.Id == id);

    /// <summary>Puts items down at a spot: into a bundle lying close, else as a new one.</summary>
    public void Drop(int zone, Vector2 at, IReadOnlyList<ItemStack> items)
    {
        if (items.Count == 0)
        {
            return;
        }

        Version++;
        SpillBundle? near = Nearest(zone, at, items, b => Math.Abs(b.X - at.X) <= MergeX && Math.Abs(b.Y - at.Y) <= MergeY);
        if (near == null && bundles.Count >= MaxBundles)
        {
            near = Nearest(zone, at, items, _ => true);
            if (near == null)
            {
                // Only reachable with leftovers in dozens of places at once: the one left lying longest goes.
                bundles.RemoveAt(0);
            }
        }

        if (near == null)
        {
            near = new SpillBundle { Id = nextId++, Zone = zone, X = at.X, Y = at.Y };
            bundles.Add(near);
        }

        foreach (ItemStack item in items)
        {
            Merge(near.Items, item);
        }
    }

    /// <summary>Moves what fits of a bundle into a bag and returns it; the rest stays, and an emptied bundle is gone.</summary>
    public List<ItemStack> Take(int id, Inventory bag)
    {
        SpillBundle? bundle = Find(id);
        List<ItemStack> taken = [];
        if (bundle == null)
        {
            return taken;
        }

        for (int i = 0; i < bundle.Items.Count; i++)
        {
            ItemStack item = bundle.Items[i];
            int left = bag.Put(item);
            if (left < item.Count)
            {
                taken.Add(item with { Count = item.Count - left });
                bundle.Items[i] = item with { Count = left };
            }
        }

        bundle.Items.RemoveAll(s => s.Count <= 0);
        if (bundle.Items.Count == 0)
        {
            bundles.Remove(bundle);
        }

        if (taken.Count > 0)
        {
            Version++;
        }

        return taken;
    }

    /// <summary>Returns a copy of the bundles for the save and the network.</summary>
    public List<SpillBundle> ToData()
        => [.. bundles.Select(b => b with { Items = [.. b.Items] })];

    /// <summary>Replaces the bundles with saved or sent ones, leaving out zones and items that do not exist.</summary>
    public void Load(IEnumerable<SpillBundle>? data, int zones)
    {
        bundles.Clear();
        foreach (SpillBundle bundle in data ?? [])
        {
            List<ItemStack> items = Valid(bundle.Items);
            if (bundle.Zone >= 0 && bundle.Zone < zones && items.Count > 0)
            {
                bundles.Add(bundle with { Items = items });
                nextId = Math.Max(nextId, bundle.Id + 1);
            }
        }

        Version++;
    }

    private SpillBundle? Nearest(int zone, Vector2 at, IReadOnlyList<ItemStack> items, Func<SpillBundle, bool> allowed)
        => bundles.Where(b => b.Zone == zone && b.Items.Count + items.Count <= MaxStacks && allowed(b)).MinBy(b => b.Position.DistanceSquaredTo(at));

    private static void Merge(List<ItemStack> into, ItemStack item)
    {
        int same = item.Def.MaxStack > 1 ? into.FindIndex(s => s.Id == item.Id) : -1;
        if (same >= 0)
        {
            into[same] = into[same] with { Count = into[same].Count + item.Count };
        }
        else
        {
            into.Add(item);
        }
    }
}
