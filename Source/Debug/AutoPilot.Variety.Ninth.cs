namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Adds the rows of the round eight gallery parts (--part=ninth*): facades, street props, room props and the other new art.</summary>
    private bool AddNinthItems(string part, List<(string Label, List<Image> Images)> items)
    {
        switch (part)
        {
            case "ninthfacades":
                foreach (FacadeStyle style in FacadeStyles.All.Where(s => s >= FacadeStyle.GardenWalkup))
                {
                    items.Add((style.ToString(), NinthFacadeImages(style, 3)));
                }

                return true;
            case "ninthfacades1":
            case "ninthfacades3":
                foreach (FacadeStyle style in FacadeStyles.All.Where(s => s >= FacadeStyle.GardenWalkup || s is FacadeStyle.FuneralHome or FacadeStyle.ChurchHall))
                {
                    items.Add((style.ToString(), NinthFacadeImages(style, 4)));
                }

                return true;
            case "ninth":
                foreach (string id in StreetPropCatalog.NinthIds.Skip(int.Parse(arguments.GetValueOrDefault("first", "0"), System.Globalization.CultureInfo.InvariantCulture)).Take(int.Parse(arguments.GetValueOrDefault("count", "200"), System.Globalization.CultureInfo.InvariantCulture)))
                {
                    items.Add((id, Enumerable.Range(0, StreetArt.Variants(id) > 3 ? 4 : 3).Select(v => ArtLibrary.StreetProp(id, v).GetImage()).ToList()));
                }

                return true;
            case "ninthinterior":
                foreach (string id in PropCatalog.NinthIds.Skip(int.Parse(arguments.GetValueOrDefault("first", "0"), System.Globalization.CultureInfo.InvariantCulture)).Take(int.Parse(arguments.GetValueOrDefault("count", "200"), System.Globalization.CultureInfo.InvariantCulture)))
                {
                    items.Add((id, Enumerable.Range(0, 3).Select(v => ArtLibrary.Prop(PropCatalog.Get(id), v).GetImage()).ToList()));
                }

                return true;
            case "ninthloops":
                foreach (AmbientLoopKind kind in Enum.GetValues<AmbientLoopKind>().Where(k => k >= AmbientLoopKind.LampMoths))
                {
                    items.Add((kind.ToString(), Enumerable.Range(0, AmbientArt.LoopFrames(kind)).Select(f => AmbientArt.ImageOf(AmbientArt.Loop(kind, f, 0))).ToList()));
                }

                return true;
            case "ninthground":
                foreach (GroundMark mark in Enum.GetValues<GroundMark>().Where(m => m >= GroundMark.ChalkArrows))
                {
                    items.Add((mark.ToString(), [ArtLibrary.GroundMarkTexture(mark).GetImage()]));
                }

                return true;
            case "ninthcritters":
                foreach (CritterKind kind in Enum.GetValues<CritterKind>().Where(k => k >= CritterKind.Crow))
                {
                    for (int variant = 0; variant < CritterRules.Variants(kind); variant++)
                    {
                        items.Add(($"{kind} {variant}", [.. Enumerable.Range(0, CritterRules.Frames(kind)).Select(f => CritterArt.ImageOf(CritterArt.Key(kind, variant, f)))]));
                    }
                }

                return true;
            case "ninthlooks":
                for (int i = 0; i < SurvivorLook.NinthCombos.Length; i++)
                {
                    (int style, int accessory) = SurvivorLook.NinthCombos[i];
                    items.Add(($"{SurvivorLook.HairStyleNames[style]} hat {accessory}", [.. new[] { false, true }.SelectMany(female => new[] { 0, 5 }.Select(color => ArtLibrary.Survivor(new SurvivorLook { HairStyle = style, Accessory = accessory, Female = female, HairColor = (i * 2) + color, Shirt = i, Pant = i % 12, Skin = i % 8 }, WeaponStyle.None).Idle[0].GetImage()))]));
                }

                return true;
            case "ninthsky":
                items.Add(("bolts", [.. Enumerable.Range(0, SkyBoltArt.Variants).Select(SkyBoltArt.Bolt)]));
                items.Add(("rainbow", [SkyBoltArt.Rainbow()]));
                foreach (District district in Enum.GetValues<District>())
                {
                    items.Add((district.ToString(), [GroundSky.DistrictSky(4, SkyPhase.Day, district)[^1]]));
                }

                return true;
            case "seamdebug":
                foreach ((BuildingType type, int seed) in new[] { (BuildingType.House, 1), (BuildingType.Supermarket, 6) })
                {
                    int inset = BuildingSizes.Inset(type);
                    int wall = BuildingSizes.WallRange(type).X + seed;
                    BuildingInfo building = new() { Id = 9000 + seed, Type = type, Seed = seed * 7919, Width = wall + (2 * inset), Ruin = seed % 4, CenterX = 0, Infestation = Infestation.Empty, Street = 0 };
                    items.Add(($"{type} {seed}", [ArtLibrary.Facade(building).Texture.GetImage()]));
                }

                return true;
            case "ninthplain":
                foreach (FacadeStyle style in new[] { FacadeStyle.FuneralHome, FacadeStyle.ChurchHall })
                {
                    items.Add((style.ToString(), NinthFacadeImages(style, 4)));
                }

                return true;
            default:
                return false;
        }
    }

    private static List<Image> NinthFacadeImages(FacadeStyle style, int count)
    {
        BuildingKind kind = FacadeStyles.KindOf(style);
        List<Image> images = [];
        for (int seed = 1; seed < 6000 && images.Count < count; seed++)
        {
            District district = (District)(seed % 8);
            if (FacadeStyles.Of(kind, seed, district) == style)
            {
                Vector2I range = FacadePainter.WidthRange(kind);
                images.Add(FacadePainter.Paint(new FacadeSpec { Kind = kind, Seed = seed, Width = images.Count % 2 == 1 ? range.X : range.Y, District = district, Ruin = images.Count == 2 ? 2 : 0 }).Texture.GetImage());
            }
        }

        return images;
    }
}
