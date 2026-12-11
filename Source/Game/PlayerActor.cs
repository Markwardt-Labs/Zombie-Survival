namespace Markwardt.ZombieSurvival;

/// <summary>A survivor: the local player reads input, remote ones follow what the network says.</summary>
public sealed partial class PlayerActor : Node2D, ISightHideable
{
    public static readonly float MaxHealth = 100f;

    public static readonly float MaxStamina = 100f;

    private readonly ActorSprite sprite = new();

    private readonly GameWorld world;

    private float attackCooldown;

    private readonly SprintGate sprintGate = new();

    private float staminaDelay;

    private float hurtTime;

    private bool sightHidden;

    private float slowTime;

    private float invulnerable;

    private float deadTime;

    private readonly PointLight2D beam;

    private readonly FigureTells tells;

    private bool crouched;

    private float beamSeconds = 999f;

    private float beamClock;

    private FigureTell conditionTells;

    private readonly Sprite2D? nameTag;

    private bool moving;

    private bool sprinting;

    /// <summary>Gets whether a blow still has the player off balance.</summary>
    public bool Staggered => hurtTime > 0f;

    /// <summary>Gets whether the player is sprinting.</summary>
    public bool Sprinting => sprinting;

    private Vector2 targetPosition;

    private bool hasTarget;

    public PlayerActor(GameWorld world, int peerId, string displayName, SurvivorLook look, bool isLocal)
    {
        this.world = world;
        PeerId = peerId;
        DisplayName = displayName;
        Look = look;
        IsLocal = isLocal;
        Health = MaxHealth;
        Stamina = MaxStamina;
        sprite.StoopsWhenHurt = true;
        AddChild(sprite);
        beam = new PointLight2D { Texture = LightTextures.Aura, TextureScale = flashlightRadius * 2f / LightTextures.Aura.GetWidth(), Energy = flashlightEnergy, Color = new Color(1f, 0.96f, 0.84f), Enabled = false };
        AddChild(beam);
        tells = new FigureTells(unchecked((peerId * 31) + 7));
        AddChild(tells);
        sprite.Hit += OnHit;
        if (!isLocal)
        {
            nameTag = new Sprite2D { Texture = ArtLibrary.NameTag(displayName), LightMask = 2, Position = new Vector2(0f, nameTagHeight), ZIndex = 2000, ZAsRelative = false };
            nameTag.AddToGroup(NameTagRules.GroupName);
            AddChild(nameTag);
        }

        RefreshFrames();
    }

    private float bloodyLeft;

    private float weaponLookCheck;

    /// <summary>The height over the feet at which another player's name plate is centred, and the lower one while they lie dead.</summary>
    private static readonly float nameTagHeight = -52f;

    private static readonly float umbrellaRaise = 14f;

    private static readonly float nameTagDeadHeight = -16f;

    /// <summary>How far the light of a flashlight reaches around its holder in pixels.</summary>
    private static readonly float flashlightRadius = 190f;

    /// <summary>How far the light of a tactical lamp reaches.</summary>
    private static readonly float tacticalRadius = 250f;

    private static readonly float flashlightEnergy = 0.85f;

    public int PeerId { get; }

    public string DisplayName { get; }

    public SurvivorLook Look { get; private set; }

    public bool IsLocal { get; }

    public int Zone { get; set; }

    public float Health { get; set; }

    public float Stamina { get; set; }

    public bool Dead { get; private set; }

    /// <summary>Gets whether the player is hiding inside or behind something, unseen and unheard unless a zombie walks right up to them.</summary>
    public bool IsHiding { get; private set; }

    /// <summary>Starts or stops hiding. A hidden player is not drawn and cannot move or act.</summary>
    public void SetHidden(bool hidden)
    {
        IsHiding = hidden && !Dead;
        Visible = !IsHiding && !sightHidden;
        UpdateBeam();
    }

    /// <summary>Hides or shows the player because they stand in a room the local player does not see.</summary>
    public void SetSightHidden(bool hidden)
    {
        sightHidden = hidden;
        Visible = !IsHiding && !hidden;
    }

    public Inventory Bag { get; } = new();

    public WeaponStyle Weapon { get; private set; }

    /// <summary>Gets the look code of the weapon in the hand (see <see cref="WeaponLooks"/> and <see cref="ModLook"/>): the item code with the fitted mods above it, zero for none, which gives the weapon its own colours, proportions and bench parts on every peer.</summary>
    public int WeaponCode { get; private set; }

    public AnimClip Clip => sprite.Clip;

    /// <summary>Gets the clip the other peers are told, which also says what swing an attack is (see <see cref="SwingRules"/>).</summary>
    public AnimClip WireClip => sprite.Clip == AnimClip.Search ? SearchStanceRules.ToWire(searchStance) : SwingRules.ToWire(sprite.Clip, swing);

    /// <summary>Gets the swing of the attack now playing, or none.</summary>
    public FigureSwing Swing => sprite.Clip == AnimClip.Attack ? swing : FigureSwing.None;

    public bool FacingRight => sprite.FacingRight;

    /// <summary>Turns the figure to face right or left, as a script of the automated runs needs.</summary>
    public void FaceRight(bool right)
        => sprite.Face(right);

    public bool Busy { get; set; }

    /// <summary>Gets whether the flashlight is switched on.</summary>
    public bool FlashlightOn { get; private set; }

    /// <summary>Switches the flashlight on or off.</summary>
    public void SetFlashlight(bool on)
    {
        FlashlightOn = on;
        UpdateBeam();
    }

    public float Noise => Dead || IsHiding ? 0 : sprite.Clip == AnimClip.Attack ? ModRules.AttackNoise(Throwing ? null : Bag.Equipped) : (sprinting ? 150 : moving ? 80 : 36) * (moving || sprinting ? world.Campaign.NoiseMultiplier * world.SkillNoise * world.GroundNoise(this) : 1f) * (crouched ? StealthRules.StepNoise(true, false) : 1f);

    public float Reach => (Bag.Equipped?.Def.Reach ?? Unarmed.Reach) + world.Campaign.ReachBonus;

    /// <summary>Gets whether the player is within a swing or has just been hurt and cannot be hit again yet.</summary>
    public bool Protected => invulnerable > 0f;

    /// <inheritdoc/>
    public override void _Ready()
        => PrepareGestures();

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        sprite.Step(dt);
        beamClock += dt;
        UpdateTells();
        UpdateBeam();
        ZIndex = world.ActorLayer(Zone, Position);
        UpdateNameTag();
        UpdateWork(dt);
        UpdateGestures(dt);
        UpdateBodyGestures(dt);
        sprite.SetCarry(!Dead && !IsHiding && (world.Pushing(this) || world.HelpsPush(Zone, Position, sprite.FacingRight)) ? PushArt.Frames(ShownLook) : null);
        if (IsLocal)
        {
            UpdateLocal(dt);
            UpdateWeaponLook(dt);
        }
        else
        {
            UpdateRemote(dt);
        }
    }

    /// <summary>Applies the weapon art that matches the equipped item.</summary>
    public void RefreshFrames()
    {
        WeaponStyle style = Throwing ? WeaponStyle.None : Bag.Equipped?.Def.Style ?? WeaponStyle.None;
        SetWeapon(style, style == WeaponStyle.None ? 0 : ModLook.Of(Bag.Equipped, bloodyLeft > 0f));
    }

    /// <summary>Smears the weapon in hand with fresh blood for some seconds after it struck the dead; zero or less wipes it clean.</summary>
    public void Bloody(float seconds)
    {
        bloodyLeft = seconds <= 0f ? 0f : Math.Max(bloodyLeft, seconds);
    }

    // Keeps the weapon in hand showing its condition: the wear stage and fresh blood change the painted weapon, so look again now and then.
    private void UpdateWeaponLook(float dt)
    {
        if (Throwing)
        {
            return;
        }

        bloodyLeft = Math.Max(0f, bloodyLeft - dt);
        weaponLookCheck -= dt;
        if (weaponLookCheck > 0f)
        {
            return;
        }

        weaponLookCheck = 0.4f;
        WeaponStyle style = Bag.Equipped?.Def.Style ?? WeaponStyle.None;
        int code = style == WeaponStyle.None ? 0 : ModLook.Of(Bag.Equipped, bloodyLeft > 0f);
        FigureKit worn = world.LocalKit();
        if (style != Weapon || code != WeaponCode || worn != Kit)
        {
            Kit = worn;
            SetWeapon(style, code);
        }
    }

    private void UpdateNameTag()
    {
        if (nameTag == null)
        {
            return;
        }

        nameTag.Modulate = ActionMarkerLayout.Counter(world.Lighting.Ambient);
        // An umbrella held up lifts the plate clear of its canopy.
        float raise = !Dead && tells.Active.HasFlag(FigureTell.Umbrella) ? umbrellaRaise : 0f;
        int row = NameTagRow();
        Vector2 size = nameTag.Texture.GetSize();
        float step = size.Y + 1f;
        nameTag.Position = new Vector2(0f, (Dead ? nameTagDeadHeight : nameTagHeight) - raise - (row * step));

        // The marker keeps its place, so a plate under it goes above it.
        if (GetTree().GetFirstNodeInGroup(ActionMarker.GroupName) is ActionMarker { Visible: true } marker)
        {
            nameTag.Position -= new Vector2(0f, NameTagRules.Raise(new Rect2(GlobalPosition + nameTag.Position - (size / 2f), size), row, step, marker.Bounds));
        }
    }

    // Players who stand together stack their plates, in the order of their peer ids, so every name can be read.
    private int NameTagRow()
    {
        List<PlayerActor> close = [.. world.Players.Values.Where(p => p.nameTag != null && p.Zone == Zone && Math.Abs(p.Position.Y - Position.Y) < 40f).OrderBy(p => p.PeerId)];
        int index = close.IndexOf(this);
        return index <= 0 ? 0 : NameTagRules.Level([.. close.Select(p => (p.Position.X, (float)p.nameTag!.Texture.GetWidth()))], index);
    }

    /// <summary>Gets how far this player's light reaches around them, which the kit they carry tells every machine.</summary>
    public float BeamRadius => (Kit & FigureKit.TacLamp) != 0 ? tacticalRadius : flashlightRadius;

    private void UpdateBeam()
    {
        bool visible = FlashlightOn && !Dead && !IsHiding && (IsLocal || Zone == world.Local.Zone);
        beam.Enabled = visible;
        if (visible)
        {
            beam.Energy = flashlightEnergy * FigureTellRules.BeamLevel(beamSeconds, beamClock, GameSettings.Current.ReduceFlashing);
            beam.Position = new Vector2(0f, crouched ? -18f : -26f);
            beam.TextureScale = BeamRadius * 2f / beam.Texture.GetWidth();
            FigureLift.SetBeam(GetInstanceId(), GlobalPosition + beam.Position, BeamRadius, beam.Energy);
        }
        else
        {
            FigureLift.RemoveBeam(GetInstanceId());
        }
    }

    /// <inheritdoc/>
    public override void _ExitTree()
        => FigureLift.RemoveBeam(GetInstanceId());

    private FigureTell dressed;

    /// <summary>Gets how wide a piece of the world this player's window shows, in world pixels: the standard width until their machine says otherwise.</summary>
    public float ViewWidth { get; set; } = CameraRules.ViewSize.X;

    /// <summary>Gets what the figure wears for its numbers: the gear of the bag, the marks of mastered skills and of the researched serum. A remote player's comes with their snapshot.</summary>
    public FigureKit Kit { get; private set; }

    /// <summary>Gets the look the figure is painted in now: the character's own, with the weather gear of the bag over it and the kit.</summary>
    public SurvivorLook ShownLook => FigureTellRules.Dressed(Look, dressed) with { Kit = Kit };

    /// <summary>Puts on the kit a remote player's machine told about and paints the figure again.</summary>
    public void SyncKit(FigureKit worn)
    {
        if (IsLocal || worn == Kit)
        {
            return;
        }

        Kit = worn;
        SetWeapon(Weapon, WeaponCode);
    }

    /// <summary>Changes how the character looks and redraws it.</summary>
    public void SetLook(SurvivorLook look)
    {
        Look = look;
        SetWeapon(Weapon, WeaponCode);
    }

    /// <summary>Sets the weapon shown in the hand; the code picks the look of one weapon item, zero shows the plain style.</summary>
    public void SetWeapon(WeaponStyle style, int code = 0)
    {
        Weapon = style;
        WeaponCode = code;
        sprite.ShowSurvivor(ShownLook, style, 22, code);
        PrepareGestures();
    }

    /// <summary>Applies damage from a zombie; returns true if this was a killing blow.</summary>
    public bool Hurt(float amount, float directionX)
    {
        if (Dead || invulnerable > 0f)
        {
            return false;
        }

        Health -= amount;
        invulnerable = 0.55f;
        hurtTime = 0.3f;
        sprite.Play(AnimClip.Hurt, true);
        Vector2 push = new(directionX * 7f, 0);
        TryMove(push);
        if (Health <= 0f)
        {
            Health = 0f;
            Die();
            return true;
        }

        return false;
    }

    /// <summary>Takes health away without staggering the player, for poison and fire; returns true if it was a killing blow.</summary>
    public bool Damage(float amount)
    {
        if (Dead)
        {
            return false;
        }

        Health -= amount * world.SkillDamageOverTime;
        if (Health > 0f)
        {
            return false;
        }

        Health = 0f;
        Die();
        return true;
    }

    /// <summary>Slows the player down for some seconds, as when a zombie has hold of them.</summary>
    public void Slow(float seconds)
        => slowTime = Math.Max(slowTime, seconds);

    /// <summary>Restores health, up to the maximum.</summary>
    public void Heal(float amount)
        => Health = Math.Min(world.MaxHealthNow, Health + amount);

    /// <summary>Brings a dead player back with some health.</summary>
    public void Revive(Vector2 position, int zone, float health)
    {
        Dead = false;
        SetHidden(false);
        Health = health;
        Stamina = MaxStamina;
        sprintGate.Reset();
        Zone = zone;
        Position = position;
        invulnerable = 2.5f;
        sprite.Play(AnimClip.Rise, true);
    }

    /// <summary>Sets the remote state received from the network.</summary>
    public void ApplyState(int zone, Vector2 position, bool faceRight, AnimClip clip, float health, bool hidden = false, bool crouch = false, WeaponStyle? held = null, int heldCode = 0, int work = 0, uint tells = 0, uint kit = 0, byte needs = 0)
    {
        SetHidden(hidden);
        SyncWork(work);
        SyncTells(tells, needs);
        SyncKit((FigureKit)kit);
        crouched = crouch;
        if (heldCode > 0)
        {
            heldCode = ModLook.WithCondition(heldCode, FigureTellRules.WeaponWearOf(conditionTells), (conditionTells & FigureTell.WeaponBloody) != 0);
        }
        if (held is { } style && (style != Weapon || heldCode != WeaponCode) && !IsLocal)
        {
            SetWeapon(style, heldCode);
        }

        if (zone != Zone)
        {
            Zone = zone;
            Position = position;
            world.OnActorZoneChanged(this, zone);
        }

        bool first = !hasTarget;
        targetPosition = position;
        hasTarget = true;
        sprite.Face(faceRight);
        Health = health;
        (clip, SearchStance stance) = SearchStanceRules.FromWire(clip);
        (clip, FigureSwing told) = SwingRules.FromWire(clip);
        if (clip == AnimClip.Die)
        {
            Dead = true;
            StopWork();
        }
        else if (Dead)
        {
            Dead = false;
        }

        bool starts = clip == AnimClip.Attack && sprite.Clip != AnimClip.Attack;
        if (starts)
        {
            swing = told;
            sprite.AttackDuration = told == FigureSwing.Throw ? ThrowSeconds : 0.45f;

            // A throw has its own sound from the thrower.
            if (!IsLocal && told != FigureSwing.Throw && Weapon is not (WeaponStyle.Pistol or WeaponStyle.Rifle or WeaponStyle.Shotgun or WeaponStyle.Crossbow))
            {
                world.PlaySound(SoundPicks.Swing(Weapon), Position, Zone);
            }
        }

        sprite.Play(clip);
        if (clip == AnimClip.Search)
        {
            ShowStance(stance);
        }

        // Someone already down when this machine first hears of them lies there; they do not fall again for a late joiner.
        if (first && clip == AnimClip.Die)
        {
            sprite.Step(2f);
        }

        if (starts)
        {
            ShowSwing();
        }
    }

    private void UpdateRemote(float dt)
    {
        if (hasTarget)
        {
            Position = Position.DistanceTo(targetPosition) > 120 ? targetPosition : Position.Lerp(targetPosition, Math.Min(1f, dt * 14f));
        }
    }

    private void UpdateLocal(float dt)
    {
        invulnerable = Math.Max(0, invulnerable - dt);
        hurtTime = Math.Max(0, hurtTime - dt);
        slowTime = Math.Max(0, slowTime - dt);
        attackCooldown = Math.Max(0, attackCooldown - dt);
        if (Dead)
        {
            deadTime += dt;
            return;
        }

        bool blocked = world.InputBlocked;
        Vector2 input = blocked ? Vector2.Zero : Input.GetVector(GameInput.Left, GameInput.Right, GameInput.Up, GameInput.Down);
        bool attacking = sprite.Clip == AnimClip.Attack && !sprite.Finished;
        crouched = !blocked && !Busy && Input.IsActionPressed(GameInput.Crouch);
        sprintGate.Recover(Stamina);
        bool wantSprint = !blocked && !crouched && !world.Pushing(this) && Input.IsActionPressed(GameInput.Sprint) && sprintGate.Allows(Stamina) && input != Vector2.Zero && !attacking;
        sprinting = wantSprint;
        if (sprinting && !world.Discoveries.Has(DiscoveryFlag.Sprint))
        {
            world.Discover(DiscoveryFlag.Sprint);
        }

        moving = input != Vector2.Zero;
        if (sprinting)
        {
            Stamina = Math.Max(0, Stamina - (26f * dt));
            staminaDelay = 0.9f;
        }
        else
        {
            staminaDelay = Math.Max(0, staminaDelay - dt);
            if (staminaDelay <= 0f)
            {
                Stamina = Math.Min(MaxStamina, Stamina + (22f * dt * world.Campaign.StaminaMultiplier * world.EventStamina * world.IllnessStamina * world.SurvivalStamina * world.Buffs.Stamina * world.Vitals.Stamina));
            }
        }

        float speed = (sprinting ? 1.62f : 1f) * SpeedFactor * FigureTellRules.SpeedFactor(crouched) * world.PushSpeed(this);
        if (slowTime > 0f)
        {
            speed *= 0.5f;
        }

        if (attacking)
        {
            speed *= 0.3f;
        }
        else if (hurtTime > 0f)
        {
            speed *= 0.5f;
        }

        if (moving)
        {
            Vector2 step = new(input.X * 84f * speed * dt, input.Y * 84f * speed * dt);
            // Turned first, so a held cart is tried on the side it will stand on.
            if (Math.Abs(input.X) > 0.15f && !attacking && world.CartCanTurn(this, input.X > 0))
            {
                sprite.Face(input.X > 0);
            }

            TryMove(step);
        }

        if (attacking)
        {
            return;
        }

        if (hurtTime > 0f)
        {
            return;
        }

        if (!blocked && Input.IsActionPressed(GameInput.Attack) && attackCooldown <= 0f && !Busy)
        {
            world.ReleaseCart();
            StartAttack();
            return;
        }

        if (sprite.Clip == AnimClip.Rise && !sprite.Finished)
        {
            return;
        }

        sprite.Play(moving ? (sprinting ? AnimClip.Run : AnimClip.Walk) : (Busy && !world.BusyUpright) || Working ? AnimClip.Search : AnimClip.Idle);
        if (sprite.Clip == AnimClip.Search)
        {
            ShowStance(world.SearchingStance);
        }
    }

    private void StartAttack()
    {
        if (HeldRanged is { } ranged)
        {
            StartShot(ranged);
            return;
        }

        ItemDef? weapon = Bag.Equipped?.Def;
        float cooldown = (weapon?.Cooldown ?? Unarmed.Cooldown) * world.SkillSwing;
        attackCooldown = cooldown;
        sprite.AttackDuration = Math.Max(0.32f, cooldown * 0.92f);
        swing = SwingRules.ForMelee(world.Skills.Level(SkillKind.Melee));
        if (swing == FigureSwing.None)
        {
            swing = SwingRules.Plain(plainBlows++);
        }

        sprite.Play(AnimClip.Attack, true);
        ShowSwing();
        world.PlaySound(SoundPicks.Swing(Weapon), Position, Zone);
    }

    private void OnHit()
    {
        // The head of a heavy chop meets the ground, on every machine that sees it.
        if (Swing == FigureSwing.Heavy && !Dead)
        {
            world.SpawnImpactDust(Zone, Position + new Vector2(sprite.FacingRight ? 20f : -20f, 0f));
        }

        // A throw borrows the swing of an empty hand, which must not also land a punch.
        if (!IsLocal || Dead || Throwing)
        {
            return;
        }

        world.OnLocalAttackHit(this);
    }

    private void Die()
    {
        Dead = true;
        SetHidden(false);
        StopWork();
        deadTime = 0;
        sprite.Play(AnimClip.Die, true);
        world.OnLocalPlayerDied(this);
    }

    private bool CanStep(Vector2 target)
        => world.CanMove(Zone, Position, target, false) && world.CartCanFollow(this, Position, target);

    private void TryMove(Vector2 step)
    {
        Vector2 target = Position + step;
        if (CanStep(target))
        {
            Position = target;
            return;
        }

        Vector2 xOnly = new(Position.X + step.X, Position.Y);
        if (step.X != 0 && CanStep(xOnly))
        {
            Position = xOnly;
            return;
        }

        Vector2 yOnly = new(Position.X, Position.Y + step.Y);
        if (step.Y != 0 && CanStep(yOnly))
        {
            Position = yOnly;
        }
    }
}
