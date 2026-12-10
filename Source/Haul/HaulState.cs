namespace Markwardt.ZombieSurvival;

/// <summary>The handcarts and salvage piles of the city. The host changes them and tells everyone; they are saved with the game.</summary>
public sealed class HaulState
{
    private readonly List<Cart> carts = [];

    private readonly List<SalvagePile> piles = [];

    /// <summary>Gets whether the carts and piles have been set out.</summary>
    public bool Planned { get; private set; }

    public IReadOnlyList<Cart> Carts => carts;

    public IReadOnlyList<SalvagePile> Piles => piles;

    /// <summary>Returns the cart with a number, or null.</summary>
    public Cart? Cart(int id)
        => carts.FirstOrDefault(c => c.Id == id);

    /// <summary>Returns the pile with a number, or null.</summary>
    public SalvagePile? Pile(int id)
        => piles.FirstOrDefault(p => p.Id == id);

    /// <summary>Returns the cart a peer holds, or null.</summary>
    public Cart? HeldBy(int peer)
        => peer == 0 ? null : carts.FirstOrDefault(c => c.Pusher == peer);

    /// <summary>Puts the planned carts and piles into an empty city.</summary>
    public void SetOut(IEnumerable<(int Zone, Vector2 Position)> cartSpots, IEnumerable<(int Zone, Vector2 Position, SalvageKind Kind)> pileSpots)
    {
        carts.Clear();
        piles.Clear();
        carts.AddRange(cartSpots.Select((s, i) => new Cart { Id = i + 1, Zone = s.Zone, Position = s.Position }));
        piles.AddRange(pileSpots.Select((s, i) => new SalvagePile { Id = i + 1, Zone = s.Zone, Position = s.Position, Kind = s.Kind }));
        Planned = true;
    }

    /// <summary>Gives a free cart to a peer who holds none; returns whether it was given.</summary>
    public bool Grab(int id, int peer)
    {
        if (peer == 0 || HeldBy(peer) != null || Cart(id) is not { Pusher: 0 } cart)
        {
            return false;
        }

        cart.Pusher = peer;
        return true;
    }

    /// <summary>Sets down the cart a peer holds at a place; returns whether they held one.</summary>
    public bool Release(int peer, int zone, Vector2 position, bool facingRight)
    {
        if (HeldBy(peer) is not { } cart)
        {
            return false;
        }

        cart.Pusher = 0;
        cart.Zone = zone;
        cart.Position = position;
        cart.FacingRight = facingRight;
        return true;
    }

    /// <summary>Moves the goods of a pile onto a cart with room beside it; returns whether they moved.</summary>
    public bool Heave(int cartId, int pileId, double now)
    {
        if (Cart(cartId) is not { Room: true } cart || Pile(pileId) is not { Present: true } pile || cart.Zone != pile.Zone || cart.Position.DistanceTo(pile.Position) > HaulRules.LoadRange)
        {
            return false;
        }

        cart.Loads.Add(pile.Kind);
        pile.ReturnsAt = now + HaulRules.RefillSeconds;
        pile.Taken++;
        return true;
    }

    /// <summary>Takes every load off a cart and returns them.</summary>
    public IReadOnlyList<SalvageKind> Unload(int cartId)
    {
        if (Cart(cartId) is not { Loads.Count: > 0 } cart)
        {
            return [];
        }

        List<SalvageKind> taken = [.. cart.Loads];
        cart.Loads.Clear();
        return taken;
    }

    /// <summary>Takes the top load off a cart, or returns null when it is empty.</summary>
    public SalvageKind? TakeTop(int cartId)
    {
        if (Cart(cartId) is not { Loads.Count: > 0 } cart)
        {
            return null;
        }

        SalvageKind kind = cart.Loads[^1];
        cart.Loads.RemoveAt(cart.Loads.Count - 1);
        return kind;
    }

    /// <summary>Brings back piles whose time has come, with new goods drawn by the caller; returns whether any did.</summary>
    public bool Refill(double now, Func<SalvagePile, SalvageKind> next)
    {
        bool changed = false;
        foreach (SalvagePile pile in piles.Where(p => !p.Present && now >= p.ReturnsAt))
        {
            pile.ReturnsAt = 0.0;
            pile.Kind = next(pile);
            changed = true;
        }

        return changed;
    }

    /// <summary>Returns the saved or synced form.</summary>
    public HaulData ToData()
        => new()
        {
            Planned = Planned,
            Carts = carts.Select(c => new CartSave { Id = c.Id, Zone = c.Zone, X = c.Position.X, Y = c.Position.Y, Right = c.FacingRight, Loads = c.Loads.Select(l => (int)l).ToList(), Pusher = c.Pusher }).ToList(),
            Piles = piles.Select(p => new PileSave { Id = p.Id, Zone = p.Zone, X = p.Position.X, Y = p.Position.Y, Kind = (int)p.Kind, ReturnsAt = p.ReturnsAt, Taken = p.Taken }).ToList(),
        };

    /// <summary>Takes over saved or synced state, leaving out anything in zones the city does not have. A save carries nobody at the handles.</summary>
    public void Load(HaulData data, int zones, bool synced = false)
    {
        carts.Clear();
        piles.Clear();
        Planned = data.Planned;
        foreach (CartSave save in data.Carts.Where(c => c.Zone >= 0 && c.Zone < zones))
        {
            Cart cart = new() { Id = save.Id, Zone = save.Zone, Position = new Vector2(save.X, save.Y), FacingRight = save.Right, Pusher = synced ? save.Pusher : 0 };
            cart.Loads.AddRange(save.Loads.Where(l => Enum.IsDefined((SalvageKind)l)).Take(HaulRules.Capacity).Select(l => (SalvageKind)l));
            carts.Add(cart);
        }

        foreach (PileSave save in data.Piles.Where(p => p.Zone >= 0 && p.Zone < zones && Enum.IsDefined((SalvageKind)p.Kind)))
        {
            piles.Add(new SalvagePile { Id = save.Id, Zone = save.Zone, Position = new Vector2(save.X, save.Y), Kind = (SalvageKind)save.Kind, ReturnsAt = save.ReturnsAt, Taken = save.Taken });
        }
    }
}
