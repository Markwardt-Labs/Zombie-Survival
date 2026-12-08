namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Adds the rows of the character look gallery parts: the new hair styles (--part=hair), facial hair (beards), the new hats, garments and packs (gear) and every special place, specialist and trader (npcs).</summary>
    private bool AddFifthItems(string part, List<(string Label, List<Image> Images)> items)
    {
        Image Draw(SurvivorLook look)
            => ArtLibrary.Survivor(look, WeaponStyle.None).Idle[0].GetImage();

        switch (part)
        {
            case "hair":
                for (int style = 0; style < SurvivorLook.HairStyleNames.Length; style++)
                {
                    int s = style;
                    items.Add(($"{SurvivorLook.HairStyleNames[s]}", [.. new[] { false, true }.SelectMany(female => new[] { 0, 3 }.Select(hat => Draw(new SurvivorLook { HairStyle = s, Female = female, Headwear = hat, HairColor = (s * 3) % 11, Shirt = 1 + s })))]));
                }

                return true;
            case "beards":
                for (int beard = 0; beard < SurvivorLook.BeardNames.Length; beard++)
                {
                    int b = beard;
                    items.Add(($"{SurvivorLook.BeardNames[b]}", [.. new[] { 0, 1, 4 }.SelectMany(style => new[] { 0, 2, 5 }.Select(color => Draw(new SurvivorLook { Beard = b, HairStyle = style, HairColor = color, Skin = style == 4 ? 5 : 1 })))]));
                }

                return true;
            case "gear":
                foreach (int accessory in Enumerable.Range(16, SurvivorLook.MaxAccessory - 15))
                {
                    items.Add(($"hat {accessory}", [.. new[] { false, true }.Select(female => Draw(new SurvivorLook { Accessory = accessory, Female = female, HairStyle = accessory % 14, Shirt = 2 }))]));
                }

                foreach (int vest in Enumerable.Range(35, SurvivorLook.MaxVest - 34))
                {
                    items.Add(($"vest {vest}", [.. new[] { false, true }.Select(female => Draw(new SurvivorLook { Vest = vest, Female = female, Shirt = vest % 18, Pant = vest % 12, HairStyle = vest % 14 }))]));
                }

                foreach (int pack in Enumerable.Range(1, SurvivorLook.MaxPack))
                {
                    items.Add(($"pack {pack}", [.. new[] { false, true }.Select(female => Draw(new SurvivorLook { Pack = pack, Female = female, Shirt = 3 + pack, Pant = pack }))]));
                }

                return true;
            case "npcs":
                foreach (SpecialLocation place in SpecialCatalog.All)
                {
                    items.Add(($"{place.Character.Title}", [Draw(place.Character.Look)]));
                }

                foreach (Specialist kind in Enum.GetValues<Specialist>())
                {
                    items.Add(($"{kind}", [.. Enumerable.Range(0, 3).Select(i => Draw(SpecialistCatalog.Look(kind, SeededRandom.From(7 + i, (int)kind))))]));
                }

                items.Add(("traders", [.. Enumerable.Range(1, 8).Select(visit => Draw(TradeRules.LookOf(12345, visit)))]));
                return true;
            case "skies":
                foreach (District district in Enum.GetValues<District>())
                {
                    List<Image> row = [];
                    long began = System.Diagnostics.Stopwatch.GetTimestamp();
                    foreach (SkyPhase phase in new[] { SkyPhase.Day, SkyPhase.Dusk, SkyPhase.Night, SkyPhase.Dawn })
                    {
                        Image sky = (Image)GroundSky.Layers(1, phase).Backdrop.Duplicate();
                        Image[] layers = GroundSky.DistrictSky(1, phase, district);
                        foreach (Image layer in new[] { layers[4], layers[3], layers[0], layers[1], layers[2] })
                        {
                            sky.BlendRect(layer, new Rect2I(Vector2I.Zero, layer.GetSize()), Vector2I.Zero);
                        }

                        row.Add(sky);
                    }

                    GD.Print($"SKYPAINT {district} {System.Diagnostics.Stopwatch.GetElapsedTime(began).TotalMilliseconds:0} ms for four phases");
                    items.Add((district.ToString(), row));
                }

                return true;
            case "escapes":
                foreach (BuildingKind kind in Enum.GetValues<BuildingKind>().Where(k => !Markwardt.ZombieSurvival.Landmarks.Is(k) && k is not BuildingKind.Church))
                {
                    Vector2I range = FacadePainter.WidthRange(kind);
                    items.Add((kind.ToString(), Enumerable.Range(0, 6).Select(i => FacadePainter.Paint(new FacadeSpec { Kind = kind, Seed = 7 + (i * 29), Width = (range.X + range.Y) / 2, Ruin = i % 2, District = i % 2 == 0 ? District.Industrial : District.OldTown }).Texture.GetImage()).ToList()));
                }

                foreach (BuildingKind kind in new[] { BuildingKind.Warehouse, BuildingKind.Hotel, BuildingKind.Bar })
                {
                    Vector2I range = FacadePainter.WidthRange(kind);
                    items.Add(($"{kind} more", Enumerable.Range(10, 10).Select(i => FacadePainter.Paint(new FacadeSpec { Kind = kind, Seed = 3 + (i * 41), Width = (range.X + range.Y) / 2, Ruin = i % 2, District = District.OldTown }).Texture.GetImage()).ToList()));
                }

                return true;
            case "styles":
                foreach (FacadeStyle style in FacadeStyles.All)
                {
                    BuildingKind kind = FacadeStyles.KindOf(style);
                    Vector2I range = FacadePainter.WidthRange(kind);
                    List<Image> row = [];
                    for (int seed = 1; seed < 600 && row.Count < 8; seed++)
                    {
                        if (FacadeStyles.Of(kind, seed, District.Suburbs) == style)
                        {
                            int width = row.Count % 3 == 0 ? range.X : row.Count % 3 == 1 ? range.Y : (range.X + range.Y) / 2;
                            row.Add(FacadePainter.Paint(new FacadeSpec { Kind = kind, Seed = seed, Width = width, Ruin = row.Count < 4 ? 0 : row.Count - 3, District = District.Suburbs }).Texture.GetImage());
                        }
                    }

                    items.Add((style.ToString(), row));
                }

                return true;
            case "roofs":
                foreach (int shape in Enumerable.Range(0, FacadeRoofShapes.Count))
                {
                    List<Image> row = [];
                    foreach (BuildingKind kind in Enum.GetValues<BuildingKind>().Where(k => !Markwardt.ZombieSurvival.Landmarks.Is(k) && FacadeVariety.RoofShapesOf(k).Contains(shape)))
                    {
                        Vector2I range = FacadePainter.WidthRange(kind);
                        int found = 0;
                        for (int seed = 1; seed < 400 && found < 3; seed++)
                        {
                            if (FacadeVariety.PlanRoof(kind, FacadeVariety.RoofRandom(seed)) is { } plan && plan.Shape == shape)
                            {
                                row.Add(FacadePainter.Paint(new FacadeSpec { Kind = kind, Seed = seed, Width = (range.X + range.Y) / 2, Ruin = 0, District = District.Industrial }).Texture.GetImage());
                                found++;
                            }
                        }
                    }

                    items.Add(($"roof shape {shape}", row));
                }

                return true;
            default:
                return false;
        }
    }
}
