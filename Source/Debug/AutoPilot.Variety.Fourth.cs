namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Adds the rows of the fourth round gallery parts: street props (--part=fourth), interior props (fourthinterior), the new zombie outfits (fourthzombies), the new survivor garments and hats (fourthpeople) and the new dog coats (fourthdogs).</summary>
    private bool AddFourthItems(string part, List<(string Label, List<Image> Images)> items)
    {
        switch (part)
        {
            case "fourth":
                foreach (string id in StreetPropCatalog.FourthIds)
                {
                    items.Add((id, Enumerable.Range(0, 3).Select(v => ArtLibrary.StreetProp(id, v).GetImage()).ToList()));
                }

                return true;
            case "fourthinterior":
                foreach (string id in PropCatalog.FourthIds)
                {
                    items.Add((id, Enumerable.Range(0, 3).Select(v => ArtLibrary.Prop(PropCatalog.Get(id), v).GetImage()).ToList()));
                }

                return true;
            case "fourthzombies":
                foreach (ZombieKind kind in new[] { ZombieKind.Walker, ZombieKind.Runner })
                {
                    foreach (int outfit in Enumerable.Range(7, ZombieOutfits.Count - 7))
                    {
                        items.Add(($"{kind} {ZombieOutfits.Name(outfit)}", Enumerable.Range(0, 3).Select(v => ArtLibrary.Zombie(kind, ZombieOutfits.Variant(outfit, v)).Idle[0].GetImage()).ToList()));
                    }
                }

                return true;
            case "fourthpeople":
                foreach (int vest in Enumerable.Range(27, SurvivorLook.MaxVest - 26))
                {
                    items.Add(($"vest {vest}", [.. new[] { false, true }.Select(female => ArtLibrary.Survivor(new SurvivorLook { Vest = vest, Female = female, Shirt = vest % 18, Pant = vest % 12, HairStyle = vest % 8 }, WeaponStyle.None).Idle[0].GetImage())]));
                }

                foreach (int accessory in Enumerable.Range(11, 5))
                {
                    items.Add(($"hat {accessory}", [.. new[] { false, true }.Select(female => ArtLibrary.Survivor(new SurvivorLook { Accessory = accessory, Female = female, HairStyle = accessory % 8, Shirt = 2 }, WeaponStyle.None).Idle[0].GetImage())]));
                }

                items.Add(("skins", [.. Enumerable.Range(SurvivorLook.Skins.Length - 3, 3).Select(skin => ArtLibrary.Survivor(new SurvivorLook { Skin = skin, HairColor = skin, Shirt = 20, Pant = 13 }, WeaponStyle.None).Idle[0].GetImage())]));
                return true;
            case "fourthdogs":
                foreach (DogBreed breed in Enum.GetValues<DogBreed>())
                {
                    items.Add(($"dog {breed}", [.. Enumerable.Range(5, DogArt.Coats - 5).Select(c => DogArt.Frames(breed, c).Idle[0].GetImage())]));
                }

                return true;
            default:
                return false;
        }
    }
}
