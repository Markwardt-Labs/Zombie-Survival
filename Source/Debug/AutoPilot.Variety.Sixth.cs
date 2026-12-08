namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Adds the rows of the fifth round gallery parts: street props (--part=sixth), interior props (sixthinterior) and the ambient loops (sixthloops); the new ground styles and marks show in the ground part.</summary>
    private bool AddSixthItems(string part, List<(string Label, List<Image> Images)> items)
    {
        switch (part)
        {
            case "sixth":
                foreach (string id in StreetPropCatalog.SixthIds)
                {
                    items.Add((id, Enumerable.Range(0, 3).Select(v => ArtLibrary.StreetProp(id, v).GetImage()).ToList()));
                }

                return true;
            case "sixthinterior":
                foreach (string id in PropCatalog.SixthIds)
                {
                    items.Add((id, Enumerable.Range(0, 3).Select(v => ArtLibrary.Prop(PropCatalog.Get(id), v).GetImage()).ToList()));
                }

                return true;
            case "sixthloops":
                foreach (AmbientLoopKind kind in Enum.GetValues<AmbientLoopKind>())
                {
                    items.Add((kind.ToString(), Enumerable.Range(0, AmbientArt.LoopFrames(kind)).Select(f => AmbientArt.ImageOf(AmbientArt.Loop(kind, f))).ToList()));
                }

                return true;
            default:
                return false;
        }
    }
}
