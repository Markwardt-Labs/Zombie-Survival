namespace Markwardt.ZombieSurvival;

/// <summary>Finds where a contract board hangs on the back wall of a room.</summary>
public static class ContractBoards
{
    /// <summary>Returns the x of a board on the back wall of a room, as near a wanted x as it can be: standable below it, clear of doors and stairs and of furniture that stands against the wall. Null when the wall has no room for one.</summary>
    public static float? FindX(ZoneInfo room, float wanted)
    {
        float y = room.Floor.Position.Y + 14f;
        for (int i = 0; i < 60; i++)
        {
            float offset = ((i + 1) / 2) * 24f * (i % 2 == 0 ? 1f : -1f);
            float x = MathF.Round(Math.Clamp(wanted + offset, 50f, room.Width - 50f));
            Vector2 point = new(x, y);
            if (!room.CanStand(point, true) || room.Gates.Any(g => room.Arrival(g).DistanceTo(point) < 80f))
            {
                continue;
            }

            if (room.Props.Any(p => Math.Abs(p.X - x) < (p.Def.Width / 2f) + 26f && p.FootY < room.Floor.Position.Y + 46f))
            {
                continue;
            }

            return x;
        }

        return null;
    }
}
