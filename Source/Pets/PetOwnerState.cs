namespace Markwardt.ZombieSurvival;

/// <summary>What the pets of one player share: the path the player walked, how fast they go, how long they have stood still, the pet on their shoulder and whether a fight is near. Every machine keeps it for the players it can see and works it out from their positions, so pets need nothing sent over the network.</summary>
public sealed class PetOwnerState(PlayerActor player)
{
    private Vector2 last = player.Position;

    private int zone = player.Zone;

    /// <summary>Gets the player.</summary>
    public PlayerActor Player { get; } = player;

    /// <summary>Gets the recent path of the player.</summary>
    public PetTrail Trail { get; } = new();

    /// <summary>Gets the smoothed speed of the player in pixels a second.</summary>
    public float Speed { get; private set; }

    /// <summary>Gets the seconds the player has stood still.</summary>
    public float StillSeconds { get; private set; }

    /// <summary>Gets whether the player is walking.</summary>
    public bool Moving => Speed > 10f;

    /// <summary>Gets or sets the pet sitting on the shoulder, or null.</summary>
    public PetActor? Shoulder { get; set; }

    /// <summary>Gets or sets whether a fight is near the player.</summary>
    public bool Danger { get; set; }

    /// <summary>Gets the zone the trail is in.</summary>
    public int Zone => zone;

    /// <summary>Follows the player for a frame. Changing zone starts the path again at the player.</summary>
    public void Update(float dt)
    {
        Vector2 at = Player.Position;
        if (Player.Zone != zone || Trail.Count == 0)
        {
            zone = Player.Zone;
            Trail.Reset(at);
            last = at;
            Speed = 0f;
            StillSeconds = 0f;
            return;
        }

        float measured = dt > 0f ? at.DistanceTo(last) / dt : 0f;
        Speed = Mathf.Lerp(Speed, measured, Math.Min(1f, dt * 10f));
        StillSeconds = Speed > 10f ? 0f : StillSeconds + dt;
        last = at;
        Trail.Add(at);
    }
}
