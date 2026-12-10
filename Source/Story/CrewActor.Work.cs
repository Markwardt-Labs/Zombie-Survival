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

    private GestureFrames? labour;

    private string? labourOf;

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

    // A survivor who drops the work (a fight, a run, a fall, a scuffle) puts the tool down and the arms stop going through it.
    private void HideTool(bool hidden)
    {
        if (toolPivot != null)
        {
            toolPivot.Visible = !hidden;
        }
    }

    /// <summary>Gets whether the arms of the survivor go through the work now, with the tool in the hand.</summary>
    public bool Working => sprite.Labouring;

    /// <summary>Gets the frame of the work shown now.</summary>
    public int WorkFrame => sprite.Frame;

    /// <summary>Gets where the tool is held, from the feet of the survivor.</summary>
    public Vector2 ToolGrip => toolPivot?.Position ?? Vector2.Zero;

    /// <summary>Gets whether the tool is drawn: not while the survivor fights, runs, scuffles or lies hurt.</summary>
    public bool ToolShown => toolPivot is { Visible: true };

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
        // One with a sick stomach does no work and eats nothing until they are over it.
        Pose = Keeper ? CrewPose.Watch : member is { Missed: > 0, Sick: true } ? CrewPose.Stand : BaseCrewRules.PoseOf(Activity, world.BaseHour, member.Specialist);

        // Nobody hammers, hoes or stirs the air: without the bench, bed or pot beside them they only stand by.
        if (!atStation && BaseCrewRules.NeedsStation(Pose))
        {
            Pose = CrewPose.Stand;
        }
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
                sprite.Gait = 0.55f;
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
                Labour(near);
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

    // Goes through the work at the station: the painted frames once they are ready, until then the crouch or stand of the sheet.
    private void Labour(bool near)
    {
        if (BaseCrewRules.Labours(Pose) && sprite.Person is { } person)
        {
            // Painted again when the person changes clothes.
            if (labourOf != person.Key)
            {
                labour = null;
                labourOf = person.Key;
            }

            labour ??= GestureArt.Work(person, Pose);
        }

        if (labour != null)
        {
            sprite.Play(AnimClip.Idle);

            // One who went without has nothing to spoon up and only sits over the empty bowl.
            float rate = Tool == CrewTool.EmptyBowl ? 0f : BaseCrewRules.WorkRate(Pose) * (Loyal ? RequestRules.LoyalPace : 1f);
            sprite.SetWork(labour, rate);
        }
        else
        {
            sprite.Play(BaseCrewRules.Bends(Pose) ? AnimClip.Search : AnimClip.Idle);
        }

        // Friends and rivals at the table keep to each other; anyone else keeps their eyes on the work.
        if (gazeLeft <= 0f && stationX is { } x && (mood == CrewMood.Plain || !near))
        {
            sprite.Face(x >= Position.X);
        }
    }

    private void UpdateTool()
    {
        if (toolPivot == null)
        {
            return;
        }

        bool right = sprite.FacingRight;
        float side = right ? 1f : -1f;
        float height = sprite.BodyHeight;
        bool strike;
        if (sprite.Labouring && labour != null)
        {
            int frame = sprite.Frame % labour.Hands.Length;
            Vector2 hand = labour.Hands[frame];
            float aim = BaseCrewRules.ToolAim(Pose, frame);
            toolPivot.Position = sprite.OnBody(new Vector2(side * hand.X, hand.Y)).Round();
            toolPivot.Scale = new Vector2(side, 1f);
            toolPivot.Rotation = side * Mathf.DegToRad(aim - BaseCrewRules.PictureAim(Tool));
            strike = Pose == CrewPose.Hammer && frame == labour.HitFrame;
            if (sparks != null)
            {
                // The head of the tool is a short way along the way it points.
                sparks.Position = toolPivot.Position + new Vector2(side * MathF.Cos(Mathf.DegToRad(aim)), MathF.Sin(Mathf.DegToRad(aim))) * 10f;
            }
        }
        else
        {
            bool bent = BaseCrewRules.Bends(Pose);
            float swing = BaseCrewRules.Swing(Pose, workClock + (MemberId * 0.37f));
            float hand = Pose == CrewPose.Eat ? 0.52f : bent ? 0.32f : 0.46f;
            float bob = Pose == CrewPose.Eat && Tool == CrewTool.Bowl ? MathF.Round(MathF.Max(0f, swing * 5f)) : 0f;
            toolPivot.Position = new Vector2(MathF.Round(side * (Pose == CrewPose.Eat ? 6f : 7f)), -MathF.Round(height * hand) - bob);
            toolPivot.Scale = new Vector2(side, 1f);
            toolPivot.Rotation = Pose == CrewPose.Eat ? 0f : side * swing;
            strike = BaseCrewRules.Strikes(Pose, workClock + (MemberId * 0.37f));
            if (sparks != null)
            {
                sparks.Position = new Vector2(MathF.Round(side * 14f), -MathF.Round(height * 0.2f));
            }
        }

        if (sparks != null)
        {
            if (strike && !struck)
            {
                sparks.Burst();
            }

            struck = strike;
        }
    }
}
