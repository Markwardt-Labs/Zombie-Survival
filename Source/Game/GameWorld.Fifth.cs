namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly Dictionary<int, double> lastBashCalls = [];

    /// <summary>Gets whether it is dark outside now.</summary>
    public bool IsNightNow => CampfireRules.IsNight(lighting.Cycle.Hour);

    /// <summary>Lists the points of open fire in a zone, which wandering zombies shy from: the burning ground patches.</summary>
    public IEnumerable<Vector2> FirePoints(int zone)
    {
        if (!IsHost)
        {
            double now = Time.GetTicksMsec() / 1000.0;
            seenFires.RemoveAll(f => f.Until <= now);
            return seenFires.Count == 0 ? [] : seenFires.Where(f => f.Zone == zone).Select(f => f.Point).ToList();
        }

        return HostFirePoints(zone);
    }

    /// <summary>Lists the fires the dead huddle round in a zone: the burning ground patches and the campfires, which the host announced to every machine, so a joined player sees the same huddle.</summary>
    public IEnumerable<Vector2> HuddlePoints(int zone)
        => campfires.Count == 0 ? FirePoints(zone) : FirePoints(zone).Concat(campfires.Where(f => f.Zone == zone).Select(f => f.Position));

    private IEnumerable<Vector2> HostFirePoints(int zone)
        => patches.Count == 0 ? [] : patches.Where(p => p.Zone == zone && p.Kind == GadgetRules.ThrowMolotov && p.Left > 0f).Select(p => p.Position);

    /// <summary>Returns the factor on how far a zombie notices a player from the light, the dark and the movement of the moment: a flashlight or a fire lights them up at night, dark ground is cover, standing still is quieter (host only, for the zombie's own zone).</summary>
    public float StealthFactor(PlayerActor player)
    {
        bool outdoors = City.Zones[player.Zone].IsOutdoors;
        bool night = IsNightNow;
        bool lit = night && outdoors && (campfires.Any(f => f.Zone == player.Zone && f.Position.DistanceTo(player.Position) < 170f) || flares.Any(f => f.Zone == player.Zone && f.Position.DistanceTo(player.Position) < 190f));
        return StealthRules.NoticeFactor(night, outdoors, player.FlashlightOn, lit, player.Crouched, player.Clip is AnimClip.Walk or AnimClip.Run);
    }

    /// <summary>Called when a zombie hits a door: the hammering carries and draws wandering zombies near it, at most every few seconds for the same door (host only).</summary>
    private void CallFromBash(int doorId, int zone, Vector2 position)
    {
        double now = Time.GetTicksMsec() / 1000.0;
        if (!ZombieBehaviorRules.MayCall((float)(now - lastBashCalls.GetValueOrDefault(doorId, -100.0))))
        {
            return;
        }

        lastBashCalls[doorId] = now;
        LureZombies(zone, position, ZombieBehaviorRules.BashAlertRadius, position, ZombieBehaviorRules.BashAlertSeconds);
    }
}
