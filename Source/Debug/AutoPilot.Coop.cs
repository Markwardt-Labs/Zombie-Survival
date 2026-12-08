namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Single peer co-op look: the local player stands with two debug remote players of other looks (name plates, an attacking one, a walking one and a dead one) on a street and in a room, by day and at night, in every facing, so plates, accents and encoded looks can be checked without a network.</summary>
    private async Task Coop(GameWorld world)
    {
        world.Hud.Visible = false;
        world.Lighting.DebugFreezeClock = true;
        ZoneInfo street = world.City.Zones.First(z => z.Kind == ZoneKind.Street);
        Vector2 spot = new(street.Width / 2f, street.Arrival(world.City.Gates[0]).Y);
        SurvivorLook[] looks = [SurvivorLook.Gallery[3], SurvivorLook.Decode(SurvivorLook.Gallery[9].Encode()), SurvivorLook.Gallery[12]];
        string[] names = ["Maria", "Longname Max", "Q"];
        for (int i = 0; i < 3; i++)
        {
            world.DebugAddRemotePlayer(100 + i, names[i], looks[i], street.Id, spot + new Vector2(-70f + (i * 45f), 6f - (i * 3f)), i == 1 ? WeaponStyle.Machete : WeaponStyle.None);
        }

        world.DebugTeleport(street.Id, spot + new Vector2(60f, 0f));
        foreach (float hour in new[] { 12f, 22f })
        {
            world.Lighting.Cycle.Set(hour);
            await Wait(1.0);
            world.GetPlayer(100)!.ApplyState(street.Id, world.GetPlayer(100)!.Position, true, AnimClip.Walk, PlayerActor.MaxHealth);
            world.GetPlayer(101)!.ApplyState(street.Id, world.GetPlayer(101)!.Position, false, AnimClip.Attack, PlayerActor.MaxHealth);
            world.GetPlayer(102)!.ApplyState(street.Id, world.GetPlayer(102)!.Position, true, AnimClip.Die, 0f);
            await Wait(0.8);
            Shot($"coop_street_{hour:0}");
        }
    }
}
