namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Adds the rows of the variety gallery parts of the third round: the new street props (--part=third), set pieces (setpieces) and the new interior props (thirdinterior).</summary>
    private bool AddThirdItems(string part, List<(string Label, List<Image> Images)> items)
    {
        switch (part)
        {
            case "third":
                foreach (string id in StreetPropCatalog.ThirdIds)
                {
                    items.Add((id, Enumerable.Range(0, 4).Select(v => ArtLibrary.StreetProp(id, v).GetImage()).ToList()));
                }

                return true;
            case "thirdinterior":
                foreach (string id in PropCatalog.ThirdIds)
                {
                    items.Add((id, Enumerable.Range(0, 3).Select(v => ArtLibrary.Prop(PropCatalog.Get(id), v).GetImage()).ToList()));
                }

                return true;
            case "facades":
                foreach (BuildingKind kind in Enum.GetValues<BuildingKind>().Where(k => !Markwardt.ZombieSurvival.Landmarks.Is(k)))
                {
                    Vector2I range = FacadePainter.WidthRange(kind);
                    items.Add((kind.ToString(), Enumerable.Range(0, 4).Select(i => FacadePainter.Paint(new FacadeSpec { Kind = kind, Seed = 31 + (i * 13), Width = (range.X + range.Y) / 2, Ruin = i }).Texture.GetImage()).ToList()));
                }

                return true;
            case "skyline":
                foreach (District district in Enum.GetValues<District>())
                {
                    items.Add((district.ToString(), new[] { SkyPhase.Day, SkyPhase.Dusk, SkyPhase.Night }.Select(phase => GroundSky.SkylineLayers(1, phase, district)[^1]).ToList()));
                }

                return true;
            case "weather":
                items.Add(("crow", Enumerable.Range(0, 4).Select(i => AmbientArt.ImageOf(AmbientArt.Crow(i))).ToList()));
                items.Add(("bat", Enumerable.Range(0, 2).Select(i => AmbientArt.ImageOf(AmbientArt.Bat(i))).ToList()));
                items.Add(("rat", Enumerable.Range(0, 2).Select(i => AmbientArt.ImageOf(AmbientArt.Rat(i))).ToList()));
                items.Add(("halo", [AmbientArt.ImageOf(AmbientArt.Halo(true)), AmbientArt.ImageOf(AmbientArt.Halo(false))]));
                items.Add(("blade", [.. AmbientPlan.SignTexts().Take(10).Select((t, i) => AmbientArt.ImageOf(AmbientArt.Blade(t, i, false)))]));
                items.Add(("blade lit", [.. AmbientPlan.SignTexts().Take(10).Select((t, i) => AmbientArt.ImageOf(AmbientArt.Blade(t, i, true)))]));
                return true;
            default:
                return false;
        }
    }
}
