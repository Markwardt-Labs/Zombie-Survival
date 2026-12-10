namespace Markwardt.ZombieSurvival;

/// <summary>A guard of the base standing in the street in front of its door during a raid. It is only a figure: the host decides what is killed, and each machine plays the blows.</summary>
public sealed partial class DefenderActor : Node2D
{
    private readonly ActorSprite sprite = new();

    private readonly GameWorld world;

    private readonly SurvivorLook look;

    private readonly WeaponStyle melee;

    private float gunLeft;

    /// <summary>The seconds a guard keeps the rifle up after a shot before taking the hand weapon again.</summary>
    public static readonly float GunSeconds = 2.5f;

    public DefenderActor(GameWorld world, SurvivorMember member, int zone, Vector2 position)
    {
        this.world = world;
        Id = member.Id;
        Zone = zone;
        Name = $"Defender{member.Id}";
        Position = position;
        AddChild(sprite);
        look = world.WorkLook(member);
        melee = PartyRules.WeaponFor(member.Trade);
        sprite.ShowSurvivor(look, melee);
        sprite.PrepareSwings();
        sprite.FollowWeather(() => world.SkyOver(zone));

        // The rifle for the far ones is painted ahead, in this weather and any after it, so it is in the hands with the first shot.
        sprite.KeepReady(melee, WeaponStyle.Rifle);
        sprite.Step(member.Id * 0.29f);
        sprite.AttackDuration = 0.4f;
        ZIndex = world.ActorLayer(zone, position);
    }

    /// <summary>Gets the roster id of the survivor.</summary>
    public int Id { get; }

    public int Zone { get; }

    public bool FacingRight => sprite.FacingRight;

    public AnimClip Clip => sprite.Clip;

    /// <summary>Gets whether the guard holds a rifle, as after a shot.</summary>
    public bool Gunning => gunLeft > 0f;

    /// <summary>Gets the way of striking of the swing now playing.</summary>
    public FigureSwing Swing => sprite.AskedSwing;

    /// <summary>Turns the defender toward an x.</summary>
    public void LookAt(float x)
    {
        if (Math.Abs(x - Position.X) > 2f)
        {
            sprite.Face(x >= Position.X);
        }
    }

    /// <summary>Swings or fires at an x. A shot is fired from a rifle, never from the hand weapon. The host counts the blows of the defense and sends the count with each, so every machine, a late one too, swings alike.</summary>
    public void Strike(float x, bool shot = false, int blow = 0)
    {
        LookAt(x);
        if (shot)
        {
            if (gunLeft <= 0f)
            {
                sprite.ShowSurvivor(look, WeaponStyle.Rifle);
            }

            gunLeft = GunSeconds;
            sprite.Play(AnimClip.Attack, true);
            return;
        }

        PutGunDown();
        sprite.Strike(blow + Id);
    }

    private void PutGunDown()
    {
        if (gunLeft > 0f)
        {
            gunLeft = 0f;
            sprite.ShowSurvivor(look, melee);
        }
    }

    public override void _Process(double delta)
    {
        sprite.Step((float)delta);
        if (gunLeft > 0f && gunLeft <= (float)delta)
        {
            PutGunDown();
        }
        else
        {
            gunLeft = Math.Max(0f, gunLeft - (float)delta);
        }

        if (sprite.Clip == AnimClip.Attack && sprite.Finished)
        {
            sprite.Play(AnimClip.Idle);
        }
    }
}
