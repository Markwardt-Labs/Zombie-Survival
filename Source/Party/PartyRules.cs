namespace Markwardt.ZombieSurvival;

/// <summary>The numbers and pure rules of a travelling party: size, follow spacing, fighting, going down and the escort bonus.</summary>
public static class PartyRules
{
    /// <summary>The most survivors one player can lead.</summary>
    public static readonly int MaxMembers = 3;

    /// <summary>The health of a party member.</summary>
    public static readonly float MaxHealth = 60f;

    /// <summary>The health a downed member stands up with.</summary>
    public static readonly float StandHealth = 25f;

    /// <summary>The seconds a downed member lies before standing up or leaving.</summary>
    public static readonly float DownSeconds = 60f;

    /// <summary>Returns where someone who lies down for a total of seconds is on the course of a downed party member, which the stages, the pool and the arm are read from.</summary>
    public static float DownCourse(float downSeconds, float total)
        => downSeconds * DownSeconds / Math.Max(1f, total);

    /// <summary>Returns how a figure holds itself after lying some seconds of a total: the frames up from flat and the pixel of its breath.</summary>
    public static (int Up, int Breath) DownPosture(float downSeconds, float total)
    {
        float course = DownCourse(downSeconds, total);
        float period = DownBreath(course);
        int up = DownStage(course) < 2 ? 0 : course < DownSeconds - 8f ? 1 : 2;
        return (up, downSeconds % period / period < 0.45f ? 1 : 0);
    }

    /// <summary>Returns how a downed member lies after some seconds: 0 flat and calling out, 1 binding the wound, 2 pushing up off the ground to get back on their feet.</summary>
    public static int DownStage(float downSeconds)
        => downSeconds < DownSeconds / 3f ? 0 : downSeconds < DownSeconds * 2f / 3f ? 1 : 2;

    /// <summary>Returns how many seconds one breath of a downed member takes: fast and ragged at first, slower as they settle.</summary>
    public static float DownBreath(float downSeconds)
        => DownStage(downSeconds) switch { 0 => 0.7f, 1 => 1.3f, _ => 2f };

    /// <summary>Returns how far the blood under a downed member has spread, from a first stain to the full pool.</summary>
    public static float DownPool(float downSeconds)
        => Math.Clamp(0.2f + (downSeconds / (DownSeconds * 0.6f)), 0.2f, 1f);

    /// <summary>Returns how high a downed member holds a waving arm, in pixels, or zero while it lies still.</summary>
    public static int DownWave(float downSeconds)
        => DownStage(downSeconds) switch
        {
            0 => downSeconds % 6f < 3f ? 13 : 0,
            1 => downSeconds % 9f < 2f ? 7 : 0,
            _ => 0,
        };

    /// <summary>Returns what a downed member says at a stage.</summary>
    public static string DownLine(int stage)
        => stage switch { 0 => "Help! Over here!", 1 => "Binding it up...", _ => "Nearly on my feet..." };

    /// <summary>The farthest the leader may be, in pixels, for a downed member to stand up again.</summary>
    public static readonly float AbandonDistance = 1500f;

    /// <summary>The seconds a dead leader may lie before the party gives up on them.</summary>
    public static readonly float LeaderDeadSeconds = 20f;

    /// <summary>The least and most damage of one hit.</summary>
    public static readonly float DamageMin = 8f;

    public static readonly float DamageMax = 14f;

    /// <summary>The seconds between two swings.</summary>
    public static readonly float AttackCooldown = 1f;

    /// <summary>How far a swing reaches.</summary>
    public static readonly float Reach = 30f;

    /// <summary>How far from itself a member goes after an enemy, and how far when told to hold.</summary>
    public static readonly float EngageRadius = 230f;

    public static readonly float HoldRadius = 46f;

    /// <summary>How far from the leader a member chases an enemy.</summary>
    public static readonly float LeashRadius = 460f;

    /// <summary>The distance in the same zone beyond which a member is put back beside the leader.</summary>
    public static readonly float SnapDistance = 900f;

    /// <summary>The share of the ambush chance that remains for each point of guard value, never below <see cref="AmbushFloor"/>.</summary>
    public static readonly float AmbushPerGuard = 0.5f;

    public static readonly float AmbushFloor = 0.125f;

    /// <summary>Returns the nearest horizontal distance a member of a slot keeps from the leader.</summary>
    public static float BandNear(int slot)
        => 40f + (10f * Math.Clamp(slot, 0, MaxMembers - 1));

    /// <summary>Returns the farthest horizontal distance a member of a slot keeps from the leader.</summary>
    public static float BandFar(int slot)
        => 60f + (10f * Math.Clamp(slot, 0, MaxMembers - 1));

    /// <summary>Returns whether a horizontal distance is within the band of a slot.</summary>
    public static bool InBand(float distance, int slot)
        => distance >= BandNear(slot) && distance <= BandFar(slot);

    /// <summary>Returns the side of the leader a member trails on: the side they are already on, or behind the leader's facing when level.</summary>
    public static float BehindSign(float memberX, float leaderX, bool leaderFacingRight)
    {
        float dx = memberX - leaderX;
        if (Math.Abs(dx) > 6f)
        {
            return Math.Sign(dx);
        }

        return leaderFacingRight ? -1f : 1f;
    }

    /// <summary>Returns the vertical lane of a slot, so members of a party do not stand in a line.</summary>
    public static float Lane(int slot)
        => slot switch { 0 => -10f, 1 => 10f, _ => 0f };

    /// <summary>Returns the spot a member of a slot walks to when it falls out of its band.</summary>
    public static Vector2 FollowGoal(Vector2 leader, Vector2 member, bool leaderFacingRight, int slot)
    {
        float distance = (BandNear(slot) + BandFar(slot)) / 2f;
        return new Vector2(leader.X + (BehindSign(member.X, leader.X, leaderFacingRight) * distance), leader.Y + Lane(slot));
    }

    /// <summary>Returns whether a member has drifted out of its band, sideways or off its lane, and must walk.</summary>
    public static bool NeedsToMove(Vector2 leader, Vector2 member, int slot)
        => !InBand(Math.Abs(member.X - leader.X), slot) || Math.Abs(member.Y - (leader.Y + Lane(slot))) > 18f;

    /// <summary>Returns how fast a member walks to catch up: a little faster than a walking leader, more when far behind.</summary>
    public static float FollowSpeed(float distance)
        => distance switch
        {
            <= 140f => 90f,
            <= 260f => 135f,
            <= 500f => 190f,
            _ => 260f,
        };

    /// <summary>The seconds a hungry member waits before saying so again.</summary>
    public static readonly float HungryRepeat = 50f;

    /// <summary>Returns how a member on their feet holds themselves: braced when told to hold, and sagging with each missed meal.</summary>
    public static FigurePosture Posture(bool braced, int missed)
    {
        FigurePosture stance = braced ? HoldPosture : FigurePosture.Plain;
        return stance with { Squash = stance.Squash * BaseCrewRules.HungerSquash(missed), Lean = stance.Lean + BaseCrewRules.HungerLean(missed) };
    }

    /// <summary>Returns what a member who has missed meals says.</summary>
    public static string HungryLine(int missed)
        => missed > 1 ? "I can't go much longer without food." : "When do we eat?";

    /// <summary>How fast two members who stand in each other move apart, in pixels a second.</summary>
    public static readonly float ShoulderSpeed = 34f;

    /// <summary>Returns whether two members stand so close that one hides the other: nearly the same spot and the same depth.</summary>
    public static bool Crowded(Vector2 apart)
        => Math.Abs(apart.X) < 14f && Math.Abs(apart.Y) < 8f;

    /// <summary>Returns which way a crowded member moves: away from the other, and in depth when they are level, the earlier slot toward the back.</summary>
    public static Vector2 ShoulderApart(Vector2 apart, bool earlier)
        => new Vector2(apart.X, apart.Y + (Math.Abs(apart.Y) < 1f ? (earlier ? -6f : 6f) : apart.Y * 2f)).Normalized();

    /// <summary>Returns whether a party stands watch with their backs to the leader: while the leader searches or works at something.</summary>
    public static bool Watching(AnimClip leader)
        => leader == AnimClip.Search;

    /// <summary>Returns the weapon a survivor of a trade carries.</summary>
    public static WeaponStyle WeaponFor(SurvivorTrade trade)
        => trade switch
        {
            SurvivorTrade.Soldier => WeaponStyle.Machete,
            SurvivorTrade.Scout => WeaponStyle.Pipe,
            SurvivorTrade.Cook or SurvivorTrade.Farmer => WeaponStyle.FryingPan,
            _ => WeaponStyle.Knife,
        };

    /// <summary>Returns the damage of a hit for a roll from zero to one.</summary>
    public static float Damage(float roll)
        => DamageMin + ((DamageMax - DamageMin) * Math.Clamp(roll, 0f, 1f));

    /// <summary>Returns what a downed member does after lying for some seconds: keep lying, stand up because the leader is near, or leave the party.</summary>
    public static DownOutcome Downed(float downSeconds, bool leaderAlive, bool sameZone, float leaderDistance)
    {
        if (downSeconds < DownSeconds)
        {
            return DownOutcome.Stay;
        }

        return leaderAlive && sameZone && leaderDistance <= AbandonDistance ? DownOutcome.Stand : DownOutcome.Leave;
    }

    /// <summary>Returns whether a member gives up on a leader who is gone or has lain dead too long.</summary>
    public static bool GivesUp(bool leaderPresent, float leaderDeadSeconds)
        => !leaderPresent || leaderDeadSeconds > LeaderDeadSeconds;

    /// <summary>Returns how much one member adds to the escort of the leader: a soldier counts double.</summary>
    public static float GuardValue(SurvivorTrade trade)
        => trade == SurvivorTrade.Soldier ? 2f : 1f;

    /// <summary>Returns the share of the ambush chance left for a total guard value.</summary>
    public static float AmbushFactor(float guard)
        => Math.Max(AmbushFloor, MathF.Pow(AmbushPerGuard, Math.Max(0f, guard)));

    /// <summary>The stance of a member told to hold: planted low and leaning a little into the ground they keep, until they are told to follow again.</summary>
    public static readonly FigurePosture HoldPosture = new(0.95f, 0.1f, 0f, 1f, Colors.White);

    /// <summary>Returns whether a member stands braced: told to hold, on their feet and standing still.</summary>
    public static bool Braced(bool holding, bool down, bool dead, bool idle)
        => holding && !down && !dead && idle;
}
