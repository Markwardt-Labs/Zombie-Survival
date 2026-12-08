namespace Markwardt.ZombieSurvival;

/// <summary>Something that already hides itself (a zombie in a closet, a player in a shelter) and so must combine that with being out of sight instead of setting its visibility directly.</summary>
public interface ISightHideable
{
    /// <summary>Hides or shows the thing because it stands in a room the local player does not see.</summary>
    void SetSightHidden(bool hidden);
}
