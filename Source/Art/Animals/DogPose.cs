namespace Markwardt.ZombieSurvival;

/// <summary>How a dog is painted in one frame.</summary>
public readonly record struct DogPose
{
    /// <summary>Gets the walk cycle from 0 to 1, or a negative number for standing still.</summary>
    public float Walk { get; init; } = -1f;

    /// <summary>Gets whether the dog sits on its haunches.</summary>
    public bool Sit { get; init; }

    /// <summary>Gets whether the dog lies on its side.</summary>
    public bool Lie { get; init; }

    /// <summary>Gets what a lying dog does: 0 lies flat, 1 turns its head back to lick its flank, 2 holds its head and chest up.</summary>
    public int Rest { get; init; }

    /// <summary>Gets whether the mouth is open.</summary>
    public bool Mouth { get; init; }

    /// <summary>Gets how far the head is raised, in pixels.</summary>
    public int HeadUp { get; init; }

    /// <summary>Gets how far the dog leans into a lunge, in pixels.</summary>
    public int Lunge { get; init; }

    /// <summary>Gets the tail position: 0 low, 1 level, 2 up.</summary>
    public int Tail { get; init; } = 1;

    /// <summary>Gets a pixel of breathing or bobbing.</summary>
    public int Bob { get; init; }

    public DogPose()
    {
    }
}
