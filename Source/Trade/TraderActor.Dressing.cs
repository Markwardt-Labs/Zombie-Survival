namespace Markwardt.ZombieSurvival;

public sealed partial class TraderActor
{
    private readonly List<Node2D> dressing = [];

    private string dressKey = "\u0001";

    private float dressTimer;

    /// <summary>Gets whether the stall shows the trader packing up.</summary>
    public bool Packing { get; private set; }

    /// <summary>Gets how the day's prices lean, as the chalkboard shows them.</summary>
    public StallTrend Trend { get; private set; }

    /// <summary>Gets the dressing tier of the stall: bunting, flower pot and banner for rising standing.</summary>
    public int Tier { get; private set; }

    /// <summary>Gets how many crates stand by the stall.</summary>
    public int Crates { get; private set; }

    /// <summary>Gets how many rank pennants of the traders hang above the stall.</summary>
    public int Pennants { get; private set; }

    /// <summary>Gets whether the stall shows a good of its region on the counter.</summary>
    public bool ShowsSpecial { get; private set; }

    /// <summary>Gets the pressure the stock shows: minus one scarce, plus one glut.</summary>
    public int Pressure { get; private set; }

    // The stall is dressed from what the world knows: a chalkboard with the day's price arrow, bunting and a flower pot for standing, crates that fill and empty with the stock, a crate tipped over for a scarce good and sacks for a glut, pennants for the trader rank and the regional good on the counter. The awning of every district is a little different.
    private void DressStall(bool force = false)
    {
        // A client replaces the visit object on every broadcast, so the stall reads the current one of the same visit.
        TradeVisit visit = world.Trader is { } current && current.Id == Visit.Id ? current : Visit;
        int day = world.DayNumber;
        StallTrend trend = SocialVisualRules.TrendOf(world.Seed, day, visit.Offers);
        int pressure = world.IsHost ? SocialVisualRules.PressureOf(day, visit.Offers, world.MarketNow) : visit.Pressure;
        int crates = SocialVisualRules.CratesOf(visit.Offers, pressure);
        int tier = SocialVisualRules.StallTier(world.SocialRanks.Tier);
        int pennants = SocialVisualRules.Pennants(world.SocialRanks.Traders);
        TradeOffer? special = visit.Offers.FirstOrDefault(o => o.Special && o.Stock > 0);
        TradeOffer? taken = visit.LastOffer >= 0 && visit.LastOffer < visit.Offers.Count ? visit.Offers[visit.LastOffer] : null;
        string key = $"{visit.Closing}|{(int)trend}|{pressure}|{crates}|{tier}|{pennants}|{special?.Give.Item}|{visit.Deals}|{taken?.Give.Item}";
        if (key == dressKey && !force)
        {
            return;
        }

        dressKey = key;
        Packing = visit.Closing;
        Trend = trend;
        Pressure = pressure;
        Crates = crates;
        Tier = tier;
        Pennants = pennants;
        ShowsSpecial = special != null;
        foreach (Node2D node in dressing)
        {
            node.QueueFree();
        }

        dressing.Clear();
        if (tier > 0)
        {
            Place(SocialArt.StallDress(tier), new Vector2(-TraderArt.StallWidth / 2f, -TraderArt.StallHeight - 3f), 1);
        }

        if (pennants > 0)
        {
            Texture2D strip = SocialArt.Texture(SocialArt.Pennants(0, pennants));
            Place(SocialArt.Pennants(0, pennants), new Vector2(-(strip.GetWidth() / 2f), -TraderArt.StallHeight - 16f), 1);
        }

        Place(SocialArt.Board((int)trend), new Vector2(-58f, -16f), -1);
        if (crates > 0 || pressure != 0)
        {
            Place(SocialArt.Stock(crates, pressure), new Vector2(36f, -34f), -1);
        }

        if (Packing)
        {
            // The goods are going into tied bundles at the front of the stall.
            Sprite2D bundles = new() { Texture = TraderArt.Bundles(), Centered = false, Position = new Vector2(18f, -16f) };
            AddChild(bundles);
            dressing.Add(bundles);
        }

        if (special != null && ItemCatalog.Exists(special.Give.Item))
        {
            Place($"item:{special.Give.Item}", new Vector2(-7f, -TraderArt.CounterHeight - 8f), -1, true);
        }

        // What the last buyer paid lies on the counter, so a deal can be read off the stall: up to two kinds of goods.
        foreach ((TradeStack stack, int slot) in (taken?.Ask ?? []).Where(a => ItemCatalog.Exists(a.Item)).Take(2).Select((a, i) => (a, i)))
        {
            Place($"item:{stack.Item}", new Vector2(-34f + (slot * 13f), -TraderArt.CounterHeight - 8f), -1, true);
        }
    }

    // Puts a piece on the stall: behind the trader when the index is positive (just after the stall), in front of the counter when it is minus one.
    private void Place(string key, Vector2 at, int order, bool item = false)
    {
        Texture2D texture = item ? CueArt.Texture(key) : SocialArt.Texture(key);
        Sprite2D sprite = new() { Texture = texture, Centered = false, Position = at };
        AddChild(sprite);
        if (order > 0)
        {
            MoveChild(sprite, order);
        }

        dressing.Add(sprite);
    }

    /// <summary>Dresses the stall again at once from what the world knows now.</summary>
    public void Redress()
        => DressStall(true);

    private void KeepDressing(float dt)
    {
        dressTimer -= dt;
        if (dressTimer <= 0f)
        {
            dressTimer = 2f;
            DressStall();
        }
    }
}
