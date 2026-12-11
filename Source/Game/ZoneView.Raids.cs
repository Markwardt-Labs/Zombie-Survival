namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    private readonly List<Node2D> vanguardNodes = [];

    private readonly List<Node2D> raidFrontNodes = [];

    private RaidHorizon? raidHorizon;

    private string vanguardKey = "\u0001";

    private string raidFrontKey = "\u0001";

    /// <summary>Gets the raiders on the skyline of this street, or null when it never showed them.</summary>
    public RaidHorizon? RaidFigures => raidHorizon;

    /// <summary>Gets how many torchbearers stand in the street waiting for the raid.</summary>
    public int VanguardCount
        => vanguardNodes.Count(n => IsInstanceValid(n) && !n.IsQueuedForDeletion());

    /// <summary>Gets how many pieces (banners, soot, flag, smoke) the wear and the end of raids put on the base front.</summary>
    public int RaidFrontCount
        => raidFrontNodes.Count(n => IsInstanceValid(n) && !n.IsQueuedForDeletion());

    // What a raid and the days leave on the street of the base, redrawn only when what it shows changes: the raiders marching along the skyline and a few torchbearers at the edge of the view during the warning, the banner and soot that grow worse with the escalation, and the flag or the smoke of a raid that has just ended.
    private void RefreshRaids()
    {
        CampaignState campaign = world.Campaign;
        bool here = campaign.Base >= 0 && InThisZone(campaign.Base) && world.City.NodeOf(campaign.Base) == null;
        WorldStatus status = world.Status;
        RaidStage stage = here ? status.Stage : RaidStage.Quiet;
        if (here && raidHorizon == null && RaidLook.Marching(stage))
        {
            raidHorizon = new RaidHorizon(CityMap.BaseY - 48f);
            AddChild(raidHorizon);
            MoveChild(raidHorizon, (skyline?.GetIndex() ?? 0) + 1);
        }

        if (raidHorizon != null)
        {
            MarkerFrame frame = here ? FrameOf(campaign.Base) : new MarkerFrame();
            raidHorizon.Set(stage, status.Raid, frame.DoorX, RaidLook.Side(status.Raid, world.DayNumber, world.Seed), (frame.Right - frame.Left) / 2f);
        }

        RefreshVanguard(here && stage == RaidStage.Warning ? FrameOf(campaign.Base) : null, status.Raid);
        RefreshRaidFront(here ? FrameOf(campaign.Base) : null, status.Tier, stage);
    }

    // A few torchbearers stand in the lane at the edge of the view on the side the raid comes from during the warning, and are gone when the raiders arrive.
    private void RefreshVanguard(MarkerFrame? frame, RaidType type)
    {
        string key = frame == null ? string.Empty : $"{type}|{frame.DoorX:0}|{RaidLook.Side(type, world.DayNumber, world.Seed)}";
        if (key == vanguardKey)
        {
            return;
        }

        vanguardKey = key;
        foreach (Node2D old in vanguardNodes)
        {
            if (IsInstanceValid(old))
            {
                Tween fade = old.CreateTween();
                fade.TweenProperty(old, "modulate:a", 0f, 1.2);
                fade.TweenCallback(Callable.From(old.QueueFree));
            }
        }

        foreach (FireLight fire in fires.Where(f => !IsInstanceValid(f) || f.HasMeta("vanguard")).ToList())
        {
            fires.Remove(fire);
        }

        vanguardNodes.Clear();
        if (frame == null)
        {
            return;
        }

        RaidFigure figure = RaidLook.FigureOf(type);
        Texture2D texture = SocialArt.Texture(SocialArt.RaidFigureKey(figure));
        Color torch = RaidLook.TorchOf(type);
        int side = RaidLook.Side(type, world.DayNumber, world.Seed);
        for (int s = 0; s < 2; s++)
        {
            if (side != 2 && side != s)
            {
                continue;
            }

            int dir = s == 0 ? -1 : 1;
            for (int i = 0; i < 3; i++)
            {
                float x = frame.DoorX + (dir * (265f + (i * 42f)));
                float y = CityMap.BaseY + 74f + (i * 15f);
                Node2D holder = new() { Position = new Vector2(MathF.Round(x), MathF.Round(y)), Modulate = new Color(1f, 1f, 1f, 0f) };
                holder.AddChild(new Sprite2D { Texture = ArtLibrary.Shadow(16), ZIndex = -1, Position = new Vector2(0f, -2f) });
                holder.AddChild(new Sprite2D { Texture = texture, Centered = false, FlipH = dir > 0 != (figure is RaidFigure.Runner or RaidFigure.Shield or RaidFigure.Caller or RaidFigure.Spitter), Position = new Vector2(-texture.GetWidth() / 2f, -texture.GetHeight() + 2f) });
                FireLight fire = AddFire(holder, new Vector2(dir * 6f, -texture.GetHeight() + 3f), 120f, 0.6f, false, (int)x + i, 0.9f, warms: false);
                fire.SetMeta("vanguard", true);
                fire.Modulate = torch;
                Entities.AddChild(holder);
                holder.CreateTween().TweenProperty(holder, "modulate:a", 1f, 2.5 + (i * 1.2));
                vanguardNodes.Add(holder);
            }
        }
    }

    // The base front wears the escalation as a banner that frays and tears and, from the third tier, soot above the windows. After a held raid a flag flies from the roof for a while; after an overrun the roof smokes and the door is scorched.
    private void RefreshRaidFront(MarkerFrame? frame, int tier, RaidStage stage)
    {
        RaidStage outcome = stage is RaidStage.Held or RaidStage.Overrun ? stage : RaidStage.Quiet;
        string key = frame == null ? string.Empty : $"{world.Campaign.Base}|{tier}|{outcome}";
        if (key == raidFrontKey)
        {
            return;
        }

        raidFrontKey = key;
        foreach (Node2D old in raidFrontNodes)
        {
            if (IsInstanceValid(old))
            {
                old.QueueFree();
            }
        }

        raidFrontNodes.Clear();
        if (frame == null)
        {
            return;
        }

        float y = Math.Max(frame.RoofY + 20f, frame.DoorTopY - 44f);
        int banner = RaidLook.BannerStage(tier);
        if (banner >= 1)
        {
            AddRaidPiece(SocialArt.Texture(SocialArt.RaidBanner(banner)), new Vector2(frame.Right - 26f, y + 6f));
            if (banner >= 4)
            {
                AddRaidPiece(SocialArt.Texture(SocialArt.RaidBanner(banner - 1)), new Vector2(frame.Left + 20f, y + 10f));
            }
        }

        int smears = RaidLook.SootSmears(tier) + (outcome == RaidStage.Overrun ? 2 : 0);
        for (int i = 0; i < smears; i++)
        {
            Texture2D soot = SocialArt.Texture(SocialArt.Soot((world.Seed + i) % 3));
            float span = frame.Right - frame.Left - 40f;
            float x = frame.Left + 20f + (((i * 37) + (Math.Abs(world.Seed) % 23)) % Math.Max(1f, span));
            AddRaidPiece(soot, new Vector2(x, y + 2f + (i % 2 * 24f)), outcome == RaidStage.Overrun ? 2f : 1f);
        }

        if (outcome == RaidStage.Held)
        {
            AddHeldFlag(frame, y);
        }
        else if (outcome == RaidStage.Overrun)
        {
            AddOverrunSmoke(frame);
        }
    }

    private void AddRaidPiece(Texture2D texture, Vector2 at, float scale = 1f)
    {
        Node2D holder = new() { Position = new Vector2(MathF.Round(at.X), CityMap.BaseY + 1f) };
        holder.AddChild(new Sprite2D { Texture = texture, Centered = false, Scale = new Vector2(scale, scale), Position = new Vector2(0f, at.Y - CityMap.BaseY - 1f) });
        Entities.AddChild(holder);
        raidFrontNodes.Add(holder);
    }

    private void AddHeldFlag(MarkerFrame frame, float y)
    {
        Texture2D[] frames = [SocialArt.Texture(SocialArt.HeldFlag(0)), SocialArt.Texture(SocialArt.HeldFlag(1)), SocialArt.Texture(SocialArt.HeldFlag(2))];
        Node2D holder = new() { Position = new Vector2(MathF.Round(frame.Left + 34f), CityMap.BaseY + 1f) };
        Sprite2D sprite = new() { Texture = frames[0], Centered = false, Position = new Vector2(0f, frame.Feet(holder.Position.X + (frames[0].GetWidth() / 2f), frames[0].GetWidth(), frames[0].GetHeight()) - CityMap.BaseY - frames[0].GetHeight()) };
        holder.AddChild(sprite);
        Tween wave = sprite.CreateTween().SetLoops();
        for (int i = 1; i <= 3; i++)
        {
            Texture2D next = frames[i % 3];
            wave.TweenCallback(Callable.From(() => sprite.Texture = next));
            wave.TweenInterval(0.5);
        }

        Entities.AddChild(holder);
        raidFrontNodes.Add(holder);
    }

    private void AddOverrunSmoke(MarkerFrame frame)
    {
        for (int i = 0; i < 2; i++)
        {
            Node2D holder = new() { Position = new Vector2(MathF.Round(frame.CenterX + ((i == 0 ? -1 : 1) * (frame.Right - frame.Left) * 0.28f)), CityMap.BaseY + 1f) };
            holder.AddChild(new RaidSmoke(world.Seed + (i * 3)) { Position = new Vector2(0f, frame.RoofY - CityMap.BaseY + 58f) });
            Entities.AddChild(holder);
            raidFrontNodes.Add(holder);
        }
    }
}
