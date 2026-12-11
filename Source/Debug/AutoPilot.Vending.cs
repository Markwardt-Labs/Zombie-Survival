namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    private int vendingFails;

    private void VendingCheck(bool ok, string text)
    {
        if (!ok)
        {
            vendingFails++;
            GD.Print($"VENDING FAIL {text}");
        }
    }

    /// <summary>Shows the vending machines before and after they are broken open: the indoor machines of rooms, the single street machines of both colors and the double machines of the sidewalks, as `vending_sheet.png` (before and after), one of each smashed by the prompt as `vending_work.png` (at work, then done), the first prompt as `vending_prompt.png` and prints `VENDING FAIL` lines.</summary>
    private async Task Vending(GameWorld world)
    {
        world.Lighting.DebugFreezeClock = true;
        world.Lighting.DebugBrightInteriors = true;
        world.Lighting.Cycle.Set(12f);
        world.DebugMuteStory();
        world.DebugHeal();
        await Wait(0.4);

        List<(ZoneInfo Zone, ContainerInfo Box, Vector2 Use, Vector2 Center)> picks = [];
        HashSet<string> seen = [];
        foreach (ZoneInfo zone in world.City.Zones.Where(z => z.IsRoom && !world.City.Buildings[z.BuildingId].IsManor && !world.IsPlaceBuilding(z.BuildingId)))
        {
            foreach (ContainerInfo box in zone.Containers)
            {
                PlacedProp prop = zone.Props.First(p => p.Index == box.PropIndex);
                if (prop.Def.Id == "vending_machine" && picks.Count < 3)
                {
                    picks.Add((zone, box, prop.UsePoint, new Vector2(prop.X, prop.FootY - 28f)));
                }
            }
        }

        foreach (ZoneInfo zone in world.City.Zones.Where(z => z.IsStreetLike || z.IsRoof))
        {
            foreach (ContainerInfo box in zone.Containers)
            {
                StreetProp prop = StreetContainers.PropOf(zone, box);
                if (prop.Id == "street_vending" && seen.Add($"street{prop.Seed % 2}"))
                {
                    picks.Add((zone, box, box.UsePoint, prop.Position + new Vector2(0f, -26f)));
                }
            }
        }

        List<Image> crops = [];
        List<Image> work = [];
        HashSet<bool> played = [];
        bool prompted = false;
        foreach ((ZoneInfo zone, ContainerInfo box, Vector2 use, Vector2 center) in picks)
        {
            world.DebugClearZone(zone.Id);
            world.DebugTeleport(zone.Id, use);
            await Wait(0.9);
            if (!prompted)
            {
                prompted = true;
                GetViewport().GetTexture().GetImage().SavePng($"{output}/vending_prompt.png");
            }

            ZoneView view = world.DebugLocalView;
            // One machine of a room and one of a sidewalk are opened as a player would, by the prompt.
            bool play = played.Add(zone.IsRoom);
            if (play)
            {
                // The second one is levered open with a crowbar.
                if (played.Count > 1)
                {
                    world.Local.Bag.Add("crowbar", 1);
                }

                VendingCheck(world.PromptText?.Contains("Smash the vending machine") == true, $"the prompt offers to smash (it says {world.PromptText})");
                await Tap(GameInput.Interact);
                VendingCheck(world.SearchingStance == SearchStance.Reach, $"the machine is worked at standing ({world.SearchingStance})");
                work.Add(CropImage(world, center, 40f, 40f, 4));
                await Wait(2.5);
                VendingCheck(world.IsSearched(zone.Id, box.Id), $"holding the prompt opens the machine of zone {zone.Id}");
                work.Add(CropImage(world, center, 40f, 40f, 4));
            }

            // Stand aside so the machine is not hidden behind the figure.
            world.DebugTeleport(zone.Id, use + new Vector2(46f, 6f));
            await Wait(0.5);
            if (!play)
            {
                crops.Add(CropImage(world, center, 40f, 40f, 4));
                world.DebugSearchFor(world.Local.PeerId, zone.Id, box.Id);
            }

            world.RefreshContainerLooks();
            await Wait(0.4);
            VendingCheck((view.ContainerLookKey(box.Id) & 1) == 1, $"machine {box.Id} of zone {zone.Id} shows broken");
            crops.Add(CropImage(world, center, 40f, 40f, 4));
        }

        // The double machines are scenery: someone got to some of them before.
        HashSet<int> pairs = [];
        foreach (ZoneInfo zone in world.City.Zones.Where(z => z.IsStreetLike))
        {
            foreach (StreetProp prop in zone.StreetProps.Where(p => p.Id == "vending_pair"))
            {
                if (pairs.Add(prop.Seed % StreetArt.Variants(prop.Id)) && pairs.Count <= 4)
                {
                    world.DebugClearZone(zone.Id);
                    world.DebugTeleport(zone.Id, prop.Position + new Vector2(60f, 14f));
                    await Wait(0.9);
                    crops.Add(CropImage(world, prop.Position + new Vector2(0f, -26f), 40f, 40f, 4));
                }
            }
        }

        VendingCheck(picks.Count > 0, "a vending machine exists");
        WorldSheet("vending_sheet", crops, 4);
        WorldSheet("vending_work", work, 2);
        GD.Print($"vending: {picks.Count} machines, {pairs.Count} double machine looks, {(vendingFails == 0 ? "ok" : $"{vendingFails} FAIL")}");
    }
}
