namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly List<WardenActor> wardens = [];

    private float wardenTimer;

    /// <summary>Gets how many wardens walk the street in front of the base now.</summary>
    public int WardenFigures => wardens.Count(IsInstanceValid);

    // Keeps the wardens of a high standing on the street in front of the base, on the machine that looks at it.
    private void UpdateWardens(float dt)
    {
        wardenTimer -= dt;
        if (wardenTimer > 0f)
        {
            return;
        }

        wardenTimer = 0.5f;
        (int Zone, float DoorX, float Left, float Right, Vector2 Muzzle)? front = BaseFront();
        int wanted = front is { } place && Local.Zone == place.Zone ? WardenPatrolRules.Count(Status.Wardens, Status.Day) : 0;
        if (wanted == wardens.Count(IsInstanceValid) && (wanted == 0 || wardens.All(w => IsInstanceValid(w) && w.Standing == (Status.Day == BaseDayKind.Inspection))))
        {
            return;
        }

        foreach (WardenActor old in wardens.Where(IsInstanceValid))
        {
            old.QueueFree();
        }

        wardens.Clear();
        if (wanted == 0 || front is not { } at)
        {
            return;
        }

        for (int i = 0; i < wanted; i++)
        {
            WardenActor warden = new(this, at.Zone, i, at.Left, at.Right, at.DoorX) { Standing = Status.Day == BaseDayKind.Inspection };
            EntityParent(at.Zone).AddChild(warden);
            wardens.Add(warden);
        }
    }
}
