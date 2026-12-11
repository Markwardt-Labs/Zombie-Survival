namespace Markwardt.ZombieSurvival;

public sealed partial class ZombieActor
{
    private FigureTells? tells;

    private int syncedBits;

    private DarkEyes? eyes;

    /// <summary>Gets the tells the host sends with the snapshot: the stage of doubt in two bits, then a noise it follows, a grip on it, a wound too deep to heal, a cry in the throat and caltrop spikes in the feet, above them the alert stage, and at the top an open cut, being caught underfoot, the smell of blood and eyes dazzled by a flash.</summary>
    public ushort TellBits
    {
        get
        {
            int stage = State == ZombieState.Chase && !Elite ? FigureTellRules.DoubtStage(pursuit.Doubt, PursuitMeter.Limit * Stats.Tenacity * temper) : 0;
            int bits = stage;
            bits |= Lured ? 4 : 0;
            bits |= Rooted && !Pricked && !Sunk && !Nailed ? 8 : 0;
            bits |= Nailed ? 32 : 0;
            bits |= Sunk ? 2048 : 0;
            bits |= Pricked ? 128 : 0;
            bits |= crippled ? 16 : 0;
            bits |= screaming && State == ZombieState.Attack ? 64 : 0;
            bits |= ZombieAlertRules.Pack(alertStage);
            bits |= OpenCut ? 1024 : 0;
            bits |= scentLeft > 0f ? 4096 : 0;
            bits |= Flashed ? 8192 : 0;
            return (ushort)bits;
        }
    }

    /// <summary>Gets or sets whether a cut from a blade or broken glass is still bleeding; the host decides and the tells carry it, so the zombie drips on every machine.</summary>
    public bool OpenCut { get; set; }

    /// <summary>Gets the tells on the figure now.</summary>
    public FigureTell ShownTells
    {
        get
        {
            if (State is ZombieState.Dead or ZombieState.Dormant)
            {
                return FigureTell.None;
            }

            int bits = IsPuppet ? syncedBits : TellBits;
            FigureTell shown = FigureTell.None;
            shown |= (bits & 3) >= 2 ? FigureTell.Doubt : FigureTell.None;
            shown |= (bits & 4) != 0 ? FigureTell.Lured : FigureTell.None;
            shown |= (bits & 8) != 0 ? FigureTell.Rooted : FigureTell.None;
            shown |= (bits & 16) != 0 ? FigureTell.Crippled : FigureTell.None;
            shown |= State == ZombieState.Hurt ? FigureTell.Stunned : FigureTell.None;
            shown |= (bits & 32) != 0 ? FigureTell.Nailed : FigureTell.None;
            shown |= (bits & 64) != 0 ? FigureTell.Howling : FigureTell.None;
            shown |= (bits & 128) != 0 ? FigureTell.Pricked : FigureTell.None;
            shown |= (bits & 1024) != 0 ? FigureTell.Bleeding : FigureTell.None;
            shown |= (bits & 2048) != 0 ? FigureTell.Sunk : FigureTell.None;
            shown |= Swimming || TunnelWater.At(world.City.Zones[Zone], Position) ? FigureTell.Wading : FigureTell.None;
            shown |= HordeLeader ? FigureTell.Leader : FigureTell.None;
            shown |= (bits & 4096) != 0 ? FigureTell.Scenting : FigureTell.None;
            shown |= Kind == ZombieKind.Prowler && world.IsNightNow ? FigureTell.Eyeshine : FigureTell.None;
            shown |= (bits & 8192) != 0 || world.IsBlinded(this) ? FigureTell.Blinded : FigureTell.None;
            shown |= BossTells();
            return shown;
        }
    }

    /// <summary>Gets whether this zombie is a kind at home in water and moves faster in the water it stands in.</summary>
    public bool Swimming
    {
        get
        {
            if (Kind is not (ZombieKind.Drowned or ZombieKind.Swimmer) || State is not (ZombieState.Chase or ZombieState.Wander))
            {
                return false;
            }

            ZoneInfo zone = world.City.Zones[Zone];
            return ZombieRoster.WaterSpeed(Kind, zone.Kind, zone.Access) > 1f;
        }
    }

    /// <summary>Gets the figure tells that sit on this zombie.</summary>
    public FigureTells? Tells => tells;

    /// <summary>Takes the tells the host sent on a machine that only follows snapshots.</summary>
    public void ApplyTellBits(ushort bits)
        => syncedBits = bits;

    private void InitTells()
    {
        tells = new FigureTells(unchecked((Id * 17) + 3));
        AddChild(tells);
    }

    private float sniffWait;

    // Every machine hears the nose it sees go up, off the tell it already has.
    private void HearScent(FigureTell shown, float dt)
    {
        if ((shown & FigureTell.Scenting) == 0)
        {
            sniffWait = 0f;
            return;
        }

        sniffWait -= dt;
        if (sniffWait <= 0f)
        {
            sniffWait = ZombieTellRules.SniffEvery;
            world.Sniff(Zone, Position);
        }
    }

    private void UpdateTells(float dt)
    {
        if (tells == null)
        {
            return;
        }

        UpdateEyes();
        FigureTell shown = ShownTells;
        tells.Facing = sprite.FacingRight ? 1f : -1f;
        tells.Chained = Elite && State is not (ZombieState.Dead or ZombieState.Dormant);
        if (shown != FigureTell.None || tells.Chained || tells.Active != FigureTell.None || tells.EyesOn)
        {
            tells.Height = sprite.BodyHeight;
        }

        tells.Heft = ZombieTellRules.HeftNow(Kind, BlowStage);
        tells.Eye = sprite.EyeSpot;
        tells.Set(shown);
        HearScent(shown, dt);
        UpdateSetPieces();
        sprite.SetPosture(ActingPosture(AlertPosture(FigureTellRules.Posture(shown))));
    }

    // A stalker that lies hidden in the dark glints its eyes for a player who comes near; the eyes are a node of their own, since the hidden zombie is not drawn.
    private void UpdateEyes()
    {
        bool lurking = Kind == ZombieKind.Stalker && State == ZombieState.Dormant && InHiding && Zone == world.Local.Zone && world.Local.Position.DistanceTo(Position) < DarkEyes.ShowRange;
        if (lurking && (eyes == null || !IsInstanceValid(eyes)) && GetParent() is { } parent)
        {
            eyes = new DarkEyes(world, Id) { Position = Position };
            parent.AddChild(eyes);
        }
        else if (!lurking && eyes != null)
        {
            if (IsInstanceValid(eyes))
            {
                eyes.QueueFree();
            }

            eyes = null;
        }

        if (eyes != null && IsInstanceValid(eyes))
        {
            eyes.Position = Position;
            eyes.ZIndex = ZIndex;
        }
    }

    public override void _ExitTree()
    {
        if (eyes != null && IsInstanceValid(eyes))
        {
            eyes.QueueFree();
        }

        eyes = null;
    }

    /// <summary>Shows what a change of state means: a zombie that notices someone snaps its head back and its eyes flare, one that gives up lowers its head and sighs, one that is hit reels.</summary>
    private void NoteTransition(ZombieState from, ZombieState to)
    {
        if (tells == null || Zone != world.Local.Zone || from == to)
        {
            return;
        }

        if (to == ZombieState.Chase && from is ZombieState.Wander or ZombieState.Rising)
        {
            tells.Height = sprite.BodyHeight;
            sprite.Kick(-0.2f, new Vector2(2f, -1f));
            tells.Pulse(TellPulse.Notice);
        }
        else if (to == ZombieState.Wander && from == ZombieState.Chase)
        {
            tells.Height = sprite.BodyHeight;
            sprite.Kick(0.2f, new Vector2(-1f, 1f));
            tells.Pulse(TellPulse.GaveUp);
        }
        else if (to == ZombieState.Hurt)
        {
            Reel();
        }
    }
}
