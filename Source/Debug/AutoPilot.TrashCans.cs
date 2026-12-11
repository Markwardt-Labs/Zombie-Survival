namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    private int canFails;

    private void CanCheck(bool ok, string text)
    {
        if (!ok)
        {
            canFails++;
            GD.Print($"TRASHCANS FAIL {text}");
        }
    }

    /// <summary>Shows the trash cans before and after they are tipped out: one of every paint on the streets and the tunnels as `cans_sheet.png`, the pictures alone as `cans_art.png`, one tipped by the prompt as `cans_work.png` (standing, at work, falling, lying) with the whole screen as `cans_street.png`, and prints `TRASHCANS FAIL` lines.</summary>
    private async Task TrashCans(GameWorld world)
    {
        world.Lighting.DebugFreezeClock = true;
        world.Lighting.Cycle.Set(12f);
        world.DebugMuteStory();
        world.DebugHeal();
        await Wait(0.4);

        List<(ZoneInfo Zone, int Index, StreetProp Prop)> picks = [];
        HashSet<(int, bool)> seen = [];
        foreach (ZoneInfo zone in world.City.Zones.Where(z => z.IsStreetLike))
        {
            HashSet<int> hidden = world.City.HiddenProps(zone);
            for (int i = 0; i < zone.StreetProps.Count; i++)
            {
                StreetProp prop = zone.StreetProps[i];
                if (!hidden.Contains(i) && TrashCanRules.CanTip(prop) && seen.Add((StreetLivery.Look(prop.Id, prop.Seed, zone.District), TrashCanRules.FallsRight(prop.Seed))) && picks.Count < 12)
                {
                    picks.Add((zone, i, prop));
                }
            }
        }

        CanCheck(picks.Count > 0, "a trash can exists");
        List<Image> art = [];
        for (int look = 0; look < StreetArt.Variants(TrashCanRules.PropId); look++)
        {
            foreach (Image image in new[] { StreetArt.Prop(TrashCanRules.PropId, look).ToTexture().GetImage(), TrashCanArt.Paint(look).ToTexture().GetImage() })
            {
                image.Resize(image.GetWidth() * 8, image.GetHeight() * 8, Image.Interpolation.Nearest);
                art.Add(image);
            }
        }

        WorldSheet("cans_art", art, 2);
        List<Image> crops = [];
        List<Image> work = [];
        bool played = false;
        foreach ((ZoneInfo zone, int index, StreetProp prop) in picks)
        {
            Vector2 stand = prop.Position + new Vector2(-16f, 6f);
            Vector2 center = prop.Position + new Vector2(0f, -14f);
            world.DebugClearZone(zone.Id);
            world.DebugTeleport(zone.Id, stand);
            await Wait(0.9);
            if (!played)
            {
                played = true;
                CanCheck(world.PromptText == TrashCanRules.Prompt, $"the prompt offers to tip it out (it says {world.PromptText})");
                work.Add(CropImage(world, center, 40f, 28f, 6));
                await Tap(GameInput.Interact);
                await Wait(0.4);
                work.Add(CropImage(world, center, 40f, 28f, 6));
                for (int frame = 0; frame < 200 && !world.CanTipped(zone.Id, index); frame++)
                {
                    await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
                }

                await Wait(0.08);
                work.Add(CropImage(world, center, 40f, 28f, 6));
                await Wait(1.2);
                work.Add(CropImage(world, center, 40f, 28f, 6));
                GetViewport().GetTexture().GetImage().SavePng($"{output}/cans_street.png");
                CanCheck(world.CanTipped(zone.Id, index), "holding the prompt tips the can");
                CanCheck(world.PromptText != TrashCanRules.Prompt || world.DebugLocalView.CanLies(index), "a tipped can is not offered again");
            }

            // Stand aside so the can is not hidden behind the figure.
            world.DebugTeleport(zone.Id, prop.Position + new Vector2(52f, 8f));
            await Wait(0.5);
            if (!world.CanTipped(zone.Id, index))
            {
                crops.Add(CropImage(world, center, 40f, 28f, 4));
                world.DebugTeleport(zone.Id, stand);
                await Wait(0.2);
                world.DebugTipCan(world.Local.PeerId, zone.Id, index);
                world.DebugTeleport(zone.Id, prop.Position + new Vector2(52f, 8f));
                await Wait(0.8);
            }

            CanCheck(world.DebugLocalView.CanLies(index), $"can {index} of zone {zone.Id} lies down");
            crops.Add(CropImage(world, center, 40f, 28f, 4));
        }

        // A view built afresh shows the can still lying.
        if (picks.Count > 0)
        {
            (ZoneInfo zone, int index, StreetProp prop) = picks[0];
            world.DebugClearZone(zone.Id);
            world.DebugTeleport(zone.Id, prop.Position + new Vector2(52f, 8f));
            await Wait(0.9);
            CanCheck(world.DebugLocalView.CanLies(index), "the first can still lies after coming back");
            crops.Add(CropImage(world, prop.Position + new Vector2(0f, -14f), 40f, 28f, 4));
        }

        WorldSheet("cans_sheet", crops, 4);
        WorldSheet("cans_work", work, 2);
        GD.Print(canFails == 0 ? "trashcans: ok" : $"trashcans: {canFails} FAIL");
    }
}
