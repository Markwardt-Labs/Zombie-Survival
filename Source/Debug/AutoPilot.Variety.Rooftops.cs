namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    // The roof band of a facade (the whole picture with --full): from two rows above its highest solid row to forty rows below it, so every roof item, roof shape and parapet shows at the size the gallery scales it to.
    private Image RoofBand(FacadeResult facade)
    {
        Image image = facade.Texture.GetImage();
        if (arguments.ContainsKey("full"))
        {
            return image;
        }

        int highest = Enumerable.Range(0, facade.Roof.Width).Select(facade.Roof.TopAt).Min();
        int top = Math.Max(0, highest - 2);
        int bottom = Math.Min(image.GetHeight(), highest + 42);
        return image.GetRegion(new Rect2I(0, top, image.GetWidth(), bottom - top));
    }

    /// <summary>Adds the roof bands of the building kinds (--set=kinds, six looks each, ruin 0 to 3), of the facade styles (--set=styles) or of the landmarks (--set=landmarks) or one facade (--set=one with --kind, --seed, --width, --ruin and --district), for `--part=rooftops`: every roof item, roof shape and parapet where the roof items stand on the measured roof line.</summary>
    private bool AddRooftopItems(string part, List<(string Label, List<Image> Images)> items)
    {
        if (part != "rooftops")
        {
            return false;
        }

        string set = arguments.GetValueOrDefault("set", "kinds");
        int looks = int.Parse(arguments.GetValueOrDefault("looks", "6"), System.Globalization.CultureInfo.InvariantCulture);
        if (set == "one")
        {
            string Arg(string key, string fallback) => arguments.GetValueOrDefault(key, fallback);
            int Number(string key) => int.Parse(Arg(key, "0"), System.Globalization.CultureInfo.InvariantCulture);
            BuildingKind one = Enum.Parse<BuildingKind>(Arg("kind", "House"));
            items.Add(($"{one} seed {Number("seed")} ruin {Number("ruin")}", [RoofBand(FacadePainter.Paint(new FacadeSpec { Kind = one, Seed = Number("seed"), Width = Number("width"), Ruin = Number("ruin"), District = (District)Number("district") }))]));
            return true;
        }

        if (set == "styles")
        {
            foreach (FacadeStyle style in FacadeStyles.All)
            {
                BuildingKind kind = FacadeStyles.KindOf(style);
                Vector2I range = FacadePainter.WidthRange(kind);
                List<Image> row = [];
                for (int seed = 1; seed < 2000 && row.Count < looks; seed++)
                {
                    District district = (District)(seed % 8);
                    if (FacadeStyles.Of(kind, seed, district) == style)
                    {
                        row.Add(RoofBand(FacadePainter.Paint(new FacadeSpec { Kind = kind, Seed = seed, Width = row.Count % 2 == 0 ? range.X : range.Y, Ruin = row.Count % 4, District = district })));
                    }
                }

                items.Add((style.ToString(), row));
            }

            return true;
        }

        foreach (BuildingKind kind in Enum.GetValues<BuildingKind>().Where(k => Markwardt.ZombieSurvival.Landmarks.Is(k) == (set == "landmarks")))
        {
            Vector2I range = FacadePainter.WidthRange(kind);
            items.Add((kind.ToString(), [.. Enumerable.Range(0, looks).Select(i => RoofBand(FacadePainter.Paint(new FacadeSpec { Kind = kind, Seed = 4 + (i * 977), Width = i % 2 == 0 ? range.X : range.Y, Ruin = i % 4, District = (District)(i % 8) })))]));
        }

        return true;
    }
}
