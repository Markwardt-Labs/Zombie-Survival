namespace Markwardt.ZombieSurvival;

/// <summary>What a telegraphed blow lifts or lowers: a fist, a hammer, a slab of plate, a hurled brick or a lantern.</summary>
public enum Heft : byte
{
    /// <summary>Nothing is shown over the figure.</summary>
    None,

    /// <summary>A fist and forearm raised over the head.</summary>
    Fist,

    /// <summary>A hammer or sledge head lifted behind the shoulder.</summary>
    Hammer,

    /// <summary>A shoulder dropped for a charge, with no arm raised.</summary>
    Shoulder,

    /// <summary>A brick held back at the ear.</summary>
    Brick,

    /// <summary>The whole body rears up with both arms spread.</summary>
    Rear,
}

/// <summary>Where a zombie is in a blow that is read off its figure.</summary>
public enum AttackStage : byte
{
    /// <summary>No blow under way.</summary>
    None,

    /// <summary>The body gathers: an arm goes up or a shoulder drops.</summary>
    Windup,

    /// <summary>The blow comes down and the body lunges forward.</summary>
    Strike,

    /// <summary>The body settles again.</summary>
    Recover,
}

/// <summary>How a zombie goes down.</summary>
public enum DeathStyle : byte
{
    /// <summary>It pitches forward at once, as the clip shows.</summary>
    Fall,

    /// <summary>It sags to its knees for a moment and then collapses.</summary>
    Slump,

    /// <summary>It is thrown back by the last blow and then falls.</summary>
    Reel,
}

/// <summary>What a zombie does with itself when nothing is hunting it.</summary>
public enum ZombieIdle : byte
{
    /// <summary>Stands in place.</summary>
    Stand,

    /// <summary>Rocks slowly from foot to foot.</summary>
    Sway,

    /// <summary>Stands with its head low, facing the nearest wall.</summary>
    FaceWall,

    /// <summary>Kneels over a body on the ground.</summary>
    Kneel,

    /// <summary>Paws at the wall in front of it now and then.</summary>
    Scratch,

    /// <summary>Stands facing a fire or a light, swaying.</summary>
    Huddle,
}

/// <summary>What is around an idle zombie, from which its idle is picked.</summary>
/// <param name="CorpseNear">A dead body lies within a stride.</param>
/// <param name="FireNear">A fire or a light burns close by.</param>
/// <param name="Indoors">It stands in a room or a tunnel, where there are walls to face.</param>
public readonly record struct IdleContext(bool CorpseNear, bool FireNear, bool Indoors);

/// <summary>How a blow is read off the figure: the share of the swing spent gathering, the lean and height of that pose and what is lifted.</summary>
/// <param name="Share">The share of the attack clip before the blow lands.</param>
/// <param name="Lean">The lean in radians toward the facing during the wind-up; negative leans back.</param>
/// <param name="Squash">The height factor during the wind-up.</param>
/// <param name="Shake">The shake of the body while it gathers, in pixels.</param>
/// <param name="Heft">What is lifted.</param>
public readonly record struct AttackTell(float Share, float Lean, float Squash, float Shake, Heft Heft);

/// <summary>The pure rules of how zombies show what they are about to do and what they do when idle: the wind-up of the heavy blows, the ring of a bell, the way a zombie goes down, the idles of the dead that nothing hunts and the gait offsets that keep a crowd out of step.</summary>
public static class ZombieTellRules
{
    /// <summary>The seconds a bellringer rings in one go.</summary>
    public static readonly float RingSeconds = 1.6f;

    /// <summary>The seconds between two rings of a bellringer that has found someone.</summary>
    public static readonly float RingEvery = 7f;

    /// <summary>How far the ring of a bell draws the dead, in pixels.</summary>
    public static readonly float RingRadius = 460f;

    /// <summary>The seconds the dead keep walking to the place a bell was rung.</summary>
    public static readonly float RingLureSeconds = 5f;

    /// <summary>The seconds between two sniffs of a zombie that has the smell of blood.</summary>
    public static readonly float SniffEvery = 2.4f;

    /// <summary>The seconds between two sniffs heard from any of the dead, so a crowd does not snort all at once.</summary>
    public static readonly float SniffGap = 0.7f;

    /// <summary>The seconds between two rustles of a shroud as it walks.</summary>
    public static readonly float RustleEvery = 1.5f;

    /// <summary>The seconds between two scrapes of a gnawer that lies under rubble with someone near.</summary>
    public static readonly float ScrapeEvery = 2.6f;

    /// <summary>How near a player has to be to hear a gnawer scrape in the rubble.</summary>
    public static readonly float ScrapeRange = 230f;

    /// <summary>The seconds a zombie goes on burning after it leaves the flames.</summary>
    public static readonly float BurnSeconds = 2.5f;

    /// <summary>How long a thrown brick is in the air, in seconds.</summary>
    public static readonly float BrickFlight = 0.85f;

    /// <summary>How far from the spot it lands a thrown brick still hurts, in pixels.</summary>
    public static readonly float BrickRadius = 22f;

    /// <summary>The share of its brightness a shroud keeps in the dark: its plastic hides it against the night.</summary>
    public static readonly float ShroudNightVisibility = 0.42f;

    /// <summary>Returns the wind-up of the blow of a kind, or null when its blow is not telegraphed beyond the swing of its clip.</summary>
    public static AttackTell? Tell(ZombieKind kind)
        => kind switch
        {
            ZombieKind.Brute or ZombieKind.Mauler => new AttackTell(0.55f, -0.3f, 1.04f, 0f, Heft.Fist),
            ZombieKind.Revenant => new AttackTell(0.5f, -0.22f, 1.02f, 0f, Heft.Fist),
            ZombieKind.Grinder => new AttackTell(0.6f, -0.34f, 1.07f, 0.4f, Heft.Hammer),
            ZombieKind.Sapper => new AttackTell(0.55f, -0.3f, 1.03f, 0f, Heft.Hammer),
            ZombieKind.Warden => new AttackTell(0.6f, -0.26f, 1.06f, 0.25f, Heft.Fist),
            ZombieKind.Juggernaut or ZombieKind.Riot or ZombieKind.Soldier => new AttackTell(0.5f, 0.2f, 0.9f, 0f, Heft.Shoulder),
            ZombieKind.HiveMother => new AttackTell(0.55f, -0.18f, 1.1f, 0.5f, Heft.Rear),
            ZombieKind.Pitcher => new AttackTell(0.55f, -0.34f, 1.03f, 0f, Heft.Brick),
            ZombieKind.Angler => new AttackTell(0.5f, -0.3f, 1.02f, 0f, Heft.None),
            _ => null,
        };

    /// <summary>Returns whether the blow of a kind is telegraphed by a wind-up.</summary>
    public static bool Telegraphs(ZombieKind kind)
        => Tell(kind) != null;

    /// <summary>Returns the sound a kind makes as it gathers a heavy blow: the clank of a warden's lantern chain, the heave of a grinder, the creak of plate, the grunt of effort of any other who lifts something, or null for a kind with none.</summary>
    public static string? WindupSound(ZombieKind kind)
        => kind switch
        {
            ZombieKind.Warden => "wardenclank",
            ZombieKind.Grinder => "grinderheave",
            ZombieKind.Juggernaut or ZombieKind.Riot or ZombieKind.Soldier => "platecreak",
            ZombieKind.Angler => "hookswish",
            ZombieKind.Brute or ZombieKind.Mauler or ZombieKind.Revenant or ZombieKind.Sapper or ZombieKind.Pitcher or ZombieKind.HiveMother => "heavegrunt",
            _ => null,
        };

    /// <summary>Returns the sound a kind makes now and then as it goes about, or null for a kind with none: the sputter of a welder's torch and the drip of an orderly's IV stand.</summary>
    public static string? WalkNoiseSound(ZombieKind kind)
        => kind switch { ZombieKind.Welder => "torchhiss", ZombieKind.Orderly => "ivdrip", _ => null };

    /// <summary>Returns the seconds between two of the sounds of <see cref="WalkNoiseSound"/>.</summary>
    public static float WalkNoiseEvery(ZombieKind kind)
        => kind == ZombieKind.Welder ? 2.2f : 3.4f;

    /// <summary>Returns whether a kind goes down with a heavy fall that shakes the ground.</summary>
    public static bool FallsHeavily(ZombieKind kind)
        => kind is ZombieKind.Warden or ZombieKind.Grinder or ZombieKind.Juggernaut or ZombieKind.HiveMother or ZombieKind.Brute or ZombieKind.Mauler;

    /// <summary>Returns the stage of a blow from how far through the attack clip it is, from zero to one: the wind-up first, then a short strike, then the settling. A kind with no wind-up has none.</summary>
    public static AttackStage Stage(ZombieKind kind, float progress)
    {
        if (Tell(kind) is not { } tell)
        {
            return AttackStage.None;
        }

        float p = Math.Clamp(progress, 0f, 1f);
        return p < tell.Share ? AttackStage.Windup : p < tell.Share + 0.2f ? AttackStage.Strike : AttackStage.Recover;
    }

    /// <summary>Returns the posture of a blow at a stage: gathered back or down in the wind-up, thrown forward in the strike and plain after.</summary>
    public static FigurePosture Posture(ZombieKind kind, AttackStage stage)
    {
        if (Tell(kind) is not { } tell)
        {
            return FigurePosture.Plain;
        }

        return stage switch
        {
            AttackStage.Windup => new FigurePosture(tell.Squash, tell.Lean, tell.Shake, 1f, Colors.White),
            AttackStage.Strike => new FigurePosture(tell.Heft == Heft.Shoulder ? 0.92f : 0.96f, 0.26f, 0f, 1f, Colors.White),
            _ => FigurePosture.Plain,
        };
    }

    /// <summary>Returns what a kind lifts while it gathers a blow, or none outside the wind-up.</summary>
    public static Heft HeftNow(ZombieKind kind, AttackStage stage)
        => stage == AttackStage.Windup && Tell(kind) is { } tell ? tell.Heft : Heft.None;

    /// <summary>Returns how a zombie goes down: the big ones always sag to their knees first, the rest take one of the three ways from their id.</summary>
    public static DeathStyle DeathOf(int id, ZombieKind kind)
    {
        if (FallsHeavily(kind))
        {
            return DeathStyle.Slump;
        }

        return (Hash(id, 5) % 3) switch { 0 => DeathStyle.Fall, 1 => DeathStyle.Slump, _ => DeathStyle.Reel };
    }

    /// <summary>Returns the way down that suits how the body lands: one that goes over backwards is thrown there rather than sagging forward, and one that sags to its knees by itself needs no thrown start.</summary>
    public static DeathStyle Fitting(DeathStyle style, ZombieFall fall)
        => fall switch
        {
            ZombieFall.OnBack when style == DeathStyle.Slump => DeathStyle.Reel,
            ZombieFall.Crumple when style == DeathStyle.Reel => DeathStyle.Fall,
            ZombieFall.Pitch or ZombieFall.Sprawl when style == DeathStyle.Reel => DeathStyle.Fall,
            _ => style,
        };

    /// <summary>Returns how a blow jerks a zombie: the lean in radians (negative snaps the head back) and the shift in pixels toward the facing and down. The harder the blow, as a share of full health, the bigger the jerk, and its way is picked from the id and the health left, which every machine has.</summary>
    public static (float Lean, Vector2 Shift) HitReaction(int id, float healthLeft, float lost)
    {
        int pick = Hash(id, 23 + (int)(Math.Clamp(healthLeft, 0f, 1f) * 40f));
        if (lost >= 0.34f)
        {
            return (pick % 3) switch { 0 => (-0.42f, new Vector2(-5f, 0f)), 1 => (0.44f, new Vector2(-1f, 3f)), _ => (-0.28f, new Vector2(-6f, -2f)) };
        }

        if (lost >= 0.15f)
        {
            return (pick % 4) switch { 0 => (-0.24f, new Vector2(-3f, 0f)), 1 => (0.28f, new Vector2(-1f, 2f)), 2 => (0.14f, new Vector2(-4f, 1f)), _ => (-0.14f, new Vector2(-4f, -1f)) };
        }

        return (pick % 3) switch { 0 => (-0.14f, new Vector2(-2f, 0f)), 1 => (0.12f, new Vector2(-1f, 1f)), _ => (-0.08f, new Vector2(-2f, -1f)) };
    }

    /// <summary>Returns the seconds a dying zombie holds its last pose before the fall clip plays.</summary>
    public static float DeathDelay(DeathStyle style)
        => style switch { DeathStyle.Slump => 0.38f, DeathStyle.Reel => 0.14f, _ => 0f };

    /// <summary>Returns the posture a dying zombie holds while it waits to fall: sagging forward onto its knees, or thrown back.</summary>
    public static FigurePosture DeathPose(DeathStyle style)
        => style switch { DeathStyle.Slump => new FigurePosture(0.8f, 0.5f, 0f, 1f, Colors.White), DeathStyle.Reel => new FigurePosture(1.04f, -0.5f, 0.3f, 1f, Colors.White), _ => FigurePosture.Plain };

    /// <summary>Returns the seconds into its walk or idle a zombie starts at, so a crowd never steps in time.</summary>
    public static float PhaseOffset(int id)
        => Hash(id, 11) % 1000 / 1000f * 1.1f;

    /// <summary>Returns the factor on the animation speed of one zombie, a little under or over one, so that two zombies of one pace drift apart.</summary>
    public static float GaitRate(int id)
        => 0.9f + (Hash(id, 17) % 1000 / 1000f * 0.22f);

    /// <summary>Returns whether a kind moves with the sprint stride while it chases: the ones faster than a walking player.</summary>
    public static bool Sprints(ZombieKind kind)
        => ZombieStats.For(kind).Speed > ZombieRoster.PlayerWalk;

    /// <summary>Returns the idle a zombie takes up in a stretch of the shared clock; the same id and stretch always give the same idle, so it holds for a while and every machine agrees.</summary>
    public static ZombieIdle PickIdle(int id, double seconds, IdleContext context)
    {
        if (context.CorpseNear && Hash(id, 3 + (int)(seconds / IdleStretch)) % 100 < 70)
        {
            return ZombieIdle.Kneel;
        }

        if (context.FireNear && Hash(id, 4 + (int)(seconds / IdleStretch)) % 100 < 75)
        {
            return ZombieIdle.Huddle;
        }

        (ZombieIdle Idle, int Weight)[] options =
        [
            (ZombieIdle.Stand, 4),
            (ZombieIdle.Sway, 4),
            (ZombieIdle.FaceWall, context.Indoors ? 3 : 0),
            (ZombieIdle.Scratch, context.Indoors ? 2 : 1),
        ];
        int total = options.Sum(o => o.Weight);
        int point = Hash(id, 7 + (int)(seconds / IdleStretch)) % total;
        foreach ((ZombieIdle idle, int weight) in options)
        {
            point -= weight;
            if (point < 0)
            {
                return idle;
            }
        }

        return ZombieIdle.Stand;
    }

    /// <summary>The seconds one idle lasts before the zombie may take another.</summary>
    public static readonly float IdleStretch = 9f;

    /// <summary>Returns whether a pawing idle has its arm up at a time: it paws for the first part of every cycle and rests for the rest.</summary>
    public static bool PawsNow(int id, double seconds)
        => (seconds + (Hash(id, 9) % 300 / 100.0)) % 3.2 < 1.7;

    /// <summary>Returns the lean of an idle at a time, in radians toward the facing: a slow rock for a sway, a low head at a wall or a fire, a stoop over a body.</summary>
    public static float IdleLean(ZombieIdle idle, int id, double seconds)
        => idle switch
        {
            ZombieIdle.Sway => 0.07f * MathF.Sin((float)((seconds * 1.9) + (Hash(id, 13) % 628 / 100.0))),
            ZombieIdle.Huddle => 0.04f + (0.03f * MathF.Sin((float)((seconds * 1.4) + (Hash(id, 13) % 628 / 100.0)))),
            ZombieIdle.FaceWall => 0.11f,
            ZombieIdle.Scratch => 0.06f,
            _ => 0f,
        };

    /// <summary>Returns whether a bell is sounding: from the moment it is rung until its seconds are up.</summary>
    public static bool BellRinging(float sinceRing)
        => sinceRing >= 0f && sinceRing < RingSeconds;

    /// <summary>Returns the swing of a hand bell at a time since it was rung, from minus one to one; it is still when not ringing.</summary>
    public static float BellSwing(float sinceRing)
        => BellRinging(sinceRing) ? MathF.Sin(sinceRing * 22f) * (1f - (sinceRing / RingSeconds * 0.4f)) : 0f;

    /// <summary>Returns the factor on how visible a kind is in the light of the hour: a shroud in its plastic is much dimmer in the dark, every other kind is unchanged.</summary>
    public static float Visibility(ZombieKind kind, bool night)
        => kind == ZombieKind.Shroud && night ? ShroudNightVisibility : 1f;

    /// <summary>Returns where a brick thrown from a spot lands, in the lane: the target's spot, never further than the throw reaches.</summary>
    public static Vector2 BrickLanding(Vector2 from, Vector2 target, float standoff)
    {
        Vector2 delta = target - from;
        float reach = standoff + 110f;
        return delta.Length() <= reach ? target : from + (delta.Normalized() * reach);
    }

    /// <summary>Returns the damage of a brick that lands a distance from a player: full at the spot, nothing past <see cref="BrickRadius"/>.</summary>
    public static float BrickDamage(float baseDamage, float distance)
        => distance >= BrickRadius ? 0f : baseDamage * (1f - (0.4f * distance / BrickRadius));

    /// <summary>Returns the act byte a snapshot carries for what a zombie is doing beyond its state: burning, ringing a bell, a charred body.</summary>
    public static byte ActBits(bool burning, bool ringing, bool charred, int corpseAge = 0)
        => (byte)((burning ? 1 : 0) | (ringing ? 2 : 0) | (charred ? 4 : 0) | (Math.Clamp(corpseAge, 0, 3) << 3));

    /// <summary>Returns the corpse age step in an act byte (<see cref="CorpseRules.AgeStep"/>).</summary>
    public static int CorpseAgeOf(int actBits)
        => (actBits >> 3) & 3;

    private static int Hash(int id, int salt)
    {
        unchecked
        {
            uint h = (uint)id * 2654435761u;
            h ^= (uint)salt * 40503u;
            h ^= h >> 15;
            h *= 2246822519u;
            h ^= h >> 13;
            return (int)(h & 0x7FFFFFFF);
        }
    }
}
