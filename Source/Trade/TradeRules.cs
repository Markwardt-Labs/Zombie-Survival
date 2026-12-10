namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of the wandering trader: when they come, where they stand, who they are and whether a deal can be made.</summary>
public static class TradeRules
{
    /// <summary>How long a trader stays in a street.</summary>
    public static readonly float VisitSeconds = 360f;

    /// <summary>The last seconds of a stay, in which the trader ties up their bundles to leave.</summary>
    public static readonly float ClosingSeconds = 60f;

    /// <summary>The shortest time from the start of one visit to the start of the next.</summary>
    public static readonly float MinStartGap = 720f;

    /// <summary>The longest time from the start of one visit to the start of the next.</summary>
    public static readonly float MaxStartGap = 1200f;

    /// <summary>The distance within which a zombie stops the trader trading.</summary>
    public static readonly float ZombieRadius = 300f;

    /// <summary>The seconds before the host looks again for a street when nobody is in one.</summary>
    public static readonly float RetrySeconds = 10f;

    /// <summary>The accessory value of the trader hat, drawn by <c>FigureRenderer.DrawTraderAccessory</c>.</summary>
    public static readonly int HatAccessory = 5;

    /// <summary>How near in x and y a player must stand to talk to the trader.</summary>
    public static readonly Vector2 TalkReach = new(46f, 26f);

    /// <summary>Returns the wait from the moment a trader leaves to the next one: a start gap of 12 to 20 minutes, less the time they stayed.</summary>
    public static float NextWait(SeededRandom random)
        => Math.Max(VisitSeconds, random.Range(MinStartGap, MaxStartGap) - VisitSeconds);

    /// <summary>Returns whether a player at a place can talk to a trader.</summary>
    public static bool InReach(Vector2 player, Vector2 trader)
        => Math.Abs(player.X - trader.X) <= TalkReach.X && Math.Abs(player.Y - trader.Y) <= TalkReach.Y;

    /// <summary>Returns the reason the trader cannot trade because of zombies, or null: any zombie within 300 px stops it.</summary>
    public static string? ZombieBlocker(Vector2 trader, IEnumerable<Vector2> zombies)
        => zombies.Any(z => z.DistanceTo(trader) < ZombieRadius) ? "Zombies too close to trade" : null;

    /// <summary>Returns the x of a new stall: a seeded distance either side of the nearest player, kept clear of the street ends and of the stretches to avoid (doors, alleys, the manor).</summary>
    public static float PickSpot(SeededRandom random, float playerX, float streetWidth, IReadOnlyList<(float Center, float Half)> avoid)
    {
        float x = Math.Clamp(playerX + (random.Range(260f, 520f) * (random.Chance(0.5f) ? 1f : -1f)), 260f, streetWidth - 260f);
        for (int attempt = 0; attempt < 24; attempt++)
        {
            if (avoid.All(a => Math.Abs(a.Center - x) > a.Half))
            {
                return MathF.Round(x);
            }

            x = Math.Clamp(playerX + (random.Range(200f, 640f) * (random.Chance(0.5f) ? 1f : -1f)), 260f, streetWidth - 260f);
        }

        return MathF.Round(x);
    }

    /// <summary>Returns the first name of the trader of a visit.</summary>
    public static string NameOf(int seed, int visit, bool female)
    {
        SeededRandom random = SeededRandom.From(seed, 721, visit);
        return random.Pick(female ? SurvivorNames.Female : SurvivorNames.Male);
    }

    /// <summary>Returns the look of the trader of a visit: a weathered traveler in earthy clothes and the trader hat.</summary>
    public static SurvivorLook LookOf(int seed, int visit)
    {
        SeededRandom random = SeededRandom.From(seed, 722, visit);
        SurvivorLook look = SurvivorLook.Random(random);
        look = look with { Shirt = random.Pick([10, 3, 7, 11]), Pant = random.Pick([1, 4, 2]), Headwear = 0, Accessory = HatAccessory };

        // A traveler wears a long coat or a poncho and carries a peddler's frame; these draws come after the old ones, so the colors above are unchanged.
        look = look with { Vest = random.Pick([37, 35, 38, 37, 21]), Pack = 3, Beard = look.Female ? 0 : random.Pick([0, 3, 4, 5, 1]) };

        // The seventh round dresses a trader in one of thirty outfits of its job, drawn last so the face and beard above are unchanged.
        SurvivorLook dressed = NpcOutfits.Dress(look, NpcRole.Trader, random.Int(0, NpcOutfits.Count)) with { Accessory = HatAccessory };

        // The wardrobe has a stream of its own, so nothing above shifts. A trader's legs stay covered.
        SurvivorLook worn = dressed.WithWardrobe(SeededRandom.From(seed, 723, visit));
        return worn with { Legs = worn.Legs is 1 or 4 or 7 ? worn.Legs : 0 };
    }

    /// <summary>Returns whether a bag holds everything a deal asks for.</summary>
    public static bool CanPay(Inventory bag, IEnumerable<TradeStack> ask)
        => ask.All(a => bag.CountOf(a.Item) >= a.Count);

    /// <summary>Returns whether the goods of a deal fit in a bag once the payment has left it.</summary>
    public static bool Fits(Inventory bag, IEnumerable<TradeStack> ask, TradeStack give)
    {
        Inventory copy = new();
        copy.Load(bag.ToData());
        foreach (TradeStack stack in ask)
        {
            if (!copy.Remove(stack.Item, stack.Count))
            {
                return false;
            }
        }

        return copy.Add(give.Item, give.Count) == 0;
    }

    /// <summary>Returns why an offer cannot be bought now, or null when it can.</summary>
    public static string? Blocker(TradeOffer offer, Inventory bag, string? zombies)
    {
        if (zombies != null)
        {
            return zombies;
        }

        if (offer.Stock <= 0)
        {
            return "Sold out";
        }

        if (!CanPay(bag, offer.Ask))
        {
            return "You do not have the items";
        }

        return Fits(bag, offer.Ask, offer.Give) ? null : "Your bag is full";
    }
}
