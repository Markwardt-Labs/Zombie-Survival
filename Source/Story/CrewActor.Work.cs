namespace Markwardt.ZombieSurvival;

public sealed partial class CrewActor
{
    private Node2D? toolPivot;

    private Sprite2D? toolSprite;

    private BasePropFx? sparks;

    private Vector2? anchor;

    private float workClock;

    private float soundTimer;

    private bool struck;

    private float? stationX;

    /// <summary>Gets what the survivor does with their hands at their station.</summary>
    public CrewPose Pose { get; private set; }

    /// <summary>Gets what the survivor holds at work.</summary>
    public CrewTool Tool { get; private set; }

    /// <summary>Gets whether the survivor holds a tool or a bowl in their hands.</summary>
    public bool HoldsTool => toolSprite != null;

    /// <summary>Gets whether the survivor carries a rifle on watch.</summary>
    public bool Armed => BaseCrewRules.Armed(Pose);

    /// <summary>Gets where the survivor stands guard or walks the beat from, once placed.</summary>
    public Vector2? Anchor => anchor;

    // A dead or knocked down survivor lets go of the tool.
    private void HideTool(bool hidden)
    {
        if (toolPivot != null)
        {
            toolPivot.Visible = !hidden;
        }
    }

    /// <summary>Tells the figure where its station stands, so it faces its work.</summary>
    public void SetStation(float x)
        => stationX = x;

    /// <summary>Returns the weapon look a survivor of an activity at an hour is drawn with: guards carry a rifle.</summary>
    public static WeaponStyle WeaponOf(RoutineActivity activity, float hour, Specialist? specialist = null)
        => BaseCrewRules.Armed(BaseCrewRules.PoseOf(activity, hour, specialist)) ? WeaponStyle.Rifle : WeaponStyle.None;

    // The pose and tool follow the activity of the routine; the figure of a guard is made with its rifle by the caller.
    private void DressWork(SurvivorMember member)
    {
        // A keeper holds the post instead of walking a beat.
        Pose = Keeper ? CrewPose.Watch : BaseCrewRules.PoseOf(Activity, world.BaseHour, member.Specialist);
        Tool = BaseCrewRules.ToolOf(Pose, member.Role, member.Specialist);
        if (Tool == CrewTool.Bowl)
        {
            Tool = BaseCrewRules.BowlFor(member.Missed);
        }

        if (Tool == CrewTool.None)
        {
            return;
        }

        toolPivot = new Node2D { ZIndex = 1 };
        toolSprite = new Sprite2D { Texture = BaseDetailArt.Texture(BaseDetailArt.Tool(Tool)), Centered = false, Position = -BaseDetailArt.Grip(Tool) };
        toolPivot.AddChild(toolSprite);
        AddChild(toolPivot);
        if (Tool is CrewTool.Hammer or CrewTool.Wrench)
        {
            sparks = new BasePropFx(BaseFx.Sparks, member.Id * 13) { Active = false, ZIndex = 1 };
            AddChild(sparks);
        }

        UpdateTool();
    }

    // Plays the clip of the pose and moves the tool in the hand, the guard along the beat and the sparks at the blow.
    private void UpdateWork(float dt)
    {
        if (Pose == CrewPose.Stand)
        {
            return;
        }

        // A loyal one swings faster and walks the beat brisker, as the extra work they do.
        workClock += dt * (Loyal ? RequestRules.LoyalPace : 1f);
        anchor ??= Position;
        bool near = world.Local.Zone == Zone && world.Local.Position.DistanceTo(Position) < 140f;
        switch (Pose)
        {
            case CrewPose.Patrol:
                (float offset, bool walking, bool right) = BaseCrewRules.Patrol(MemberId, workClock + (MemberId * 1.3f));
                Position = new Vector2(MathF.Round(anchor.Value.X + offset), anchor.Value.Y);
                sprite.Play(walking ? AnimClip.Walk : AnimClip.Idle);
                if (walking || !near)
                {
                    sprite.Face(walking ? right : !right);
                }

                break;
            case CrewPose.Watch:
                sprite.Play(AnimClip.Idle);
                if (!near)
                {
                    sprite.Face(MemberId % 2 == 0);
                }

                break;
            default:
                sprite.Play(BaseCrewRules.Bends(Pose) ? AnimClip.Search : AnimClip.Idle);
                if (!near && stationX is { } x)
                {
                    sprite.Face(x >= Position.X);
                }

                break;
        }

        soundTimer -= dt;
        if (soundTimer <= 0f && BaseCrewRules.SwingRate(Pose) > 0f && Pose is not (CrewPose.Eat or CrewPose.Study))
        {
            soundTimer = 4f + (MemberId % 3);
            string? sound = RoutinePlan.WorkSound(Activity, Role, Trade, beat++);
            if (sound != null && world.Local.Zone == Zone && world.Local.Position.DistanceTo(Position) < 360f)
            {
                world.PlaySound(sound, Position, Zone, 0.35f);
            }
        }

        UpdateTool();
    }

    private void UpdateTool()
    {
        if (toolPivot == null)
        {
            return;
        }

        bool right = sprite.FacingRight;
        float height = sprite.BodyHeight;
        bool bent = BaseCrewRules.Bends(Pose);
        float swing = BaseCrewRules.Swing(Pose, workClock + (MemberId * 0.37f));
        float side = right ? 1f : -1f;
        float hand = Pose == CrewPose.Eat ? 0.52f : bent ? 0.32f : 0.46f;
        float bob = Pose == CrewPose.Eat && Tool == CrewTool.Bowl ? MathF.Round(MathF.Max(0f, swing * 5f)) : 0f;
        toolPivot.Position = new Vector2(MathF.Round(side * (Pose == CrewPose.Eat ? 6f : 7f)), -MathF.Round(height * hand) - bob);
        toolPivot.Scale = new Vector2(side, 1f);
        toolPivot.Rotation = Pose == CrewPose.Eat ? 0f : side * swing;
        if (sparks != null)
        {
            sparks.Position = new Vector2(MathF.Round(side * 14f), -MathF.Round(height * 0.2f));
            bool strike = BaseCrewRules.Strikes(Pose, workClock + (MemberId * 0.37f));
            if (strike && !struck)
            {
                sparks.Burst();
            }

            struck = strike;
        }
    }
}
