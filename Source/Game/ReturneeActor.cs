namespace Markwardt.ZombieSurvival;

/// <summary>Someone who has come home after the beacon, at work on the pavement before their building by day. Pure scenery that every machine draws alike from the seed and the clock: it has no body, blocks nothing and slips indoors at night or when the dead come near.</summary>
public sealed partial class ReturneeActor : Node2D
{
    private static readonly float paceReach = 18f;

    private readonly ActorSprite sprite = new();

    private readonly GameWorld world;

    private readonly SurvivorLook look;

    private readonly int zone;

    private readonly float postX;

    private float checkTimer;

    private NpcIdlePose shown = NpcIdlePose.None;

    private WorldEventKind shownIn;

    private float paceTime;

    private WorkStand? stand;

    /// <summary>Creates the person of a building at their spot on the pavement.</summary>
    public ReturneeActor(GameWorld world, int zone, int building, Vector2 position)
    {
        this.world = world;
        this.zone = zone;
        postX = position.X;
        Building = building;
        Name = $"Returnee{building}";
        AddChild(sprite);
        SeededRandom random = SeededRandom.From(world.Seed, 9041, building);
        look = PeopleOutfits.Vary(SurvivorLook.Random(random), building + 7);
        sprite.ShowSurvivor(look, WeaponStyle.None);
        sprite.FollowWeather(() => world.SkyOver(zone));
        sprite.Face(random.Chance(0.5f));
        sprite.Step(building * 0.23f);
        Position = position;
        Visible = false;
        ZIndex = world.ActorLayer(zone, position);
    }

    /// <summary>Gets the building they came home to.</summary>
    public int Building { get; }

    /// <summary>Gets the pose shown now.</summary>
    public NpcIdlePose Pose => shown;

    /// <summary>Gets whether they are out of doors now.</summary>
    public bool Out => Visible;

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        checkTimer -= dt;
        if (checkTimer <= 0f)
        {
            checkTimer = 0.5f;
            Visible = HomecomingRules.Daytime(world.BaseHour) && !world.DeadNear(zone, Position, HomecomingRules.DangerRange);
        }

        if (!Visible)
        {
            return;
        }

        Show(HomecomingRules.PoseAt(world.Seed, Building, world.PlayedSeconds), dt);
        sprite.Step(dt);
    }

    private void Show(NpcIdlePose pose, float dt)
    {
        if (pose == NpcIdlePose.Pace)
        {
            // A short walk to and fro before the door.
            if (shown != pose)
            {
                shown = pose;
                sprite.SetPose(null);
                KeepStand(pose);
            }

            paceTime += dt;
            float phase = paceTime * 0.2f % 1f;
            float x = postX + ((phase < 0.5f ? (phase * 4f) - 1f : 3f - (phase * 4f)) * paceReach);
            sprite.Face(phase < 0.5f);
            sprite.Play(AnimClip.Walk);
            Position = new Vector2(MathF.Round(x), Position.Y);
            return;
        }

        sprite.Play(AnimClip.Idle);
        if (shown == pose && shownIn == sprite.DressedFor && sprite.Posing)
        {
            return;
        }

        // The pose is painted in the background the first time, so ask until it is there.
        if (IdleArt.Frames(sprite.Worn(look), pose) is { } frames)
        {
            shown = pose;
            shownIn = sprite.DressedFor;
            Position = new Vector2(postX, Position.Y);
            sprite.SetPose(frames, NpcIdleRules.Rate(pose));
            KeepStand(pose);
        }
    }

    // Whoever hammers or stirs on the pavement has brought an anvil or a pot out, and takes it in again afterwards.
    private void KeepStand(NpcIdlePose pose)
    {
        stand?.QueueFree();
        stand = null;
        if (WorkStand.Needs(pose))
        {
            stand = new WorkStand(pose, sprite.FacingRight);
            AddChild(stand);
        }
    }
}
