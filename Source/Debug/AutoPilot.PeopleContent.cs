namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Adds the rows of the round eleven people gallery parts (--part=eleven*): the twenty civilian outfits with a walk frame, the decay zombie looks, the new garments and hats, the twenty five new item icons, the new pets and the six vehicles.</summary>
    private bool AddElevenItems(string part, List<(string Label, List<Image> Images)> items)
    {
        switch (part)
        {
            case "elevenpeople":
                foreach (PeopleOutfit outfit in PeopleOutfits.All)
                {
                    FigureFrames frames = ArtLibrary.Survivor(outfit.Look, WeaponStyle.None);
                    items.Add(($"{outfit.Name} ({outfit.Age})", [frames.Idle[0].GetImage(), frames.Walk[1].GetImage(), frames.Walk[3].GetImage()]));
                }

                return true;
            case "elevenzombies":
                foreach (ZombieKind kind in new[] { ZombieKind.Walker, ZombieKind.Runner, ZombieKind.Crawler, ZombieKind.Brute })
                {
                    foreach (int outfit in Enumerable.Range(ZombieOutfits.Count, ZombieOutfits.Total - ZombieOutfits.Count))
                    {
                        items.Add(($"{kind} {ZombieOutfits.Name(outfit)}", Enumerable.Range(0, 3).Select(v => ArtLibrary.Zombie(kind, ZombieOutfits.Variant(outfit, v)).Idle[0].GetImage()).ToList()));
                    }
                }

                return true;
            case "elevengarments":
                foreach (int vest in Enumerable.Range(FigureRenderer.FirstEleventhGarment, SurvivorLook.MaxVest - FigureRenderer.FirstEleventhGarment + 1))
                {
                    items.Add(($"vest {vest}", new[] { false, true }.Select(female => ArtLibrary.Survivor(new SurvivorLook { Female = female, Vest = vest, Shirt = 1, Pant = 3, HairStyle = 1 }, WeaponStyle.None).Idle[0].GetImage()).ToList()));
                }

                foreach (int accessory in Enumerable.Range(27, SurvivorLook.MaxAccessory - 26))
                {
                    items.Add(($"hat {accessory}", new[] { false, true }.Select(female => ArtLibrary.Survivor(new SurvivorLook { Female = female, Accessory = accessory, Shirt = 2, Pant = 3, HairStyle = 1 }, WeaponStyle.None).Idle[0].GetImage()).ToList()));
                }

                foreach (int build in new[] { 1, 2, 3, 4, 5, 6 })
                {
                    items.Add(($"build {build}", new[] { false, true }.Select(female => ArtLibrary.Survivor(new SurvivorLook { Female = female, Build = build, Shirt = 4, Pant = 3, HairStyle = 1 }, WeaponStyle.None).Idle[0].GetImage()).ToList()));
                }

                return true;
            case "elevenitems":
                foreach (string[] row in ItemCatalogEleventh.Ids.Chunk(8))
                {
                    items.Add((string.Join(" ", row.Take(2)), row.Select(id => ItemIcons.Icon(id).Image).ToList()));
                }

                return true;
            case "elevenpets":
                foreach (PetSpecies species in new[] { PetSpecies.Hedgehog, PetSpecies.Mouse, PetSpecies.Kitten, PetSpecies.Rabbit })
                {
                    PetSpeciesInfo info = PetCatalog.Info(species);
                    foreach (int variant in Enumerable.Range(species is PetSpecies.Kitten or PetSpecies.Rabbit ? info.Variants - info.ExtraVariants : 0, species is PetSpecies.Kitten or PetSpecies.Rabbit ? info.ExtraVariants : info.Variants))
                    {
                        items.Add(($"{info.Name} {variant}", PetArt.Clips.SelectMany(clip => Enumerable.Range(0, PetArt.FrameCount(species, clip)).Select(f => PetArt.ImageOf(species, variant, clip, f))).ToList()));
                    }
                }

                return true;
            case "elevenvehicles":
                foreach (string id in StreetPropCatalog.EleventhVehicleIds)
                {
                    items.Add((id, Enumerable.Range(0, 6).Select(v => ArtLibrary.StreetProp(id, v).GetImage()).ToList()));
                }

                return true;
            default:
                return false;
        }
    }

    /// <summary>Runs the round eleven people gallery parts one after another (--auto=peoplecontent) and writes a contact sheet of each.</summary>
    private void PeopleContentDump()
    {
        foreach (string part in new[] { "elevenpeople", "elevenzombies", "elevengarments", "elevenitems", "elevenpets", "elevenvehicles" })
        {
            arguments["part"] = part;
            arguments["scale"] = part is "elevenvehicles" ? "1" : part is "elevenitems" or "elevenpets" ? "4" : "3";
            VarietyGallery();
        }
    }
}
