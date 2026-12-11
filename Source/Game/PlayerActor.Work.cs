namespace Markwardt.ZombieSurvival;

public sealed partial class PlayerActor
{
    private float workLeft;

    private float workClock;

    private bool workStruck;

    private Node2D? workPivot;

    private HeldArm? workArm;

    private BasePropFx? workSparks;

    private CrewTool workTool;

    private bool workBends = true;

    /// <summary>Gets whether the player is at a short piece of work at the base: a bench repair, a fitted mod, a deposit into the stash.</summary>
    public bool Working => workLeft > 0f && workBends;

    /// <summary>Gets the tool the player holds for the work, or none.</summary>
    public CrewTool WorkTool => workLeft > 0f && !Dead ? workTool : CrewTool.None;

    /// <summary>Gets the work of the player as the one byte that peers receive: the tool in the low seven bits, the top bit set when the figure bends to the job, zero for no work.</summary>
    /// <summary>Gets the byte the other machines read: the tool in the low six bits, whether the figure bends over it, and whether it sits on the ground.</summary>
    public byte WorkWire => (byte)((WorkTool == CrewTool.None ? 0 : (int)WorkTool | (workBends ? 0x80 : 0)) | (Sitting ? sitBit : 0));

    /// <summary>Follows the work of a remote player from the byte of <see cref="WorkWire"/>: starts the tool when it appears, keeps it while the byte keeps coming and lets it go a moment after it stops.</summary>
    public void SyncWork(int wire)
    {
        CrewTool tool = (CrewTool)(wire & 0x3F);
        if (IsLocal)
        {
            return;
        }

        SetSitting((wire & sitBit) != 0);

        if (tool == CrewTool.None || !Enum.IsDefined(tool))
        {
            workLeft = Math.Min(workLeft, 0.12f);
            return;
        }

        if (workLeft <= 0f || workTool != tool)
        {
            StartWork(tool, 0.45f, (wire & 0x80) != 0);
        }
        else
        {
            workLeft = Math.Max(workLeft, 0.45f);
            workBends = (wire & 0x80) != 0;
        }
    }

    /// <summary>Gets or sets how far a held rod bends toward the water under the pull of the line, from 0 to 1.</summary>
    public float RodBend { get; set; }

    /// <summary>Gets where the tip of a held rod is in the world, so the fishing line can leave it.</summary>
    public Vector2 RodTip
        => Position + new Vector2((sprite.FacingRight ? 1f : -1f) * (FieldUseLook.Reach(CrewTool.Rod) + 11f + MathF.Round(RodBend * 4f)), -MathF.Round(sprite.BodyHeight * FieldUseLook.Height(CrewTool.Rod)) - 17f + MathF.Round(RodBend * 11f));

    /// <summary>Puts the tool of the work away at once, as when a cast is given up.</summary>
    public void StopWork()
    {
        workLeft = 0f;
        if (workPivot != null)
        {
            workPivot.Visible = false;
        }

        if (workArm != null)
        {
            workArm.Visible = false;
        }
    }

    /// <summary>Starts a short piece of work: the figure bends to the job with the tool in hand, and a hammer throws sparks at each blow.</summary>
    public void StartWork(CrewTool tool, float seconds, bool bends = true)
    {
        bool fresh = workLeft <= 0f || workTool != tool;
        workBends = bends;
        workLeft = Math.Max(workLeft, seconds);
        workClock = 0f;
        workStruck = false;
        if (workTool != tool && workPivot != null)
        {
            workPivot.QueueFree();
            workPivot = null;
            workSparks?.QueueFree();
            workSparks = null;
        }

        workTool = tool;
        if (fresh && FieldUseLook.IsReload(tool) && GetParent() is { } ground)
        {
            ground.AddChild(new SpentRounds(Position + new Vector2(sprite.FacingRight ? 8f : -8f, 0f), tool, sprite.BodyHeight * 0.45f) { ZIndex = ZIndex });
        }

        if (tool == CrewTool.None || workPivot != null)
        {
            return;
        }

        workPivot = new Node2D { ZIndex = 1 };
        workPivot.AddChild(new Sprite2D { Texture = BaseDetailArt.Texture(BaseDetailArt.Tool(tool)), Centered = false, Position = -BaseDetailArt.Grip(tool) });
        AddChild(workPivot);
        if (FieldUseLook.Sparks(tool))
        {
            workSparks = new BasePropFx(BaseFx.Sparks, PeerId + 5) { Active = false, ZIndex = 1 };
            AddChild(workSparks);
        }
    }

    // A figure that stands (or walks) has its arms at its sides, so a tool held up gets an arm reaching to it; one that bends to the job or sits is painted its own way.
    private void ReachForWork(bool raised)
    {
        bool reaching = raised && workLeft > 0f && !Dead && !Sitting && !IsHiding && sprite.Clip is AnimClip.Idle or AnimClip.Walk or AnimClip.Run;
        if (reaching && workArm == null)
        {
            workArm = new HeldArm { ZIndex = 1 };
            AddChild(workArm);
        }

        if (workArm == null)
        {
            return;
        }

        workArm.Visible = reaching;
        if (reaching)
        {
            FigureLook figure = ArtLibrary.FigureOf(ShownLook);
            workArm.Reach(sprite.BodyHeight, workPivot!.Position, figure.Shirt, figure.Skin);

            // The hand closes over the handle, so the arm is drawn after the tool.
            MoveChild(workArm, -1);
        }
    }

    // Swings the tool of the work and throws the sparks at the blow; the work ends and the tool goes when the time is up.
    private void UpdateWork(float dt)
    {
        if (workLeft <= 0f)
        {
            return;
        }

        workLeft -= dt;
        workClock += dt;
        if (workPivot == null)
        {
            return;
        }

        float side = sprite.FacingRight ? 1f : -1f;
        float height = sprite.BodyHeight;
        bool raised = FieldUseLook.Raised(workTool);
        CrewPose pose = FieldUseLook.Swing(workTool);
        workPivot.Visible = workLeft > 0f;
        float lift = FieldUseLook.Lift(workTool, workClock);
        workPivot.Position = new Vector2(MathF.Round(side * (raised ? FieldUseLook.Reach(workTool) : 7f)), -MathF.Round(height * (raised ? FieldUseLook.Height(workTool) : 0.4f)) - lift);
        workPivot.Scale = new Vector2(side, 1f);
        workPivot.Rotation = raised ? -side * FieldUseLook.Tilt(workTool, workClock) : side * BaseCrewRules.Swing(pose, workClock);
        if (workTool == CrewTool.Rod)
        {
            workPivot.Rotation += side * RodBend * 0.6f;
        }

        ReachForWork(raised);

        if (workSparks != null)
        {
            workSparks.Position = new Vector2(MathF.Round(side * 14f), -MathF.Round(height * 0.2f));
            bool strike = BaseCrewRules.Strikes(pose, workClock);
            if (strike && !workStruck)
            {
                workSparks.Burst();
            }

            workStruck = strike;
        }
    }
}
