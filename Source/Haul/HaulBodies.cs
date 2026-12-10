namespace Markwardt.ZombieSurvival;

/// <summary>Keeps the ground that standing handcarts and heaped salvage block among the blockers of their zones, so they stop people and the sight of the dead as other large things do. Every machine keeps its own from the synced <see cref="HaulState"/>.</summary>
public sealed class HaulBodies
{
    private readonly Dictionary<(bool Pile, int Id), (int Zone, Rect2 Body)> placed = [];

    /// <summary>Returns the ground a zone has under the carts and heaps standing in it now.</summary>
    public IEnumerable<Rect2> In(int zone)
        => placed.Values.Where(p => p.Zone == zone).Select(p => p.Body);

    /// <summary>Adds, moves and takes away blockers to match the carts and piles, and tells which zones changed.</summary>
    public void Apply(IReadOnlyList<ZoneInfo> zones, HaulState haul, Action<int> changed)
    {
        Dictionary<(bool Pile, int Id), (int Zone, Rect2 Body)> wanted = [];
        foreach (Cart cart in haul.Carts.Where(c => c.Pusher == 0 && HaulRules.Solid(zones[c.Zone], c.Position)))
        {
            wanted[(false, cart.Id)] = (cart.Zone, HaulRules.CartBody(cart.Position));
        }

        foreach (SalvagePile pile in haul.Piles.Where(p => p.Present && HaulRules.Solid(zones[p.Zone], p.Position)))
        {
            wanted[(true, pile.Id)] = (pile.Zone, HaulRules.PileBody(pile.Position));
        }

        foreach (((bool Pile, int Id) key, (int Zone, Rect2 Body) old) in placed.ToList())
        {
            if (!wanted.TryGetValue(key, out (int Zone, Rect2 Body) now) || now != old)
            {
                zones[old.Zone].Blockers.Remove(old.Body);
                placed.Remove(key);
                changed(old.Zone);
            }
        }

        foreach (((bool Pile, int Id) key, (int Zone, Rect2 Body) now) in wanted)
        {
            if (placed.TryAdd(key, now))
            {
                zones[now.Zone].Blockers.Add(now.Body);
                changed(now.Zone);
            }
        }
    }
}
