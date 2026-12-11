namespace Markwardt.ZombieSurvival;

/// <summary>All animation frames of one figure, drawn facing right: painted on a 64 by 64 body cell with margins for swung weapons, and kept as textures cut to what the figure's own frames use.</summary>
public sealed class FigureSheet
{
    /// <summary>The margin kept on each side of the body cell.</summary>
    public static readonly int SideMargin = 12;

    /// <summary>The margin kept above the body cell.</summary>
    public static readonly int TopMargin = 14;

    /// <summary>The size of every painted frame, margins included. The textures of a sheet are cut smaller (<see cref="Anchor"/>).</summary>
    public static readonly Vector2I FrameSize = new(64 + (SideMargin * 2), 64 + TopMargin);

    // The lowest the end of a swung weapon goes, in figure pixels: the soles stand just below it.
    private static readonly float SwingFloor = 60f;

    /// <summary>The point of a painted frame where the figure stands.</summary>
    public static readonly Vector2 Feet = new(32 + SideMargin, 61 + TopMargin);

    private FigureSheet(Vector2 anchor, Texture2D[] idle, Texture2D[] walk, Texture2D[] attack, Texture2D[] hurt, Texture2D[] die, Texture2D[] sprint, Texture2D[] search)
    {
        Anchor = anchor;
        Sprint = sprint;
        Search = search;
        Idle = idle;
        Walk = walk;
        Attack = attack;
        Hurt = hurt;
        Die = die;
    }

    /// <summary>Gets the index in <see cref="Attack"/> where the blow lands.</summary>
    public static int AttackHitFrame => 3;

    /// <summary>Gets the point of this sheet's textures where the figure stands: <see cref="Feet"/> less what was cut off the left and top.</summary>
    public Vector2 Anchor { get; }

    public Texture2D[] Idle { get; }

    /// <summary>Gets where the eye of a prowler sits in each frame of the idle, walk and attack, from the feet and facing right; empty for every other figure.</summary>
    public EyeTrack Eyes { get; init; } = EyeTrack.None;

    public Texture2D[] Walk { get; }

    public Texture2D[] Attack { get; }

    public Texture2D[] Hurt { get; }

    public Texture2D[] Die { get; }

    /// <summary>Gets the sprint frames, which are the walk for kinds that only walk.</summary>
    public Texture2D[] Sprint { get; }

    /// <summary>Gets the search frames: a survivor crouched over the work, a zombie on its knees feeding, and the idle for a crawler.</summary>
    public Texture2D[] Search { get; }

    // The row the soles stand on, and the last row of the cell: anything on that row may reach further and be sliced off.
    private static readonly int soleRow = 62;

    private static readonly int cutRow = 63;

    // A pose that reaches the last row is lifted a few pixels at a time until all of it is inside the cell, since how far it reaches cannot be seen; it is then let down onto the soles.
    private static readonly int cutLift = 3;

    private static readonly int liftTries = 8;

    private static FigurePose Moved(FigurePose pose, float down)
        => pose with
        {
            HipY = pose.HipY + down,
            FootN = pose.FootN + new Vector2(0f, down),
            FootF = pose.FootF + new Vector2(0f, down),
            WeaponPos = pose.WeaponPos + new Vector2(0f, down),
        };

    // Renders a pose standing on its soles: lifted when it reaches below them, and with exact also let down when it ends above them.
    private static (FigureBuffer Buffer, FigurePose Pose) Stand(FigureRenderer renderer, FigurePose pose, FigurePose? previous, bool exact)
    {
        FigureBuffer buffer = renderer.Render(pose, previous);
        bool lifted = false;
        for (int i = 0; i < liftTries; i++)
        {
            int bottom = buffer.BottomRow();
            int delta = bottom - soleRow;
            if (delta == 0 || (delta < 0 && !exact && !lifted))
            {
                break;
            }

            lifted |= bottom >= cutRow;
            pose = Moved(pose, bottom >= cutRow ? -cutLift : -delta);
            buffer.Recycle();
            buffer = renderer.Render(pose, previous);
        }

        return (buffer, pose);
    }

    private static FigureBuffer Settled(FigureRenderer renderer, FigurePose pose, FigurePose? previous, bool exact, Action<FigurePose>? stood = null)
    {
        (FigureBuffer buffer, FigurePose placed) = Stand(renderer, pose, previous, exact);
        stood?.Invoke(placed);
        return buffer;
    }

    // How far a pose has to rise for bent knees to rest on the soles' row rather than below it.
    private static Vector2 LiftOf(FigureRenderer renderer, FigurePose pose)
    {
        (FigureBuffer buffer, FigurePose placed) = Stand(renderer, pose, null, false);
        buffer.Recycle();
        return new Vector2(0f, Math.Min(0f, placed.HipY - pose.HipY));
    }

    /// <summary>Paints and uploads a sheet on the calling thread, which must be the main one.</summary>
    public static FigureSheet Build(FigureLook look, FigureWeapon weapon, WeaponLook? weaponLook = null)
        => Paint(look, weapon, weaponLook).Upload();

    /// <summary>Paints every frame to plain images without touching a texture, so it can run on a worker thread. <see cref="Painted.Upload"/> turns the result into textures on the main thread.</summary>
    public static Painted Paint(FigureLook look, FigureWeapon weapon, WeaponLook? weaponLook = null)
    {
        FigureRenderer renderer = new(look, weapon, weaponLook);
        FigureWeapon held = look.Kind == FigureKind.Survivor ? weapon : FigureWeapon.None;
        // Only a prowler's eyes shine back at night, so only its sheet notes where they are.
        bool shines = look.Mutation == ZombieRoster.MutationOf(ZombieKind.Prowler);
        Image[] Frames(FigurePose[] poses, bool swoosh = false, int settle = -1, List<Vector2>? eyes = null)
        {
            WorkerPool.Art.Check();
            FigurePose[] laid = [.. poses.Select(p => Grounded(renderer, p, held, weaponLook))];
            Action<FigurePose>? note = shines && eyes != null ? p => eyes.Add(renderer.EyeAt(p) - new Vector2(32f, 61f)) : null;
            return laid.Select((pose, i) => Settled(renderer, pose, swoosh && i is 2 or 3 or 4 ? laid[i - 1] : null, settle >= 0 && i >= settle, note).Flatten()).ToArray();
        }

        // Bent knees reach lower than a flat sole. The frames of a kneel share one lift, found from the first, so each is painted once.
        Image[] Kneeling(FigurePose[] poses)
        {
            WorkerPool.Art.Check();
            Vector2 lift = LiftOf(renderer, poses[0]);
            return poses.Select(p => renderer.Render(p with { HipY = p.HipY + lift.Y, FootN = p.FootN + lift, FootF = p.FootF + lift }).Flatten()).ToArray();
        }

        FigurePose[] attack = FigureAnimator.Attack(look.Kind, held);
        bool survivor = look.Kind == FigureKind.Survivor;
        List<Vector2> standing = [];
        List<Vector2> striding = [];
        List<Vector2> striking = [];
        Image[] idle = Frames(FigureAnimator.Idle(look.Kind, held, survivor ? ZombieCarriage.Plain : look.Carriage), eyes: standing);
        Image[] walk = Frames(FigureAnimator.Walk(look.Kind, held, survivor ? ZombieCarriage.Plain : look.Carriage), eyes: striding);
        return new Painted(
            idle,
            walk,
            Frames(attack, true, eyes: striking),
            Frames(FigureAnimator.Hurt(look.Kind, held)),
            Frames(FigureAnimator.Die(look.Kind, held, survivor ? ZombieFall.Pitch : look.Fall), false, 4),
            survivor ? Frames(FigureAnimator.Sprint(look.Kind, held)) : walk,
            survivor ? Frames(FigureAnimator.Search(look.Kind, held)) : look.Kind == FigureKind.Crawler ? idle : Kneeling(FigureAnimator.Feed(look.Kind)))
        { Eyes = new EyeTrack([.. standing], [.. striding], [.. striking]) };
    }

    /// <summary>Paints the calm idle poses of a survivor, indexed by <see cref="NpcIdlePose"/>; the none and pace entries are empty. It can run on a worker thread.</summary>
    public static Image[][] PaintIdles(FigureLook look)
    {
        FigureLook survivor = look with { Kind = FigureKind.Survivor };
        FigureRenderer plain = new(survivor, FigureWeapon.None);
        FigureRenderer hammer = new(survivor, FigureWeapon.Crowbar, WeaponLooks.Of("hammer"));
        Image[][] set = new Image[Enum.GetValues<NpcIdlePose>().Length][];
        foreach (NpcIdlePose pose in Enum.GetValues<NpcIdlePose>())
        {
            WorkerPool.Art.Check();
            FigureRenderer renderer = pose == NpcIdlePose.Hammer ? hammer : plain;
            set[(int)pose] = [.. FigureAnimator.IdlePose(pose).Select(p => Settled(renderer, p, null, false).Flatten())];
        }

        return set;
    }

    /// <summary>Paints the frames of a survivor pushing a handcart: standing at the handles and then the stride. It can run on a worker thread.</summary>
    public static Image[] PaintPush(FigureLook look)
    {
        FigureRenderer renderer = new(look with { Kind = FigureKind.Survivor }, FigureWeapon.None);
        return [.. FigureAnimator.Push().Select(p =>
        {
            WorkerPool.Art.Check();
            return Settled(renderer, p, null, false).Flatten();
        })];
    }

    /// <summary>Paints the frames of a swing beyond the plain blow, or the two of a held out hand for <see cref="FigureSwing.None"/>, with where the near hand is from the feet in each. It can run on a worker thread.</summary>
    public static (Image[] Frames, Vector2[] Hands, bool[] Turned, int HitFrame) PaintSwing(FigureLook look, FigureWeapon weapon, WeaponLook? weaponLook, FigureSwing swing)
    {
        FigureRenderer renderer = new(look with { Kind = FigureKind.Survivor }, weapon, weaponLook);
        (FigurePose[] poses, bool[] turned, bool[] arc, int hit) = swing == FigureSwing.None ? (FigureAnimator.HandOut(), new bool[4], new bool[4], 0) : FigureAnimator.Swing(swing, weapon);
        Image[] frames = new Image[poses.Length];
        Vector2[] hands = new Vector2[poses.Length];
        for (int i = 0; i < poses.Length; i++)
        {
            WorkerPool.Art.Check();
            poses[i] = Grounded(renderer, poses[i], weapon, weaponLook);
            frames[i] = Settled(renderer, poses[i], arc[i] && i > 0 ? poses[i - 1] : null, false).Flatten();
            hands[i] = renderer.Layout(poses[i]).HandN - new Vector2(32f, 61f);
        }

        return (frames, hands, turned, hit);
    }

    /// <summary>Paints the frames of a survivor searching on their feet (see <see cref="SearchStance"/>). It can run on a worker thread.</summary>
    public static (Image[] Frames, Vector2[] Hands, bool[] Turned, int HitFrame) PaintStance(FigureLook look, FigureWeapon weapon, WeaponLook? weaponLook, SearchStance stance)
    {
        FigureRenderer renderer = new(look with { Kind = FigureKind.Survivor }, weapon, weaponLook);
        FigurePose[] poses = FigureAnimator.Rummage(stance, weapon);
        Image[] frames = new Image[poses.Length];
        Vector2[] hands = new Vector2[poses.Length];
        for (int i = 0; i < poses.Length; i++)
        {
            WorkerPool.Art.Check();
            FigurePose pose = Grounded(renderer, poses[i], weapon, weaponLook);
            frames[i] = Settled(renderer, pose, null, false).Flatten();
            hands[i] = renderer.Layout(pose).HandN - new Vector2(32f, 61f);
        }

        return (frames, hands, new bool[poses.Length], 0);
    }

    /// <summary>Paints the frames of a piece of work with empty hands (see <see cref="CrewPose"/>), with where the near hand is from the feet in each. It can run on a worker thread.</summary>
    public static (Image[] Frames, Vector2[] Hands, bool[] Turned, int HitFrame) PaintWork(FigureLook look, CrewPose work)
        => PaintEmptyHanded(look, FigureAnimator.Work(work), BaseCrewRules.StrikeFrame);

    /// <summary>Paints the frames of the standing pose of someone who ails, with where the near hand is.</summary>
    public static (Image[] Frames, Vector2[] Hands, bool[] Turned, int HitFrame) PaintAilment(FigureLook look, AilmentStance stance)
        => PaintEmptyHanded(look, FigureAnimator.Ailment(stance), 0);

    private static (Image[] Frames, Vector2[] Hands, bool[] Turned, int HitFrame) PaintEmptyHanded(FigureLook look, FigurePose[] poses, int hit)
    {
        FigureRenderer renderer = new(look with { Kind = FigureKind.Survivor }, FigureWeapon.None);
        Image[] frames = new Image[poses.Length];
        Vector2[] hands = new Vector2[poses.Length];
        for (int i = 0; i < poses.Length; i++)
        {
            WorkerPool.Art.Check();

            // Bent knees reach below the soles; the pose is lifted first so the hand is where the picture has it.
            Vector2 lift = LiftOf(renderer, poses[i]);
            FigurePose pose = poses[i] with { HipY = poses[i].HipY + lift.Y, FootN = poses[i].FootN + lift, FootF = poses[i].FootF + lift };
            frames[i] = renderer.Render(pose).Flatten();
            hands[i] = renderer.Layout(pose).HandN - new Vector2(32f, 61f);
        }

        return (frames, hands, new bool[poses.Length], hit);
    }

    // A swing or a carry that reaches past the feet would be sliced off by the edge of the frame, so the weapon is laid so that its end rests on the ground.
    private static FigurePose Grounded(FigureRenderer renderer, FigurePose pose, FigureWeapon weapon, WeaponLook? weaponLook)
    {
        if (weapon == FigureWeapon.None || MathF.Sin(pose.WeaponAngle) <= 0f)
        {
            return pose;
        }

        // The blade of a hockey stick hangs below the end of its shaft.
        float room = SwingFloor - (weapon == FigureWeapon.HockeyStick ? 4f : 0f) - (pose.WeaponPos?.Y ?? renderer.Layout(pose).HandN.Y);
        float length = FigureWeaponArt.Extent(weapon, weaponLook).Tip;
        if (MathF.Sin(pose.WeaponAngle) * length <= room)
        {
            return pose;
        }

        float angle = MathF.Asin(Math.Clamp(room / length, 0f, 1f));

        return pose with { WeaponAngle = MathF.Cos(pose.WeaponAngle) >= 0f ? angle : MathF.PI - angle };
    }

    /// <summary>The frames of a sheet as images, before they are uploaded as textures.</summary>
    public sealed class Painted(Image[] idle, Image[] walk, Image[] attack, Image[] hurt, Image[] die, Image[] sprint, Image[] search)
    {
        /// <summary>Gets where the eyes of a prowler sit (see <see cref="FigureSheet.Eyes"/>).</summary>
        public EyeTrack Eyes { get; init; } = EyeTrack.None;

        /// <summary>Gets the frames of the death, in order.</summary>
        public IReadOnlyList<Image> Deaths => die;

        /// <summary>Gets every frame image of every animation, in order.</summary>
        public IEnumerable<Image> Frames => new[] { idle, walk, attack, hurt, die, sprint, search }.SelectMany(frames => frames);

        /// <summary>Makes the textures of every frame, all cut to the smallest box that holds each frame's pixels, since the margins a swung weapon needs are empty for most figures and would be held in texture memory; frames shared between two animations share a texture. Call it on the main thread.</summary>
        public FigureSheet Upload()
        {
            Rect2I box = default;
            foreach (Image frame in Frames)
            {
                Rect2I used = frame.GetUsedRect();
                box = box.HasArea() ? box.Merge(used) : used;
            }

            box = box.HasArea() ? box : new Rect2I(Vector2I.Zero, FrameSize);
            Dictionary<Image[], Texture2D[]> made = new(ReferenceEqualityComparer.Instance);
            Texture2D[] Textures(Image[] images)
            {
                if (!made.TryGetValue(images, out Texture2D[]? textures))
                {
                    textures = [.. images.Select(i => (Texture2D)ImageTexture.CreateFromImage(i.GetRegion(box)))];
                    made[images] = textures;
                }

                return textures;
            }

            return new FigureSheet(Feet - box.Position, Textures(idle), Textures(walk), Textures(attack), Textures(hurt), Textures(die), Textures(sprint), Textures(search)) { Eyes = Eyes };
        }
    }
}
