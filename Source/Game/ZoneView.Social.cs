namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    private readonly List<Node2D> campNodes = [];

    private readonly List<Node2D> standingNodes = [];

    private readonly List<FenceSpark> fenceSparks = [];

    private string campKey = "\u0001";

    private string standingKey = "\u0001";

    private string fenceKey = "\u0001";

    /// <summary>Gets how many nodes of hostile camp dressing stand in the street.</summary>
    public int CampNodeCount
        => campNodes.Count(n => IsInstanceValid(n) && !n.IsQueuedForDeletion());

    /// <summary>Gets how many nodes of faction and standing dressing hang on the base front.</summary>
    public int StandingNodeCount
        => standingNodes.Count(n => IsInstanceValid(n) && !n.IsQueuedForDeletion());

    /// <summary>Gets how many fence spark posts the base front has.</summary>
    public int FenceSparkCount
        => fenceSparks.Count(n => IsInstanceValid(n));

    /// <summary>Redraws what the people and days of the world leave in this street, only when what it shows changed: hostile camp dressing, the pennants and stars of faction ranks and standing on the base, the sparks of a live fence, the beacon light and victory flags, and the marks of the days on building fronts. Cheap to call every second.</summary>
    public void RefreshSocial()
    {
        if (world.Campaign == null || !world.IsReady)
        {
            return;
        }

        RefreshCampaignLook();
        RefreshStations();
        if (Zone.Kind == ZoneKind.Street)
        {
            RefreshCamps();
            RefreshStanding();
            RefreshDayMarks();
            RefreshRaids();
        }
    }

    // A camp of enemy survivors keeps a tent, a fire and a flag round its source building while they hold it; once they are gone the tent and flag come down and only the cold fire stays.
    private void RefreshCamps()
    {
        int group = world.ZombieGroup;
        List<IGrouping<int, HostileSpawn>> camps = [.. world.HostileCamps.Camps.Where(c => c.Street == Zone.Id && (world.AllCampsDressed || HostilePlan.CampActive(c.District, group))).GroupBy(c => c.Building)];
        string key = string.Join(';', camps.Select(g => $"{g.Key}:{(world.HostileCamps.Control(g.First().District) ? 1 : 0)}"));
        if (key == campKey)
        {
            return;
        }

        campKey = key;
        foreach (Node2D node in campNodes)
        {
            if (!IsInstanceValid(node))
            {
                continue;
            }

            Tween fade = node.CreateTween();
            fade.TweenProperty(node, "modulate:a", 0f, 0.9);
            fade.TweenCallback(Callable.From(node.QueueFree));
        }

        foreach (FireLight fire in fires.Where(f => !IsInstanceValid(f) || f.HasMeta("camp")).ToList())
        {
            fires.Remove(fire);
        }

        campNodes.Clear();
        foreach (IGrouping<int, HostileSpawn> camp in camps)
        {
            HostileSpawn first = camp.First();
            bool held = world.HostileCamps.Control(first.District);
            float x = camp.Average(c => c.Position.X);
            float y = Math.Clamp(camp.Average(c => c.Position.Y) + 6f, CityMap.BaseY + 30f, CityMap.LaneY - 2f);
            AddCampFire(new Vector2(x + 4f, y), held, first.Building);
            if (!held)
            {
                continue;
            }

            int look = SocialVisualRules.TentLook(first.District, first.Building);
            AddCampSprite(SocialArt.Tent(look), new Vector2(x - 40f, y + 4f));
            AddCampSprite(SocialArt.Flag(SocialVisualRules.CampFaction()), new Vector2(x + 40f, y - 2f));
            HostileGang gang = HostileGangs.Pick(first.District, HostileBandKind.Camp, world.Seed, 0);
            if (gang != HostileGang.None)
            {
                AddCampSprite(SocialArt.GangGear(gang), new Vector2(x + 66f, y + 3f));
            }
        }
    }

    private void AddCampSprite(string key, Vector2 foot)
    {
        Texture2D texture = SocialArt.Texture(key);
        Node2D holder = new() { Position = new Vector2(MathF.Round(foot.X), MathF.Round(foot.Y)) };
        holder.AddChild(new Sprite2D { Texture = texture, Centered = false, Position = new Vector2(-(texture.GetWidth() / 2f), -texture.GetHeight() + 2f) });
        Entities.AddChild(holder);
        campNodes.Add(holder);
    }

    /// <summary>How far above the foot of a camp fire the foot of its flame stands: on the crossed sticks.</summary>
    public static readonly float CampFlameBase = -6f;

    private void AddCampFire(Vector2 foot, bool lit, int seed)
    {
        Texture2D texture = SocialArt.Texture(SocialArt.Fire(false));
        Node2D holder = new() { Position = new Vector2(MathF.Round(foot.X), MathF.Round(foot.Y)) };
        holder.AddChild(new Sprite2D { Texture = texture, Centered = false, Position = new Vector2(-(texture.GetWidth() / 2f), -texture.GetHeight() + 3f) });
        if (lit)
        {
            FireLight fire = new(150f, 0.9f, false, seed) { Position = new Vector2(0f, CampFlameBase + (FireLight.FlameRise * 0.9f)) };
            fire.SetMeta("camp", true);
            fires.Add(fire);
            holder.AddChild(fire);
        }

        Entities.AddChild(holder);
        campNodes.Add(holder);
    }

    // The base front carries the faction ranks as strings of pennants over the door, one string for each faction with a rank. After the win the victory flags fly and a column of light rises from the beacon.
    private void RefreshStanding()
    {
        CampaignState campaign = world.Campaign;
        if (campaign.Base < 0 || !InThisZone(campaign.Base) || world.City.NodeOf(campaign.Base) != null)
        {
            ClearStanding();
            return;
        }

        (int traders, int wardens, int ashen, StandingTier standing) = world.SocialRanks;
        int tier = (int)standing;
        BeaconPhase beacon = campaign.Beacon;
        bool hasBeacon = campaign.HasProject(BaseProjects.BeaconTower);
        bool fence = campaign.HasProject(BaseProjects.ElectricFence);
        bool powered = world.BaseFencePowered;
        string key = $"{campaign.Base}|{traders}|{wardens}|{ashen}|{tier}|{beacon}|{hasBeacon}|{fence}|{powered}";
        if (key == standingKey)
        {
            return;
        }

        standingKey = key;
        ClearStanding();
        MarkerFrame frame = FrameOf(campaign.Base);
        float y = Math.Max(frame.RoofY + 20f, frame.DoorTopY - 44f);
        List<(int Faction, Texture2D Strip)> strings = [];
        foreach ((int faction, int rank) in new[] { (0, traders), (1, wardens), (2, ashen) })
        {
            if (SocialVisualRules.Pennants(rank) > 0)
            {
                strings.Add((faction, SocialArt.Texture(SocialArt.Pennants(faction, SocialVisualRules.Pennants(rank)))));
            }
        }

        // The strings hang end to end, centered over the door however many there are and however long.
        float x = frame.DoorX - (strings.Sum(s => s.Strip.GetWidth()) / 2f);
        foreach ((int faction, Texture2D strip) in strings)
        {
            AddStanding(strip, new Vector2(x, y + (faction * 3f)));
            x += strip.GetWidth();
        }

        if (hasBeacon && beacon != BeaconPhase.Idle)
        {
            AddBeaconColumn(frame, beacon == BeaconPhase.Won);
        }

        if (beacon == BeaconPhase.Won)
        {
            for (int i = 0; i < 3; i++)
            {
                Texture2D flag = SocialArt.Texture(SocialArt.Victory(i));
                AddStanding(flag, new Vector2(frame.Left + 36f + (i * ((frame.Right - frame.Left - 72f) / 2f)), frame.RoofY + 36f), true);
            }
        }

        RefreshFenceSparks(frame, fence, powered);
    }

    private void ClearStanding()
    {
        foreach (Node2D node in standingNodes)
        {
            if (IsInstanceValid(node))
            {
                node.QueueFree();
            }
        }

        standingNodes.Clear();
        foreach (FenceSpark spark in fenceSparks)
        {
            if (IsInstanceValid(spark))
            {
                spark.QueueFree();
            }
        }

        fenceSparks.Clear();
        fenceKey = "\u0001";
    }

    // Hangs a piece on the front: in front of the facade in the sorting pass, anchored at its top centre.
    private void AddStanding(Texture2D texture, Vector2 at, bool centered = false)
    {
        Node2D holder = new() { Position = new Vector2(MathF.Round(at.X), CityMap.BaseY + 1f) };
        Sprite2D sprite = new() { Texture = texture, Centered = false, Position = new Vector2(centered ? -(texture.GetWidth() / 2f) : 0f, at.Y - CityMap.BaseY - 1f) };
        holder.AddChild(sprite);
        Entities.AddChild(holder);
        standingNodes.Add(holder);
    }

    private void AddBeaconColumn(MarkerFrame frame, bool victory)
    {
        Texture2D texture = SocialArt.Texture(SocialArt.Column(victory));
        Texture2D tower = BaseMarkerArt.Get(MarkerPiece.Beacon, true);
        int beaconWidth = tower.GetWidth();
        int beaconHeight = tower.GetHeight();
        Node2D holder = new() { Position = new Vector2(MathF.Round(frame.CenterX), CityMap.BaseY + 1f) };
        Sprite2D sprite = new()
        {
            Texture = texture,
            Centered = false,
            Position = new Vector2(-(texture.GetWidth() / 2f), frame.Feet(frame.CenterX, beaconWidth, beaconHeight) - CityMap.BaseY - texture.GetHeight() - 20f),
            Material = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add },
            LightMask = 2,
            ZIndex = 3,
        };
        holder.AddChild(sprite);
        if (!victory && !GameSettings.Current.ReduceFlashing)
        {
            Tween pulse = sprite.CreateTween().SetLoops();
            pulse.TweenProperty(sprite, "modulate:a", 0.45f, 0.9);
            pulse.TweenProperty(sprite, "modulate:a", 1f, 0.9);
        }

        Entities.AddChild(holder);
        standingNodes.Add(holder);
    }

    // A live fence shows a lit warning lamp on every post and a spark now and then; in an outage the lamps go dark and the sparks stop.
    private void RefreshFenceSparks(MarkerFrame frame, bool fence, bool powered)
    {
        string key = $"{fence}|{powered}";
        if (key == fenceKey)
        {
            return;
        }

        fenceKey = key;
        foreach (FenceSpark old in fenceSparks)
        {
            if (IsInstanceValid(old))
            {
                old.QueueFree();
            }
        }

        fenceSparks.Clear();
        if (!fence)
        {
            return;
        }

        MarkerGround ground = new(Zone.Id, frame.Left, frame.Right, frame.DoorX, frame.DoorWidth, frame.GroundY, frame.Manor, frame.Node);
        foreach ((Vector2 foot, bool _) in ground.Feet(MarkerPiece.Fence))
        {
            FenceSpark spark = new(powered, (int)foot.X) { Position = new Vector2(MathF.Round(foot.X), MathF.Round(foot.Y) + 0.5f) };
            Entities.AddChild(spark);
            fenceSparks.Add(spark);
        }
    }
}
