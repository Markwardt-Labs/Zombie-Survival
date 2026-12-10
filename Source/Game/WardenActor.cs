namespace Markwardt.ZombieSurvival;

/// <summary>A warden on the street in front of the base: a police cap and shirt that walk the stretch to and fro, or stand beside the gate on an inspection day. Pure scenery that every machine draws alike from the seed and the clock; it has no body and blocks nothing.</summary>
public sealed partial class WardenActor : Node2D
{
    private readonly ActorSprite sprite = new();

    private readonly GameWorld world;

    private readonly int index;

    private readonly float left;

    private readonly float right;

    private readonly float doorX;

    private readonly int zone;

    private bool standing;

    private Sprite2D? board;

    /// <summary>Creates the warden number of a patrol on the stretch of street.</summary>
    public WardenActor(GameWorld world, int zone, int index, float left, float right, float doorX)
    {
        this.world = world;
        this.zone = zone;
        this.index = index;
        this.left = left;
        this.right = right;
        this.doorX = doorX;
        Name = $"Warden{index}";
        AddChild(sprite);
        sprite.ShowSurvivor(WardenPatrolRules.Look(world.Seed, index), WeaponStyle.None);
        sprite.FollowWeather(() => world.SkyOver(zone));
        sprite.Step(index * 0.31f);
        Position = new Vector2(doorX, CityMap.LaneY);
        ZIndex = world.ActorLayer(zone, Position);
    }

    /// <summary>Gets the number of the warden in the patrol.</summary>
    public int Index => index;

    /// <summary>Gets whether the warden stands at the gate instead of walking.</summary>
    public bool Standing
    {
        get => standing;
        set => standing = value;
    }

    public override void _Process(double delta)
    {
        float time = (float)(Time.GetTicksMsec() / 1000.0);
        float target = WardenPatrolRules.X(index, time, left, right, doorX, standing);
        float step = WardenPatrolRules.Pace * (float)delta * 2f;
        float x = Mathf.MoveToward(Position.X, target, standing ? step : 1000f);
        bool moving = Math.Abs(x - Position.X) > 0.01f;
        Position = new Vector2(x, CityMap.LaneY);
        if (standing)
        {
            sprite.Face(doorX >= x);
            sprite.Play(AnimClip.Idle);
        }
        else
        {
            sprite.Face(WardenPatrolRules.WalksRight(index, time, left, right));
            sprite.Play(moving ? AnimClip.Walk : AnimClip.Idle);
        }

        sprite.Step((float)delta);
        UpdateBoard();
        ZIndex = world.ActorLayer(zone, Position);
    }

    /// <summary>Gets whether the warden holds a clipboard, as an inspector at the gate does.</summary>
    public bool HoldsBoard => board is { Visible: true };

    // An inspecting warden stands at the gate with a clipboard held to the chest; a patrolling one carries nothing.
    private void UpdateBoard()
    {
        if (!standing)
        {
            if (board != null)
            {
                board.Visible = false;
            }

            return;
        }

        if (board == null)
        {
            board = new Sprite2D { Texture = BaseDetailArt.Texture(BaseDetailArt.Tool(CrewTool.Clipboard)), Centered = false, ZIndex = 1 };
            AddChild(board);
        }

        board.Visible = true;
        float side = sprite.FacingRight ? 1f : -1f;
        board.FlipH = side < 0f;
        Vector2 grip = BaseDetailArt.Grip(CrewTool.Clipboard);
        board.Position = new Vector2((side * 6f) - (side > 0f ? grip.X : board.Texture.GetWidth() - grip.X), -(sprite.BodyHeight * 0.5f) - grip.Y);
    }
}
