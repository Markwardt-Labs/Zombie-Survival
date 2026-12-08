namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Adds the rows of the variety gallery parts about the world: ground, skyline, places and hostiles.</summary>
    private bool AddWorldItems(string part, List<(string Label, List<Image> Images)> items)
    {
        switch (part)
        {
            case "ground":
                items.Add(("sidewalks", [.. Enumerable.Range(0, GroundDetail.SidewalkStyles).Select(s => ArtLibrary.GroundSidewalk(s).GetImage())]));
                items.Add(("curbs", [.. Enumerable.Range(0, GroundDetail.CurbStyles).Select(s => ArtLibrary.GroundCurb(s).GetImage())]));
                foreach (GroundMark mark in Enum.GetValues<GroundMark>())
                {
                    items.Add((mark.ToString(), [ArtLibrary.GroundMarkTexture(mark).GetImage()]));
                }

                return true;
            case "places":
                foreach (SpecialLocation place in SpecialCatalog.All)
                {
                    items.Add(($"{place.Character.Title}", [ArtLibrary.Survivor(place.Character.Look, WeaponStyle.None).Idle[0].GetImage(), ArtLibrary.Survivor(place.Character.Look, WeaponStyle.None).Walk[1].GetImage()]));
                }

                return true;
            case "hostiles":
                foreach (District district in Enum.GetValues<District>())
                {
                    items.Add((district.ToString(), [.. new[] { HostileKind.Scout, HostileKind.Raider, HostileKind.Leader }.Select(k => ArtLibrary.Hostile(k, 2, district).Idle[0].GetImage())]));
                }

                foreach (DogBreed breed in Enum.GetValues<DogBreed>())
                {
                    items.Add(($"dog {breed}", [.. Enumerable.Range(0, DogArt.Coats).Select(c => DogArt.Frames(breed, c).Idle[0].GetImage())]));
                }

                return true;
            default:
                return false;
        }
    }
}
