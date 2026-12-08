namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Gets the pity of the local player's information searches, for automated runs.</summary>
    public float DebugPity => Locations.Pity;

    /// <summary>Searches up to a number of unsearched information objects of ordinary buildings through the real host path, best objects first, and stops as soon as the local player knows one more location than before. Returns how many were searched, for automated runs.</summary>
    public int DebugSearchUntilFound(int most)
    {
        int before = Locations.Known.Count;
        int searched = 0;
        foreach ((ZoneInfo zone, ContainerInfo container) in City.Zones.Where(z => z.IsRoom && !City.Buildings[z.BuildingId].IsManor && !IsPlaceBuilding(z.BuildingId)).SelectMany(z => z.Containers.Select(c => (z, c))).Where(p => InformationRules.Weight(p.c.Kind, City.Buildings[p.z.BuildingId].Type) > 0f && !IsSearched(p.z.Id, p.c.Id)).OrderByDescending(p => InformationRules.Weight(p.c.Kind, City.Buildings[p.z.BuildingId].Type)).ThenBy(p => p.z.Id).ThenBy(p => p.c.Id))
        {
            if (searched >= most || Locations.Known.Count > before)
            {
                break;
            }

            searched++;
            HostSearch(Local.PeerId, zone.Id, container.Id);
        }

        return searched;
    }

    /// <summary>Tells the local player where a source is the way a rumour would, going through the gate, for automated runs.</summary>
    public bool DebugLearn(LocationId id)
        => Learn(id);
}
