namespace Markwardt.ZombieSurvival;

public class InteriorGeneratorTests(Node testScene) : TestClass(testScene)
{
    private static BuildingInfo Make(BuildingType type, int seed, int width = 180)
        => new()
        {
            Id = seed,
            Type = type,
            Seed = seed,
            Width = width,
            Ruin = 1,
            CenterX = 100,
            BaseY = 100,
            Infestation = Infestation.Few,
            Row = 0,
        };

    [Test]
    public void EveryBuildingTypeGetsAUsableInterior()
    {
        foreach (BuildingType type in Enum.GetValues<BuildingType>())
        {
            for (int seed = 1; seed <= 6; seed++)
            {
                InteriorLayout layout = InteriorGenerator.Generate(Make(type, seed * 31, 200));
                layout.Width.ShouldBeGreaterThanOrEqualTo(540);
                layout.CanStand(layout.DoorSpawn).ShouldBeTrue($"{type} {seed} door spawn blocked");
                layout.Containers.Count.ShouldBeGreaterThanOrEqualTo(type == BuildingType.Manor ? 0 : 4);
                layout.Rooms.Count.ShouldBeGreaterThan(0);
            }
        }
    }

    [Test]
    public void SameSeedGivesSameLayoutAndDifferentSeedsDiffer()
    {
        InteriorLayout a = InteriorGenerator.Generate(Make(BuildingType.House, 5));
        InteriorLayout b = InteriorGenerator.Generate(Make(BuildingType.House, 5));
        InteriorLayout c = InteriorGenerator.Generate(Make(BuildingType.House, 6));
        string Key(InteriorLayout l) => string.Join(",", l.Props.Select(p => $"{p.Def.Id}@{p.X:0}"));
        Key(a).ShouldBe(Key(b));
        Key(a).ShouldNotBe(Key(c));
    }

    [Test]
    public void DoorwaysBetweenRoomsStayOpen()
    {
        for (int seed = 1; seed <= 20; seed++)
        {
            InteriorLayout layout = InteriorGenerator.Generate(Make(BuildingType.Apartments, seed, 280));
            foreach (PartitionInfo partition in layout.Partitions)
            {
                float y = InteriorLayout.FloorTop + ((partition.GapStart + partition.GapEnd) / 2f);
                layout.CanStand(new Vector2(partition.X, y)).ShouldBeTrue();
            }
        }
    }

    [Test]
    public void ManorInteriorHasEveryFacility()
    {
        InteriorLayout layout = InteriorGenerator.Generate(Make(BuildingType.Manor, 3, 520));
        layout.IsManor.ShouldBeTrue();
        foreach (ManorSpecial special in new[] { ManorSpecial.Stash, ManorSpecial.Ledger, ManorSpecial.Bed, ManorSpecial.Workbench, ManorSpecial.Kitchen })
        {
            layout.Props.Any(p => p.Special == (int)special).ShouldBeTrue();
        }
    }
}
