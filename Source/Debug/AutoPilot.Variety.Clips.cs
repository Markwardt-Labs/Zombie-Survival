namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Adds the clip gallery parts: survivors with a hat, hair, beard, vest and pack under several weapons (--part=lookclips) and every zombie kind (--part=zombieclips), each as one frame of idle, walk, sprint, attack at the hit frame, hurt, search and the end of the death clip, to check clipping and the order of pack, weapon, hat and hair.</summary>
    private bool AddClipItems(string part, List<(string Label, List<Image> Images)> items)
    {
        static List<Image> Clips(FigureFrames f)
            => [f.Idle[0].GetImage(), f.Walk[f.Walk.Length / 2].GetImage(), f.Sprint[f.Sprint.Length / 2].GetImage(), f.Attack[Math.Min(f.HitFrame, f.Attack.Length - 1)].GetImage(), f.Hurt[0].GetImage(), f.Search[f.Search.Length / 2].GetImage(), f.Die[^1].GetImage()];

        switch (part)
        {
            case "lookclips":
                WeaponStyle[] weapons = [WeaponStyle.Bat, WeaponStyle.Machete, WeaponStyle.Pistol, WeaponStyle.Rifle, WeaponStyle.Crossbow, WeaponStyle.FireAxe, WeaponStyle.None];
                for (int i = 0; i < 14; i++)
                {
                    SurvivorLook look = new()
                    {
                        Female = i % 2 == 1,
                        Accessory = 16 + ((i * 3) % (SurvivorLook.MaxAccessory - 15)),
                        HairStyle = (i * 5) % (SurvivorLook.HairStyleNames.Length),
                        Beard = i % SurvivorLook.BeardNames.Length,
                        Pack = 1 + (i % SurvivorLook.MaxPack),
                        Vest = 35 + ((i * 2) % (SurvivorLook.MaxVest - 34)),
                        Shirt = i % 18,
                        Pant = i % 12,
                        HairColor = i % 11,
                    };
                    WeaponStyle weapon = weapons[i % weapons.Length];
                    items.Add(($"look {i} hat {look.Accessory} hair {look.HairStyle} beard {look.Beard} pack {look.Pack} vest {look.Vest} {weapon}", Clips(ArtLibrary.Survivor(look, weapon))));
                }

                return true;
            case "zombieclips":
                foreach (ZombieKind kind in Enum.GetValues<ZombieKind>())
                {
                    items.Add(($"{kind}", Clips(ArtLibrary.Zombie(kind, 1))));
                }

                return true;
            default:
                return false;
        }
    }
}
