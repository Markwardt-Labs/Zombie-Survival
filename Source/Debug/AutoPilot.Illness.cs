namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Gets sick from dirty water but not from purified water, with screenshots of the status label.</summary>
    private async Task Illness(GameWorld world)
    {
        world.DebugTeleport(3, new Vector2(1200, CityMap.LaneY));
        world.DebugGive("antiseptic", 1);
        world.DebugGive("water", 3);
        world.DebugGive("purified", 1);
        world.DebugGive("soda", 3);
        await Wait(0.8);
        Shot("illness_start");
        world.UseSlot(Array.FindIndex(world.Local.Bag.Slots, s => s != null && s.Id == "antiseptic"));
        GD.Print($"hits never infect: sick={world.Illness.Sick}");
        int drinks = 0;
        while (!world.Illness.Sick && drinks < 30)
        {
            world.DebugGive("water", 1);
            int slot = Array.FindIndex(world.Local.Bag.Slots, s => s != null && s.Id == "water");
            world.UseSlot(slot);
            drinks++;
        }

        await Wait(0.8);
        GD.Print($"sick={world.Illness.Sick} after {drinks} bottles of dirty water, left={world.Illness.SickLeft:0}s safeWater={world.SafeWater} speedFactor={world.Illness.SpeedFactor}");
        Shot("illness_sick");
        float x = world.Local.Position.X;
        Input.ActionPress(GameInput.Right);
        await Wait(2.0);
        Input.ActionRelease(GameInput.Right);
        GD.Print($"sick walk: {world.Local.Position.X - x:0} px in 2 s");
        world.Illness.Load(0f);
        int sickAfterPurified = 0;
        for (int i = 0; i < 30; i++)
        {
            world.DebugGive("purified", 1);
            world.UseSlot(Array.FindIndex(world.Local.Bag.Slots, s => s != null && s.Id == "purified"));
            sickAfterPurified += world.Illness.Sick ? 1 : 0;
        }

        GD.Print($"purified water made the player sick {sickAfterPurified} times in 30");
    }
}
