namespace Markwardt.ZombieSurvival;

public class WallSolidityTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    private static IEnumerable<(int Seed, ZoneInfo Zone)> Floors()
    {
        foreach (int seed in seeds)
        {
            foreach (ZoneInfo zone in TestCities.Get(seed).Zones.Where(z => z.IsRoom && z.Doorways.Count > 0))
            {
                yield return (seed, zone);
            }
        }
    }

    // The same three attempts as PlayerActor.TryMove (straight, x only, y only), on the same ZoneInfo.CanStand.
    private static Vector2 Move(ZoneInfo zone, Vector2 at, Vector2 step)
    {
        Vector2 target = at + step;
        if (zone.CanStand(target))
        {
            return target;
        }

        Vector2 xOnly = new(at.X + step.X, at.Y);
        if (step.X != 0 && zone.CanStand(xOnly))
        {
            return xOnly;
        }

        Vector2 yOnly = new(at.X, at.Y + step.Y);
        return step.Y != 0 && zone.CanStand(yOnly) ? yOnly : at;
    }

    [Test]
    public void PartitionBlockersAreAtLeastAsThickAsTheDrawnWallAndItsFrame()
    {
        ZoneInfo.PartitionHalf.ShouldBeGreaterThanOrEqualTo(8f);
        ZoneInfo.PartitionHalf.ShouldBeGreaterThanOrEqualTo(WallSlice.HalfWidth + ZoneInfo.FootInset);
        int walls = 0;
        foreach ((int seed, ZoneInfo zone) in Floors())
        {
            foreach (Doorway door in zone.Doorways.Where(d => !d.Horizontal))
            {
                string where = $"seed {seed} {zone.Name} door {door.DoorId}";
                float bottom = Math.Min(door.To, zone.Floor.End.Y);
                for (float y = door.From; y < bottom; y += 6f)
                {
                    if (Math.Abs(y - door.Y) <= door.HalfWidth)
                    {
                        continue;
                    }

                    for (float d = -(ZoneInfo.PartitionHalf - 0.25f); d < ZoneInfo.PartitionHalf; d += 1.5f)
                    {
                        zone.CanStand(new Vector2(door.X + d, y)).ShouldBeFalse($"{where} at {d},{y}");
                    }
                }

                // The frame posts at both ends of the gap are covered too.
                foreach (float edge in new[] { door.Y - door.HalfWidth - 1f, door.Y + door.HalfWidth + 1f })
                {
                    zone.CanStand(new Vector2(door.X - 8f, edge)).ShouldBeFalse(where);
                    zone.CanStand(new Vector2(door.X + 8f, edge)).ShouldBeFalse(where);
                }

                door.Block.Size.X.ShouldBe(ZoneInfo.PartitionHalf * 2f, where);
                walls++;
            }
        }

        walls.ShouldBeGreaterThan(100);
    }

    [Test]
    public void AFootSweptAcrossAPartitionOrAnOuterWallNeverEntersTheDrawnWall()
    {
        int sweeps = 0;
        foreach ((int seed, ZoneInfo zone) in Floors().Take(25))
        {
            foreach (Doorway door in zone.Doorways.Where(d => !d.Horizontal))
            {
                float bottom = Math.Min(door.To, zone.Floor.End.Y);
                for (float y = door.From + 1f; y < bottom; y += 11f)
                {
                    foreach ((float startX, float dx) in new[] { (door.X - 60f, 1.5f), (door.X + 60f, -1.5f) })
                    {
                        foreach (float dy in new[] { 0f, 0.6f, -0.6f })
                        {
                            Vector2 at = new(startX, y);
                            bool atGap = false;
                            for (int i = 0; i < 120; i++)
                            {
                                at = Move(zone, at, new Vector2(dx, dy));
                                bool inWall = Math.Abs(at.X - door.X) < WallSlice.HalfWidth && Math.Abs(at.Y - door.Y) > door.HalfWidth && at.Y >= door.From && at.Y <= door.To;
                                inWall.ShouldBeFalse($"seed {seed} {zone.Name} foot {at} entered the wall at {door.X}");
                                atGap |= Math.Abs(at.Y - door.Y) < door.HalfWidth + 2f;
                                // Past either end of the wall (a partition only spans its own row) nothing is left to cross.
                                if (!atGap && at.Y >= door.From && at.Y <= door.To)
                                {
                                    (Math.Sign(at.X - door.X) == Math.Sign(startX - door.X)).ShouldBeTrue($"seed {seed} {zone.Name} foot {at} crossed the wall at {door.X} away from the gap");
                                }
                            }

                            sweeps++;
                        }
                    }
                }
            }

            // Outer side walls: a foot pushed into either end stops clear of the drawn wall, which is SideWall thick.
            for (float y = zone.Floor.Position.Y; y < zone.Floor.End.Y; y += 18f)
            {
                Vector2 left = new(zone.Width / 2f, y);
                Vector2 right = left;
                for (int i = 0; i < 700; i++)
                {
                    left = Move(zone, left, new Vector2(-2f, 0.3f));
                    right = Move(zone, right, new Vector2(2f, -0.3f));
                }

                left.X.ShouldBeGreaterThanOrEqualTo(ZoneInfo.SideWall + ZoneInfo.FootInset, $"seed {seed} {zone.Name}");
                right.X.ShouldBeLessThanOrEqualTo(zone.Width - ZoneInfo.SideWall - ZoneInfo.FootInset, $"seed {seed} {zone.Name}");
                sweeps++;
            }
        }

        sweeps.ShouldBeGreaterThan(1000);
    }

    [Test]
    public void TheFloorKeepsAFootClearOfTheBackAndFrontWallsToo()
    {
        foreach ((int seed, ZoneInfo zone) in Floors().Take(30))
        {
            zone.Floor.Position.X.ShouldBe(ZoneInfo.SideWall + ZoneInfo.FootInset, $"seed {seed}");
            zone.Floor.End.X.ShouldBe(zone.Width - ZoneInfo.SideWall - ZoneInfo.FootInset, $"seed {seed}");
            zone.Floor.Position.Y.ShouldBeGreaterThan(ZoneInfo.FloorTop, $"seed {seed}");
            zone.Floor.End.Y.ShouldBeLessThanOrEqualTo(zone.Height - ZoneInfo.FrontWall - 2f, $"seed {seed}");
        }
    }

    [Test]
    public void EveryDoorwayGapStaysPassableForPeopleAndZombies()
    {
        int gaps = 0;
        foreach ((int seed, ZoneInfo zone) in Floors())
        {
            NavGrid grid = TestCities.Get(seed).Navigation(zone.Id);
            foreach (Doorway door in zone.Doorways)
            {
                string where = $"seed {seed} {zone.Name} door {door.DoorId}";
                (Vector2 from, Vector2 to) = door.Horizontal
                    ? (new Vector2(door.X, door.Y - 18f), new Vector2(door.X, door.Y + 24f))
                    : (new Vector2(door.X - ZoneInfo.PartitionHalf - 8f, door.Y), new Vector2(door.X + ZoneInfo.PartitionHalf + 8f, door.Y));
                zone.LineClear(from, to).ShouldBeTrue(where);
                grid.Region(from).ShouldBeGreaterThan(0, where);
                grid.Region(from).ShouldBe(grid.Region(to), where);
                List<Vector2>? route = grid.FindPath(from, to);
                route.ShouldNotBeNull(where);

                // The route goes through the gap, not around the wall: no waypoint strays far from the line through the gap.
                route.ShouldAllBe(p => door.Horizontal ? Math.Abs(p.X - door.X) <= door.HalfWidth : Math.Abs(p.Y - door.Y) <= door.HalfWidth, where);
                gaps++;
            }
        }

        gaps.ShouldBeGreaterThan(150);
    }
}
