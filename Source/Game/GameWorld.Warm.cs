namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>How close to a door the local player is when the art of the room behind it starts painting in the background.</summary>
    public static readonly float WarmReach = 320f;

    /// <summary>How many rooms paint ahead at once.</summary>
    public static readonly int MaxWarming = 2;

    private readonly HashSet<int> warmed = [];

    private readonly List<Func<bool>> warming = [];

    private float warmTimer;

    private bool? warmDisabled;

    /// <summary>Gets how many zones had the art behind their doors painted ahead of the player so far.</summary>
    public int WarmedZones => warmed.Count;

    /// <summary>Starts painting the art of the zones behind the doors, gates and stairs near the local player on the worker threads, so walking through one only makes textures instead of painting every prop of a room in one frame. The painted art stays in the library caches, which are bounded by what the cities use, and no node is made.</summary>
    private void UpdateZoneWarm(float dt)
    {
        warming.RemoveAll(ready => ready());
        warmTimer -= dt;
        if (warmTimer > 0f || Local == null || Local.Dead || warming.Count >= MaxWarming)
        {
            return;
        }

        warmTimer = 0.35f;
        warmDisabled ??= OS.GetCmdlineUserArgs().Contains("--noprewarm");
        if (warmDisabled == true)
        {
            return;
        }

        ZoneInfo here = City.Zones[Local.Zone];
        foreach (GateInfo gate in here.Gates)
        {
            ZoneInfo target = City.Zones[City.Other(gate).ZoneId];
            if (target.Id == here.Id || views.ContainsKey(target.Id) || warmed.Contains(target.Id) || here.Arrival(gate).DistanceTo(Local.Position) > WarmReach)
            {
                continue;
            }

            warmed.Add(target.Id);
            float x = City.Zones[target.Id].Arrival(City.Other(gate)).X;
            warming.Add(ArtLibrary.Batch(() =>
            {
                if (target.IsRoom)
                {
                    ArtLibrary.PrepareRoom(target, City);
                }
                else
                {
                    ZoneView.PrefetchAround(City, target, x);
                }
            }));
            if (warming.Count >= MaxWarming)
            {
                return;
            }
        }
    }
}
