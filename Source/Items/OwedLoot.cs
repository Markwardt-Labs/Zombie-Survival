namespace Markwardt.ZombieSurvival;

/// <summary>The loot the host has sent to clients that have not yet answered with the bag they ended up with. Should one leave, or the game be saved, before the answer comes, it is counted into the bag the host keeps for them, so it is neither lost nor given twice.</summary>
public sealed class OwedLoot
{
    private readonly Dictionary<int, (int Peer, List<ItemStack> Items)> grants = [];

    private int next;

    /// <summary>Notes loot sent to a client and returns the number their answer carries.</summary>
    public int Add(int peer, List<ItemStack> items)
    {
        grants[++next] = (peer, items);
        return next;
    }

    /// <summary>Takes the answer to a grant; false when that grant was not owed to this client.</summary>
    public bool Settle(int grant, int peer)
        => grants.TryGetValue(grant, out (int Peer, List<ItemStack> Items) due) && due.Peer == peer && grants.Remove(grant);

    /// <summary>Returns a client's bag as last told with everything still owed to them put in, and what of that does not fit.</summary>
    public (InventoryData Bag, List<ItemStack> Over) Applied(int peer, InventoryData? known)
    {
        Inventory bag = new();
        List<ItemStack> over = bag.Load(known ?? new InventoryData());
        foreach (ItemStack stack in grants.Where(g => g.Value.Peer == peer).OrderBy(g => g.Key).SelectMany(g => g.Value.Items))
        {
            int rest = bag.Put(stack);
            if (rest > 0)
            {
                over.Add(stack with { Count = rest });
            }
        }

        return (bag.ToData(), over);
    }

    /// <summary>Drops what was owed to a client, once it has been counted into their saved bag.</summary>
    public void Forget(int peer)
    {
        foreach (int grant in grants.Where(g => g.Value.Peer == peer).Select(g => g.Key).ToList())
        {
            grants.Remove(grant);
        }
    }
}
