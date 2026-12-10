namespace Markwardt.ZombieSurvival;

/// <summary>One planter box standing under the sky and what grows in it.</summary>
public sealed class Planter
{
    /// <summary>Gets the number of the box.</summary>
    public required int Id { get; init; }

    /// <summary>Gets the zone it stands in.</summary>
    public required int Zone { get; init; }

    /// <summary>Gets the middle of its foot.</summary>
    public required Vector2 Position { get; init; }

    /// <summary>Gets the name of the player who set it down, whose count it is in.</summary>
    public string Owner { get; init; } = string.Empty;

    /// <summary>Gets or sets what grows in it.</summary>
    public GardenCrop Crop { get; set; }

    /// <summary>Gets or sets the seconds of damp soil the crop has had.</summary>
    public float Grown { get; set; }

    /// <summary>Gets or sets the seconds the soil stays damp.</summary>
    public float Water { get; set; }

    /// <summary>Gets or sets how many crops were taken from this box, which varies the next harvest.</summary>
    public int Harvests { get; set; }

    /// <summary>Gets or sets whether the dead have kicked the box over: it lies on its side until somebody stands it up.</summary>
    public bool Knocked { get; set; }

    /// <summary>Gets how far along the crop is.</summary>
    public int Stage => GardenRules.Stage(Crop, Grown);

    /// <summary>Gets whether the crop is ready to harvest.</summary>
    public bool Ripe => !Knocked && Crop != GardenCrop.None && Stage >= GardenRules.RipeStage;

    /// <summary>Gets whether the soil is damp.</summary>
    public bool Wet => Water > 0f;

    /// <summary>Gets whether the soil would take another watering.</summary>
    public bool Thirsty => !Knocked && Water <= GardenRules.WaterSeconds * GardenRules.TopUpShare;

    /// <summary>Returns whether a player standing at a point reaches the box.</summary>
    public bool Reaches(Vector2 point)
        => Math.Abs(point.X - Position.X) <= GardenRules.ReachX && Math.Abs(point.Y - Position.Y) <= GardenRules.ReachY;

    /// <summary>Gets a number that changes when the picture or the words of the box change.</summary>
    public int Look => ((int)Crop << 8) | (Stage << 4) | (Knocked ? 4 : 0) | (Wet ? 2 : 0) | (Thirsty ? 1 : 0);
}
