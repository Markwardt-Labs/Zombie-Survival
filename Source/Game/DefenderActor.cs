namespace Markwardt.ZombieSurvival;

/// <summary>A guard of the base standing in the street in front of its door during a raid. It is only a figure: the host decides what is killed, and each machine plays the blows.</summary>
public sealed partial class DefenderActor : Node2D
{
    private readonly ActorSprite sprite = new();

    private readonly GameWorld world;

    public DefenderActor(GameWorld world, SurvivorMember member, int zone, Vector2 position)
    {
        this.world = world;
        Id = member.Id;
        Zone = zone;
        Name = $"Defender{member.Id}";
        Position = position;
        AddChild(sprite);
        sprite.SetFrames(ArtLibrary.Survivor(SurvivorLook.Decode(member.Look), PartyRules.WeaponFor(member.Trade)));
        sprite.Step(member.Id * 0.29f);
        sprite.AttackDuration = 0.4f;
        ZIndex = world.ActorLayer(zone, position);
    }

    /// <summary>Gets the roster id of the survivor.</summary>
    public int Id { get; }

    public int Zone { get; }

    public bool FacingRight => sprite.FacingRight;

    public AnimClip Clip => sprite.Clip;

    /// <summary>Turns the defender toward an x.</summary>
    public void LookAt(float x)
    {
        if (Math.Abs(x - Position.X) > 2f)
        {
            sprite.Face(x >= Position.X);
        }
    }

    /// <summary>Swings or fires at an x.</summary>
    public void Strike(float x)
    {
        LookAt(x);
        sprite.Play(AnimClip.Attack, true);
    }

    public override void _Process(double delta)
    {
        sprite.Step((float)delta);
        if (sprite.Clip == AnimClip.Attack && sprite.Finished)
        {
            sprite.Play(AnimClip.Idle);
        }
    }
}
