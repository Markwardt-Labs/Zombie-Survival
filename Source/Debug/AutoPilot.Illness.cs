namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Gets infected by hits, loses health, is cured with antiseptic and gets sick from dirty water but not from purified water, with screenshots of the status label.</summary>
    private async Task Illness(GameWorld world)
    {
        world.DebugTeleport(3, new Vector2(1200, CityMap.LaneY));
        world.DebugGive("antiseptic", 1);
        world.DebugGive("water", 3);
        world.DebugGive("purified", 1);
        world.DebugGive("soda", 3);
        await Wait(0.8);
        Shot("illness_start");
        int hits = 0;
        while (!world.Illness.Infected && hits < 40)
        {
            world.HurtPlayer(world.Local, 1f, 1f, ZombieKind.Drowned);
            hits++;
            await Wait(0.6);
        }

        world.DebugHeal();
        float health = world.Local.Health;
        GD.Print($"infected={world.Illness.Infected} after {hits} drowned hits, health={health:0}");
        await Wait(0.5);
        Shot("illness_infected");
        await Wait(8.5);
        GD.Print($"after 8 s: health={world.Local.Health:0} (was {health:0}) stamina factor={world.IllnessStamina:0.00}");
        Shot("illness_draining");
        world.Local.Health = 12f;
        await Wait(9.0);
        GD.Print($"floor: health={world.Local.Health:0}");
        int antiseptic = Array.FindIndex(world.Local.Bag.Slots, s => s != null && s.Id == "antiseptic");
        world.UseSlot(antiseptic);
        await Wait(0.6);
        GD.Print($"cured={!world.Illness.Infected}");
        Shot("illness_cured");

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
        world.Illness.Load(false, 0f);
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
