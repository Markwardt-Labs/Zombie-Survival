namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Adds the rows of the gallery parts of the round six leftovers: weather sprites, critters, lamp halos, night windows, district sky palettes and zombie builds (--part=weatherart|critters|lamps|windows|skypalettes|builds).</summary>
    private bool AddLeftoverItems(string part, List<(string Label, List<Image> Images)> items)
    {
        switch (part)
        {
            case "weatherart":
                foreach (WorldEventKind kind in new[] { WorldEventKind.Windstorm, WorldEventKind.DustStorm, WorldEventKind.SmokePall, WorldEventKind.ColdSnap, WorldEventKind.Heatwave, WorldEventKind.Fog, WorldEventKind.Storm, WorldEventKind.Hail })
                {
                    items.Add((kind.ToString(), [.. WeatherArt.KeysOf(kind).Select(WeatherArt.ImageOf)]));
                }

                return true;
            case "critters":
                foreach (CritterKind kind in Enum.GetValues<CritterKind>())
                {
                    for (int variant = 0; variant < CritterRules.Variants(kind); variant++)
                    {
                        items.Add(($"{kind} {variant}", [.. Enumerable.Range(0, CritterRules.Frames(kind)).Select(f => CritterArt.ImageOf(CritterArt.Key(kind, variant, f)))]));
                    }
                }

                return true;
            case "lamps":
                foreach (LampTone tone in Enum.GetValues<LampTone>())
                {
                    items.Add((tone.ToString(), [WithBackdrop(AmbientArt.ImageOf(AmbientArt.Halo(tone, false))), WithBackdrop(AmbientArt.ImageOf(AmbientArt.Halo(tone, true)))]));
                }

                return true;
            case "windows":
                foreach ((BuildingKind kind, District district) in new[] { (BuildingKind.House, District.Suburbs), (BuildingKind.Tenement, District.OldTown), (BuildingKind.Office, District.Downtown), (BuildingKind.Apartments, District.Waterfront), (BuildingKind.Clinic, District.Medical), (BuildingKind.Warehouse, District.Industrial), (BuildingKind.Highrise, District.Midtown), (BuildingKind.Hotel, District.Military) })
                {
                    List<Image> row = [];
                    for (int i = 0; i < 3; i++)
                    {
                        Vector2I range = FacadePainter.WidthRange(kind);
                        FacadeResult facade = FacadePainter.Paint(new FacadeSpec { Kind = kind, Seed = 41 + (i * 17), Width = (range.X + range.Y) / 2, Ruin = i % 2 });
                        IReadOnlyList<LitWindow> lit = WindowLights.Plan(41 + (i * 17), Enum.TryParse(kind.ToString(), out BuildingType type) ? type : BuildingType.House, district, i % 2, facade.Openings);
                        row.Add(NightFacade(facade.Texture.GetImage(), lit, facade.Veils));
                    }

                    items.Add(($"{kind} {district}", row));
                }

                return true;
            case "skypalettes":
                foreach (District district in Enum.GetValues<District>())
                {
                    items.Add((district.ToString(), [.. new[] { SkyPhase.Dawn, SkyPhase.Dusk }.Select(phase => SkyComposite(district, phase))]));
                }

                return true;
            case "builds":
                foreach (ZombieKind kind in new[] { ZombieKind.Walker, ZombieKind.Runner, ZombieKind.Crawler })
                {
                    for (int build = 0; build <= 5; build++)
                    {
                        List<Image> row = [];
                        for (int v = 0; v < 400 && row.Count < 3; v++)
                        {
                            if (ZombieOutfits.BuildOf(v, kind) == build)
                            {
                                FigureFrames frames = ArtLibrary.Zombie(kind, v);
                                row.Add(frames.Idle[0].GetImage());
                                row.Add(frames.Walk[1].GetImage());
                            }
                        }

                        if (row.Count > 0)
                        {
                            items.Add(($"{kind} build {build}", row));
                        }
                    }
                }

                return true;
            default:
                return false;
        }
    }

    // A flat grey card behind an alpha-only image, so a faint halo can be seen on a contact sheet.
    private static Image WithBackdrop(Image halo)
    {
        Image card = Image.CreateEmpty(halo.GetWidth(), halo.GetHeight(), false, Image.Format.Rgba8);
        card.Fill(new Color(0.03f, 0.03f, 0.07f));
        card.BlendRect(halo, new Rect2I(Vector2I.Zero, halo.GetSize()), Vector2I.Zero);
        return card;
    }

    // A facade darkened to night with its lit windows added on top, as the additive layers do in the street.
    private static Image NightFacade(Image facade, IReadOnlyList<LitWindow> lit, IReadOnlyDictionary<Vector2I, float> veils)
    {
        Image night = (Image)facade.Duplicate();
        for (int y = 0; y < night.GetHeight(); y++)
        {
            for (int x = 0; x < night.GetWidth(); x++)
            {
                Color pixel = night.GetPixel(x, y);
                night.SetPixel(x, y, new Color(pixel.R * 0.2f, pixel.G * 0.22f, pixel.B * 0.4f, pixel.A));
            }
        }

        foreach ((bool candles, bool tvs) in new[] { (false, false), (true, false), (false, true) })
        {
            Image glow = WindowLights.Paint(lit, night.GetSize(), candles, tvs, veils);
            for (int y = 0; y < night.GetHeight(); y++)
            {
                for (int x = 0; x < night.GetWidth(); x++)
                {
                    Color add = glow.GetPixel(x, y);
                    if (add.A <= 0f || night.GetPixel(x, y).A <= 0f)
                    {
                        continue;
                    }

                    Color below = night.GetPixel(x, y);
                    night.SetPixel(x, y, new Color(Math.Min(1f, below.R + (add.R * add.A)), Math.Min(1f, below.G + (add.G * add.A)), Math.Min(1f, below.B + (add.B * add.A)), 1f));
                }
            }
        }

        return night;
    }

    // The whole sky of a district at one phase: the backdrop (the district's own at dawn and dusk), the clouds, the horizon and the three skyline ranks.
    private static Image SkyComposite(District district, SkyPhase phase)
    {
        Image[] layers = GroundSky.DistrictSky(1, phase, district);
        Image[] own = GroundSky.DistrictBackdrop(1, phase, district);
        Image sky = (Image)(own.Length > 0 ? own[0] : GroundSky.Layers(1, phase).Backdrop).Duplicate();
        foreach (Image layer in new[] { layers[4], layers[3], layers[0], layers[1], layers[2] })
        {
            sky.BlendRect(layer, new Rect2I(Vector2I.Zero, layer.GetSize()), Vector2I.Zero);
        }

        return sky;
    }
}
