namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly List<(Sprite2D Sprite, bool Side, int Variant)> fenceSprites = [];

    private readonly List<Sprite2D> gateSprites = [];

    private Sprite2D? towerSprite;

    private Sprite2D? workshopSprite;

    private Sprite2D? gardenSprite;

    private Node2D? brazierNode;

    private List<Rect2> manorBlocks = [];

    private bool gateOpenShown;

    private float towerTimer;

    /// <summary>Remembers a fence sprite of the manor, a front segment or a piece of a side run with its dressing, so it can change with the wall upgrades.</summary>
    public void RegisterFence(Sprite2D sprite, int variant = 0, bool side = false)
        => fenceSprites.Add((sprite, side, variant));

    /// <summary>Remembers a sprite of the manor gate so it can show open, shut or broken, and hangs the arms of the dead that press at its bars over it.</summary>
    public void RegisterGate(Sprite2D sprite)
    {
        gateSprites.Add(sprite);
        if (sprite.GetParent() is Node2D holder)
        {
            holder.AddChild(new BarricadeArms(gatePress, _ => BarricadeArmRules.GateRails(sprite.Texture?.GetWidth() ?? 0f, sprite.Texture?.GetHeight() ?? 0f), false, 7, bars: sprite));
        }
    }

    // The bars of the manor gate stand for a barricade of one plank row, so the arms that reach through planks reach through the bars; it holds only the blows and never loses health.
    private readonly DoorState gatePress = new(1000f) { Barricade = 1 };

    /// <summary>Remembers the node holding the braziers of the manor yard.</summary>
    public void RegisterBraziers(Node2D holder)
    {
        brazierNode = holder;
        holder.Visible = Manor.Upgrades.Contains(ManorUpgrade.Braziers);
    }

    /// <summary>Remembers the sprites that appear with the watchtower, workshop and garden upgrades.</summary>
    public void RegisterOverlays(Sprite2D tower, Sprite2D workshop, Sprite2D garden)
    {
        towerSprite = tower;
        workshopSprite = workshop;
        gardenSprite = garden;
        tower.GetParent<Node2D>().Visible = false;
        workshop.GetParent<Node2D>().Visible = false;
        garden.GetParent<Node2D>().Visible = false;
    }

    /// <summary>Updates every manor sprite to match the current upgrades and gate state.</summary>
    public void RefreshManorVisuals()
    {
        ManorArt art = ArtLibrary.ManorExterior(Seed);
        int wall = Math.Clamp(Manor.WallLevel, 0, art.FenceSegments.Length - 1);
        foreach ((Sprite2D sprite, bool side, int variant) in fenceSprites)
        {
            sprite.Texture = side ? art.FenceSide(wall, variant) : art.FenceSegment(wall, variant);
            sprite.Position = new Vector2(-sprite.Texture.GetWidth() / 2f, -sprite.Texture.GetHeight());
        }

        UpdateGate(gateOpenShown);
        RefreshManorBlocks();
        if (towerSprite != null)
        {
            towerSprite.GetParent<Node2D>().Visible = Manor.Upgrades.Contains(ManorUpgrade.Watchtower);
        }

        if (workshopSprite != null)
        {
            workshopSprite.GetParent<Node2D>().Visible = Manor.Upgrades.Contains(ManorUpgrade.Workshop);
        }

        if (gardenSprite != null)
        {
            gardenSprite.GetParent<Node2D>().Visible = Manor.Upgrades.Contains(ManorUpgrade.Garden);
        }

        if (brazierNode != null)
        {
            brazierNode.Visible = Manor.Upgrades.Contains(ManorUpgrade.Braziers);
        }
    }

    /// <summary>Makes the buildings of the yard upgrades solid exactly while they are built, the same on every peer.</summary>
    private void RefreshManorBlocks()
    {
        List<Rect2> wanted = YardScenery.UpgradeBlockers(City.Manor, City.Zones[City.Manor.YardZone].Width, Manor.Upgrades);
        if (!wanted.SequenceEqual(manorBlocks))
        {
            manorBlocks = wanted;
            SetWorldBlocks("manor", City.Manor.YardZone, wanted);
        }
    }

    private void UpdateGate(bool open)
    {
        ManorArt art = ArtLibrary.ManorExterior(Seed);
        Texture2D texture = Manor.GateBroken
            ? art.GateBroken
            : (open ? art.GateOpen : art.GateClosed)[Math.Clamp(Manor.GateLevel, 0, 2)];
        int damage = BaseStages.DamageStage(Manor.GateHealth, Manor.MaxGateHealth);
        gatePress.Open = open;
        gatePress.Health = Manor.GateBroken ? 0f : gatePress.MaxHealth;
        foreach (Sprite2D sprite in gateSprites)
        {
            sprite.Texture = texture;
            sprite.Position = new Vector2(-texture.GetWidth() / 2f, -texture.GetHeight());
            ApplyGateDamage(sprite, texture, Manor.GateBroken ? 0 : damage);
        }
    }

    // Gashes and splinters on the gate that grow as its health falls, so a raid leaves marks and repairs wipe them.
    private static void ApplyGateDamage(Sprite2D sprite, Texture2D texture, int damage)
    {
        sprite.Modulate = damage switch
        {
            1 => new Color(0.92f, 0.88f, 0.84f),
            2 => new Color(0.78f, 0.7f, 0.66f),
            _ => Colors.White,
        };
        Sprite2D? scar = sprite.GetNodeOrNull<Sprite2D>("Scar");
        if (damage == 0)
        {
            scar?.QueueFree();
            return;
        }

        if (scar == null)
        {
            scar = new Sprite2D { Name = "Scar", Centered = false };
            sprite.AddChild(scar);
        }

        scar.Texture = BasePropArt.GateScar(texture.GetWidth(), texture.GetHeight(), damage);
    }

    private void UpdateManorGate()
    {
        ManorGrounds manor = City.Manor;
        GateInfo streetGate = City.Gates[manor.StreetGate];
        GateInfo yardGate = City.Gates[manor.YardGate];
        bool near = Players.Values.Any(p => (p.Zone == streetGate.ZoneId && Math.Abs(p.Position.X - streetGate.Position) < 64 && p.Position.Y < CityMap.FloorTop + 40)
            || (p.Zone == yardGate.ZoneId && Math.Abs(p.Position.X - yardGate.Position) < 64 && p.Position.Y > manor.FenceY - 60));
        if (near != gateOpenShown)
        {
            gateOpenShown = near;
            UpdateGate(near);
        }
    }

    private void UpdateWatchtower(float dt)
    {
        if (!Manor.Upgrades.Contains(ManorUpgrade.Watchtower))
        {
            return;
        }

        towerTimer -= dt;
        if (towerTimer > 0f)
        {
            return;
        }

        towerTimer = 1.6f;
        ManorGrounds manor = City.Manor;
        Vector2 tower = new(YardWidth - 120, manor.HouseBaseY + 90);
        Vector2 streetGate = new(manor.StreetGateX, CityMap.LaneY);
        ZombieActor? target = null;
        float best = float.MaxValue;
        foreach (ZombieActor zombie in Zombies.Values.Where(z => z.Targetable))
        {
            float distance;
            if (zombie.Zone == manor.YardZone)
            {
                distance = zombie.Position.DistanceTo(tower);
            }
            else if (zombie.Zone == manor.StreetZone && Math.Abs(zombie.Position.X - manor.StreetGateX) < 360)
            {
                distance = zombie.Position.DistanceTo(streetGate) + 120f;
            }
            else
            {
                continue;
            }

            if (distance < best)
            {
                best = distance;
                target = zombie;
            }
        }

        if (target != null && best < 380f)
        {
            BroadcastFx(target.Zone, target.Position + new Vector2(0, -20), FxKind.Blood);
            BroadcastSound("hit", target.Zone, target.Position);
            if (target.TakeHit(16f, Vector2.Zero, -1))
            {
                OnZombieKilled(target);
            }
        }
    }

    private static int YardWidth => CityMap.YardWidth;
}
