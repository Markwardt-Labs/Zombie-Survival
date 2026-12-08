namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Adds the rows of the seventh round gallery parts (--part=eighth*): zombie kinds with their own anatomy.</summary>
    private bool AddEighthItems(string part, List<(string Label, List<Image> Images)> items)
    {
        switch (part)
        {
            case "eighthzombies":
                foreach (ZombieKind kind in ZombieRoster.MutatedKinds)
                {
                    FigureFrames frames = ArtLibrary.Zombie(kind, 0);
                    items.Add(($"{kind} idle walk attack die", [.. frames.Idle.Take(2).Concat(frames.Walk.Take(2)).Concat(frames.Attack.Take(5)).Concat(frames.Die.Take(2)).Select(t => t.GetImage())]));
                    items.Add(($"{kind} variants", Enumerable.Range(0, 8).Select(v => ArtLibrary.Zombie(kind, ZombieOutfits.Variant(v % ZombieOutfits.Count, v)).Idle[0].GetImage()).ToList()));
                }

                return true;
            case "eighth":
                foreach (string id in StreetPropCatalog.EighthIds.Skip(int.Parse(arguments.GetValueOrDefault("first", "0"), System.Globalization.CultureInfo.InvariantCulture)).Take(int.Parse(arguments.GetValueOrDefault("count", "200"), System.Globalization.CultureInfo.InvariantCulture)))
                {
                    items.Add((id, Enumerable.Range(0, StreetArt.Variants(id) > 3 ? 4 : 3).Select(v => ArtLibrary.StreetProp(id, v).GetImage()).ToList()));
                }

                return true;
            case "eighthfacades":
                foreach (FacadeStyle style in FacadeStyles.All.Where(s => s >= FacadeStyle.HardwareStore))
                {
                    BuildingKind kind = FacadeStyles.KindOf(style);
                    List<Image> images = [];
                    for (int seed = 1; seed < 3000 && images.Count < 3; seed++)
                    {
                        District district = (District)(seed % 8);
                        if (FacadeStyles.Of(kind, seed, district) == style)
                        {
                            Vector2I range = FacadePainter.WidthRange(kind);
                            images.Add(FacadePainter.Paint(new FacadeSpec { Kind = kind, Seed = seed, Width = images.Count == 1 ? range.X : range.Y, District = district, Ruin = images.Count == 2 ? 2 : 0 }).Texture.GetImage());
                        }
                    }

                    items.Add((style.ToString(), images));
                }

                return true;
            case "eighthinterior":
                foreach (string id in PropCatalog.EighthIds)
                {
                    items.Add((id, Enumerable.Range(0, 3).Select(v => ArtLibrary.Prop(PropCatalog.Get(id), v).GetImage()).ToList()));
                }

                return true;
            case "eighthloops":
                foreach (AmbientLoopKind kind in Enum.GetValues<AmbientLoopKind>().Where(k => k >= AmbientLoopKind.ChimneySmoke))
                {
                    for (int variant = 0; variant < AmbientLoops.Variants(kind); variant++)
                    {
                        items.Add(($"{kind} {variant}", Enumerable.Range(0, AmbientArt.LoopFrames(kind)).Select(f => AmbientArt.ImageOf(AmbientArt.Loop(kind, f, variant))).ToList()));
                    }
                }

                return true;
            case "eighthground":
                foreach (GroundMark mark in Enum.GetValues<GroundMark>().Where(m => m >= GroundMark.CobbleRoad))
                {
                    items.Add((mark.ToString(), [ArtLibrary.GroundMarkTexture(mark).GetImage()]));
                }

                return true;
            case "eighthhostiles":
                foreach (District district in Enum.GetValues<District>())
                {
                    items.Add((district.ToString(), [.. Enumerable.Range(0, HostileArt.Variants).Select(v => ArtLibrary.Hostile(HostileKind.Raider, v, district).Idle[0].GetImage())]));
                }

                return true;
            case "eighthoutfits":
                foreach (NpcRole role in Enum.GetValues<NpcRole>())
                {
                    items.Add((role.ToString(), [.. Enumerable.Range(0, NpcOutfits.Count).Select(i => ArtLibrary.Survivor(NpcOutfits.Dress(new SurvivorLook(), role, i), WeaponStyle.None).Idle[0].GetImage())]));
                }

                return true;
            default:
                return false;
        }
    }
}
