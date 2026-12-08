namespace Markwardt.ZombieSurvival;

/// <summary>A recruited survivor shown at work inside the base: idles, turns toward a player who comes near and now and then searches or rests. Only a figure, so it has no effect on the game.</summary>
public sealed partial class CrewActor : Node2D
{
    private readonly ActorSprite sprite = new();

    private readonly GameWorld world;

    private float checkTimer;

    private float actionTimer;

    private float actionLeft;

    private int beat;

    public CrewActor(GameWorld world, SurvivorMember member, int zone, Vector2 position, RoutineActivity activity = RoutineActivity.Chatting)
    {
        Activity = activity;
        Trade = member.Trade;
        this.world = world;
        MemberId = member.Id;
        Zone = zone;
        Role = member.Role;
        Position = position;
        Name = $"Crew{member.Id}";
        AddChild(sprite);
        sprite.ShowSurvivor(SurvivorLook.Decode(member.Look), WeaponStyle.None);
        sprite.Face(member.Id % 2 == 0);
        sprite.Step(member.Id * 0.29f);
        actionTimer = 4f + (member.Id % 7);
        ZIndex = world.ActorLayer(zone, position);
    }

    /// <summary>Gets what the survivor was doing when the figure was made.</summary>
    public RoutineActivity Activity { get; }

    /// <summary>Gets the trade of the survivor.</summary>
    public SurvivorTrade Trade { get; }

    /// <summary>Gets the roster id of the survivor.</summary>
    public int MemberId { get; }

    /// <summary>Gets the zone the survivor stands in.</summary>
    public int Zone { get; }

    /// <summary>Gets the role the survivor had when the figure was made.</summary>
    public SurvivorRole Role { get; }

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        sprite.Step(dt);
        if (actionLeft > 0f)
        {
            actionLeft -= dt;
            if (actionLeft <= 0f)
            {
                sprite.Play(AnimClip.Idle);
            }
        }
        else
        {
            actionTimer -= dt;
            if (actionTimer <= 0f && (RoutinePlan.IsWork(Activity) || Role is SurvivorRole.Crafter or SurvivorRole.Engineer or SurvivorRole.Farmer))
            {
                actionTimer = RoutinePlan.IsWork(Activity) ? 4f + (MemberId % 3) : 7f + (MemberId % 5);
                actionLeft = 1.6f;
                sprite.Play(AnimClip.Search);
                string? sound = RoutinePlan.WorkSound(Activity, Role, Trade, beat++);
                if (sound != null && world.Local.Zone == Zone && world.Local.Position.DistanceTo(Position) < 360f)
                {
                    world.PlaySound(sound, Position, Zone, 0.35f);
                }
            }
            else if (actionTimer <= 0f)
            {
                actionTimer = 9f;
            }
        }

        checkTimer -= dt;
        if (checkTimer <= 0f)
        {
            checkTimer = 0.4f;
            if (world.Local.Zone == Zone && world.Local.Position.DistanceTo(Position) < 140f)
            {
                sprite.Face(world.Local.Position.X >= Position.X);
            }
        }
    }
}
