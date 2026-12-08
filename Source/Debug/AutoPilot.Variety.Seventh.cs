namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Adds the rows of the sixth round gallery parts: street props (--part=seventh).</summary>
    private bool AddSeventhItems(string part, List<(string Label, List<Image> Images)> items)
    {
        switch (part)
        {
            case "seventh":
                foreach (string id in StreetPropCatalog.SeventhIds)
                {
                    items.Add((id, Enumerable.Range(0, 3).Select(v => ArtLibrary.StreetProp(id, v).GetImage()).ToList()));
                }

                return true;
            case "seventhinterior":
                foreach (string id in PropCatalog.SeventhIds)
                {
                    items.Add((id, Enumerable.Range(0, 3).Select(v => ArtLibrary.Prop(PropCatalog.Get(id), v).GetImage()).ToList()));
                }

                return true;
            case "seventhloops":
                foreach (AmbientLoopKind kind in Enum.GetValues<AmbientLoopKind>().Where(k => k >= AmbientLoopKind.NeonFlicker))
                {
                    for (int variant = 0; variant < AmbientLoops.Variants(kind); variant++)
                    {
                        items.Add(($"{kind} {variant}", Enumerable.Range(0, AmbientArt.LoopFrames(kind)).Select(f => AmbientArt.ImageOf(AmbientArt.Loop(kind, f, variant))).ToList()));
                    }
                }

                return true;
            case "seventhmoons":
                items.Add(("moons", Enumerable.Range(0, 24).Select(s => GroundSky.Layers(s * 37, SkyPhase.Night).Backdrop.GetRegion(new Rect2I(470, 4, 76, 76))).ToList()));
                return true;
            case "seventhzombies":
                foreach (int outfit in Enumerable.Range(15, ZombieOutfits.Count - 15))
                {
                    items.Add((ZombieOutfits.Name(outfit), Enumerable.Range(0, 4).Select(v => ArtLibrary.Zombie(ZombieKind.Walker, ZombieOutfits.Variant(outfit, v)).Idle[0].GetImage()).ToList()));
                }

                foreach (ZombieKind kind in new[] { ZombieKind.Walker, ZombieKind.Runner, ZombieKind.Crawler })
                {
                    items.Add(($"{kind} builds", Enumerable.Range(0, 24).Select(v => ArtLibrary.Zombie(kind, ZombieOutfits.Variant(v % 15, v % 5)).Idle[0].GetImage()).ToList()));
                }

                return true;
            default:
                return false;
        }
    }
}
