namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Runs the weapon, idle pose and dog breed contact sheets one after another (--auto=weaponsidle); each part is a variety gallery sheet, or pass --part=weaponlook_Bat style names to shoot just one.</summary>
    private void WeaponsIdleDump()
    {
        string only = arguments.GetValueOrDefault("part", string.Empty);
        List<string> parts = [.. Enum.GetValues<WeaponStyle>().Where(s => s != WeaponStyle.None).Select(s => $"weaponlook_{s}"), "npcidle", "npcidlenight", "dogbreeds"];
        foreach (string part in parts.Where(p => only.Length == 0 || p.StartsWith(only, StringComparison.Ordinal)))
        {
            arguments["part"] = part;
            arguments["scale"] = part.StartsWith("weaponlook_", StringComparison.Ordinal) ? "2" : "3";
            arguments["width"] = part.StartsWith("weaponlook_", StringComparison.Ordinal) ? "1700" : part == "dogbreeds" ? "1900" : "1600";
            VarietyGallery();
        }
    }

    /// <summary>Adds the rows of the weapon, idle and dog gallery parts: per weapon item the item icon, an idle frame and two swing or aim frames.</summary>
    private bool AddWeaponIdleItems(string part, List<(string Label, List<Image> Images)> items)
    {
        if (part.StartsWith("weaponlook_", StringComparison.Ordinal))
        {
            WeaponStyle style = Enum.Parse<WeaponStyle>(part["weaponlook_".Length..]);
            SurvivorLook look = SurvivorLook.Gallery[0];
            foreach (string id in WeaponLooks.Ids.Where(i => ItemCatalog.Get(i).Style == style))
            {
                FigureFrames frames = ArtLibrary.Survivor(look, style, WeaponLooks.Code(id));
                int mid = frames.Attack.Length / 2;
                items.Add((id, [ItemIcons.Icon(LegendaryRules.IconOf(id)).Image, frames.Idle[0].GetImage(), frames.Walk[1].GetImage(), frames.Attack[mid].GetImage(), frames.Attack[Math.Min(frames.Attack.Length - 1, mid + 1)].GetImage()]));
            }

            return true;
        }

        switch (part)
        {
            case "weaponmods":
                foreach (string id in new[] { "bat", "knife", "crowbar", "pipe", "pistol", "huntingrifle", "shotgun", "crossbow", "smg" }.Where(i => WeaponLooks.Code(i) > 0))
                {
                    ItemDef def = ItemCatalog.Get(id);
                    bool ranged = RangedRules.IsRanged(id);
                    SurvivorLook gallery = SurvivorLook.Gallery[0];
                    foreach (string mods in new[] { string.Empty }.Concat(ModRules.All.Where(m => ranged ? m.Ranged : m.Melee).Select(m => m.Id)))
                    {
                        int look = ModLook.Combine(WeaponLooks.Code(id), ModLook.Mask(mods));
                        FigureFrames frames = ArtLibrary.Survivor(gallery, def.Style, look);
                        int mid = frames.Attack.Length / 2;
                        items.Add(($"{id} {(mods.Length == 0 ? "plain" : mods)}", [ItemIcons.WithMods(ItemIcons.Icon(LegendaryRules.IconOf(id)), ModLook.Mask(mods), ranged).Image, frames.Idle[0].GetImage(), frames.Attack[mid].GetImage()]));
                    }
                }

                return true;
            case "npcidle":
                foreach (NpcIdlePose pose in Enum.GetValues<NpcIdlePose>().Where(p => p is not (NpcIdlePose.None or NpcIdlePose.Pace)))
                {
                    List<Image> images = [];
                    foreach (int look in new[] { 0, 3 })
                    {
                        images.AddRange(IdleArt.Build(SurvivorLook.Gallery[look])[(int)pose].Select(t => t.GetImage()));
                    }

                    items.Add((pose.ToString(), images));
                }

                items.Add(("Pace", [ArtLibrary.Survivor(SurvivorLook.Gallery[0], WeaponStyle.None).Walk[1].GetImage(), ArtLibrary.Survivor(SurvivorLook.Gallery[0], WeaponStyle.None).Walk[3].GetImage()]));
                return true;
            case "npcidlenight":
                for (int look = 0; look < Math.Min(8, SurvivorLook.Gallery.Length); look++)
                {
                    items.Add(($"sleep {look}", IdleArt.Build(SurvivorLook.Gallery[look])[(int)NpcIdlePose.Sleep].Select(t => t.GetImage()).ToList()));
                }

                return true;
            case "dogbreeds":
                foreach (DogBreed breed in Enum.GetValues<DogBreed>())
                {
                    items.Add(($"{breed} builds", [.. Enumerable.Range(0, DogArt.Traits).Select(t => DogArt.Frames(breed, 0, t).Idle[0].GetImage())]));
                    items.Add(($"{breed} coats", [.. Enumerable.Range(1, 6).Select(c => DogArt.Frames(breed, c, c + 2).Idle[0].GetImage())]));
                    items.Add(($"{breed} sit", [.. Enumerable.Range(0, 6).Select(c => DogArt.Frames(breed, c, c * 2).Sit[0].GetImage())]));
                }

                return true;
            default:
                return false;
        }
    }
}
