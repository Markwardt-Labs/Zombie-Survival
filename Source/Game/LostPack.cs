namespace Markwardt.ZombieSurvival;

/// <summary>The spill of a lost pack on the ground where its owner fell. It lies flat, is walked over, ages and is gone after a while.</summary>
public sealed partial class LostPack : Node2D
{
    private readonly Sprite2D sprite = new();

    /// <summary>Creates a spill of what was lost, already some seconds old.</summary>
    public LostPack(int zone, Vector2 position, LostKinds kinds, int look, float age)
    {
        Zone = zone;
        Kinds = kinds;
        Look = look;
        Age = age;
        Position = new Vector2(MathF.Round(position.X), MathF.Round(position.Y));
        ZIndex = -1;
        sprite.Texture = LostPackArt.Texture(kinds, look);
        sprite.Position = new Vector2(0f, -4f);
        sprite.Modulate = new Color(1f, 1f, 1f, LostPackRules.Alpha(age));
        AddChild(sprite);
    }

    /// <summary>Gets the zone it lies in.</summary>
    public int Zone { get; }

    /// <summary>Gets what lies there.</summary>
    public LostKinds Kinds { get; }

    /// <summary>Gets which of the looks it has.</summary>
    public int Look { get; }

    /// <summary>Gets the seconds it has lain.</summary>
    public float Age { get; private set; }

    /// <summary>Returns the spill as a save keeps it.</summary>
    public LostPackSave ToSave()
        => new() { Zone = Zone, X = Position.X, Y = Position.Y, Kinds = (int)Kinds, Look = Look, Age = Age };

    public override void _Process(double delta)
    {
        Age += (float)delta;
        sprite.Modulate = new Color(1f, 1f, 1f, LostPackRules.Alpha(Age));
        if (Age >= LostPackRules.Lifetime)
        {
            QueueFree();
        }
    }
}
