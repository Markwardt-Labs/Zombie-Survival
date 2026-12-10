namespace Markwardt.ZombieSurvival;

/// <summary>One picture of an encounter, standing with its feet at a point: either a street prop of the catalog or a canvas painted for the encounter. A shadow width above zero puts a contact shadow under it.</summary>
public sealed record EncounterSprite(string Name, Vector2 Foot, string Prop = "", PixelCanvas? Canvas = null, bool Flip = false, int Shadow = 0);

/// <summary>A person standing in an encounter.</summary>
public sealed record EncounterFigure(string Name, SurvivorLook Look, Vector2 Foot, AnimClip Clip, bool FaceRight);

/// <summary>A warm light a picture throws on whatever is about it: where it burns and how wide, as a share of the plain radial light.</summary>
public sealed record EncounterLight(Vector2 At, float Scale);

/// <summary>Everything one encounter shows in its current state.</summary>
public sealed record EncounterPicture(IReadOnlyList<EncounterSprite> Sprites, IReadOnlyList<EncounterFigure> Figures)
{
    /// <summary>Gets the lamp that burns in the picture, if one does.</summary>
    public EncounterLight? Light { get; init; }

    /// <summary>Gets a picture of nothing.</summary>
    public static EncounterPicture Empty { get; } = new([], []);
}
