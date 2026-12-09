namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private (float RoomSize, float Wet) echoNow = (-1f, -1f);

    /// <summary>Gets the echo set for where the local player stands, for automated runs.</summary>
    public (float RoomSize, float Wet) Echo => echoNow;

    // Rooms and tunnels ring a little, by their size and what is in them; only a change touches the audio server.
    private void UpdateEcho(ZoneInfo zone)
    {
        RoomType type = zone.RoomType;
        float area = 0f;
        if (zone.IsRoom)
        {
            foreach (RoomSection section in zone.Sections)
            {
                if (Local.Position.X >= section.X0 && Local.Position.X <= section.X1 && Local.Position.Y <= section.Y1 + 8f)
                {
                    type = section.Type;
                    area = section.Width * section.Depth;
                    break;
                }
            }
        }

        (float RoomSize, float Wet) next = SoundPicks.Echo(zone.Kind, type, area);
        if (Math.Abs(next.RoomSize - echoNow.RoomSize) > 0.02f || Math.Abs(next.Wet - echoNow.Wet) > 0.01f)
        {
            echoNow = next;
            AudioBuses.SetEcho(next.RoomSize, next.Wet);
        }
    }

    // The sound of going through a gate: a front door sounds like the door painted on the facade.
    private string GateSound(GateInfo gate)
        => gate.Kind == GateKind.FrontDoor && gate.BuildingId >= 0 ? SoundPicks.FrontDoor(ArtLibrary.Facade(City.Buildings[gate.BuildingId]).Painted.FrontDoor) : "door";

    // The sound of a door between two rooms, by what the rooms are for.
    private string DoorwaySound(int zoneId, int doorId)
    {
        ZoneInfo zone = City.Zones[zoneId];
        foreach (Doorway doorway in zone.Doorways)
        {
            if (doorway.DoorId != doorId)
            {
                continue;
            }

            Vector2 across = doorway.Horizontal ? new Vector2(0f, 14f) : new Vector2(14f, 0f);
            Vector2 at = new(doorway.X, doorway.Y);
            return SoundPicks.Doorway(RoomTypeAt(zone, at - across), RoomTypeAt(zone, at + across));
        }

        return "door";
    }

    private static RoomType RoomTypeAt(ZoneInfo zone, Vector2 point)
    {
        foreach (RoomSection section in zone.Sections)
        {
            if (point.X >= section.X0 && point.X <= section.X1 && point.Y >= section.Y0 && point.Y <= section.Y1)
            {
                return section.Type;
            }
        }

        return zone.RoomType;
    }
}
