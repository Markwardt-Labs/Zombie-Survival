namespace Markwardt.ZombieSurvival;

public class PartyTests(Node testScene) : TestClass(testScene)
{
    private static SurvivorEncounter Meet(int id, SurvivorTrade trade = SurvivorTrade.Scout)
        => new()
        {
            Id = id,
            Zone = 0,
            Position = Vector2.Zero,
            Name = $"Person{id}",
            Trade = trade,
            Personality = "Quiet.",
            Look = new SurvivorLook(),
            Cost = [],
        };

    private static SurvivorRoster MakeRoster(int people)
    {
        CampaignState campaign = new(new Dictionary<SourceKind, int> { [SourceKind.Food] = 1 }, id => new Vector2(100f * id, 0));
        campaign.SetBase(0);
        SurvivorRoster roster = new(campaign);
        for (int i = 1; i <= people; i++)
        {
            roster.Add(Meet(i, i == 1 ? SurvivorTrade.Soldier : SurvivorTrade.Scout)).ShouldBeTrue();
        }

        return roster;
    }

    [Test]
    public void BandsKeepMembersFortyToEightyPixelsBehind()
    {
        for (int slot = 0; slot < PartyRules.MaxMembers; slot++)
        {
            PartyRules.BandNear(slot).ShouldBeGreaterThanOrEqualTo(40f);
            PartyRules.BandFar(slot).ShouldBeLessThanOrEqualTo(80f);
            PartyRules.BandNear(slot).ShouldBeLessThan(PartyRules.BandFar(slot));
        }

        PartyRules.InBand(50f, 0).ShouldBeTrue();
        PartyRules.InBand(39f, 0).ShouldBeFalse();
        PartyRules.InBand(61f, 0).ShouldBeFalse();
        PartyRules.InBand(75f, 2).ShouldBeTrue();
        PartyRules.InBand(30f, 2).ShouldBeFalse();
    }

    [Test]
    public void FollowGoalTrailsOnTheSideTheMemberIsOn()
    {
        Vector2 leader = new(500f, 200f);
        Vector2 onLeft = PartyRules.FollowGoal(leader, new Vector2(300f, 200f), true, 0);
        Vector2 onRight = PartyRules.FollowGoal(leader, new Vector2(700f, 200f), true, 0);
        onLeft.X.ShouldBeLessThan(leader.X);
        onRight.X.ShouldBeGreaterThan(leader.X);
        Math.Abs(onLeft.X - leader.X).ShouldBe(50f);
        Math.Abs(onRight.X - leader.X).ShouldBe(50f);
    }

    [Test]
    public void LevelMembersFallBehindTheFacingOfTheLeader()
    {
        Vector2 leader = new(500f, 200f);
        PartyRules.FollowGoal(leader, leader, true, 1).X.ShouldBeLessThan(leader.X);
        PartyRules.FollowGoal(leader, leader, false, 1).X.ShouldBeGreaterThan(leader.X);
    }

    [Test]
    public void SlotsTrailFartherAndOnTheirOwnLanes()
    {
        Vector2 leader = new(500f, 200f);
        float[] distances = Enumerable.Range(0, 3).Select(s => Math.Abs(PartyRules.FollowGoal(leader, new Vector2(300f, 200f), true, s).X - leader.X)).ToArray();
        distances[0].ShouldBeLessThan(distances[1]);
        distances[1].ShouldBeLessThan(distances[2]);
        Enumerable.Range(0, 3).Select(PartyRules.Lane).Distinct().Count().ShouldBe(3);
    }

    [Test]
    public void MembersOnlyWalkWhenOutOfTheirBandOrLane()
    {
        Vector2 leader = new(500f, 200f);
        PartyRules.NeedsToMove(leader, new Vector2(450f, 190f), 0).ShouldBeFalse();
        PartyRules.NeedsToMove(leader, new Vector2(350f, 190f), 0).ShouldBeTrue();
        PartyRules.NeedsToMove(leader, new Vector2(490f, 190f), 0).ShouldBeTrue();
        PartyRules.NeedsToMove(leader, new Vector2(450f, 260f), 0).ShouldBeTrue();
    }

    [Test]
    public void CatchUpSpeedGrowsWithTheGap()
    {
        PartyRules.FollowSpeed(60f).ShouldBeGreaterThan(84f);
        PartyRules.FollowSpeed(200f).ShouldBeGreaterThan(PartyRules.FollowSpeed(60f));
        PartyRules.FollowSpeed(400f).ShouldBeGreaterThan(PartyRules.FollowSpeed(200f));
        PartyRules.FollowSpeed(900f).ShouldBeGreaterThan(PartyRules.FollowSpeed(400f));
    }

    [Test]
    public void WeaponsComeFromTheTrade()
    {
        PartyRules.WeaponFor(SurvivorTrade.Soldier).ShouldBe(WeaponStyle.Machete);
        PartyRules.WeaponFor(SurvivorTrade.Scout).ShouldBe(WeaponStyle.Pipe);
        PartyRules.WeaponFor(SurvivorTrade.Cook).ShouldBe(WeaponStyle.FryingPan);
        PartyRules.WeaponFor(SurvivorTrade.Nurse).ShouldBe(WeaponStyle.Knife);
        PartyRules.WeaponFor(SurvivorTrade.Mechanic).ShouldBe(WeaponStyle.Knife);
    }

    [Test]
    public void HitsDealEightToFourteen()
    {
        PartyRules.Damage(0f).ShouldBe(8f);
        PartyRules.Damage(1f).ShouldBe(14f);
        PartyRules.Damage(-3f).ShouldBe(8f);
        PartyRules.Damage(9f).ShouldBe(14f);
        PartyRules.Damage(0.5f).ShouldBe(11f);
    }

    [Test]
    public void ADownedMemberStandsAfterAMinuteWhenTheLeaderIsNear()
    {
        PartyRules.Downed(30f, true, true, 100f).ShouldBe(DownOutcome.Stay);
        PartyRules.Downed(59.9f, false, false, 9999f).ShouldBe(DownOutcome.Stay);
        PartyRules.Downed(60f, true, true, 100f).ShouldBe(DownOutcome.Stand);
        PartyRules.Downed(60f, true, true, PartyRules.AbandonDistance).ShouldBe(DownOutcome.Stand);
    }

    [Test]
    public void ADownedMemberLeavesWhenTheLeaderIsFarDeadOrElsewhere()
    {
        PartyRules.Downed(60f, true, true, 1501f).ShouldBe(DownOutcome.Leave);
        PartyRules.Downed(60f, false, true, 50f).ShouldBe(DownOutcome.Leave);
        PartyRules.Downed(60f, true, false, 50f).ShouldBe(DownOutcome.Leave);
        PartyRules.StandHealth.ShouldBeLessThan(PartyRules.MaxHealth);
        PartyRules.MaxHealth.ShouldBe(60f);
    }

    [Test]
    public void AMemberGivesUpOnAGoneLeaderOrOneDeadTooLong()
    {
        PartyRules.GivesUp(true, 0f).ShouldBeFalse();
        PartyRules.GivesUp(true, 19f).ShouldBeFalse();
        PartyRules.GivesUp(true, 21f).ShouldBeTrue();
        PartyRules.GivesUp(false, 0f).ShouldBeTrue();
    }

    [Test]
    public void EachGuardHalvesTheAmbushChanceDownToAFloor()
    {
        PartyRules.AmbushFactor(0f).ShouldBe(1f);
        PartyRules.AmbushFactor(1f).ShouldBe(0.5f);
        PartyRules.AmbushFactor(2f).ShouldBe(0.25f);
        PartyRules.AmbushFactor(10f).ShouldBe(PartyRules.AmbushFloor);
        PartyRules.GuardValue(SurvivorTrade.Soldier).ShouldBeGreaterThan(PartyRules.GuardValue(SurvivorTrade.Cook));
    }

    [Test]
    public void ThePartyRoleNeedsALeader()
    {
        SurvivorRoster roster = MakeRoster(1);
        roster.TrySetRole(1, SurvivorRole.Party).ShouldBeFalse();
        roster.TrySetRole(1, SurvivorRole.Party, -1, string.Empty).ShouldBeFalse();
        roster.TrySetRole(1, SurvivorRole.Party, -1, "Ann").ShouldBeTrue();
        roster.Find(1)!.Leader.ShouldBe("Ann");
        roster.Find(1)!.Role.ShouldBe(SurvivorRole.Party);
        roster.PartyOf("Ann").Select(m => m.Id).ShouldBe([1]);
        roster.PartyOf("Bob").ShouldBeEmpty();
    }

    [Test]
    public void ALeaderHoldsAtMostThreeButOthersHaveTheirOwn()
    {
        SurvivorRoster roster = MakeRoster(5);
        for (int id = 1; id <= 3; id++)
        {
            roster.TrySetRole(id, SurvivorRole.Party, -1, "Ann").ShouldBeTrue();
        }

        roster.TrySetRole(4, SurvivorRole.Party, -1, "Ann").ShouldBeFalse();
        roster.RoleBlocker(SurvivorRole.Party, roster.Find(4), "Ann").ShouldNotBeNull();
        roster.RoleBlocker(SurvivorRole.Party, roster.Find(4), "Bob").ShouldBeNull();
        roster.RoleBlocker(SurvivorRole.Party, roster.Find(1), "Ann").ShouldBeNull();
        roster.TrySetRole(4, SurvivorRole.Party, -1, "Bob").ShouldBeTrue();
        roster.PartyOf("Ann").Count().ShouldBe(3);
    }

    [Test]
    public void TheRoleCycleOffersPartyUntilTheLeaderIsFull()
    {
        SurvivorRoster roster = MakeRoster(4);
        roster.Find(1)!.Role = SurvivorRole.Outpost;
        roster.NextRole(roster.Find(1)!, "Ann").ShouldBe(SurvivorRole.Party);
        roster.NextRole(roster.Find(1)!).ShouldBe(SurvivorRole.Party);
        for (int id = 2; id <= 4; id++)
        {
            roster.TrySetRole(id, SurvivorRole.Party, -1, "Ann").ShouldBeTrue();
        }

        roster.NextRole(roster.Find(1)!, "Ann").ShouldBe(SurvivorRole.Idle);
        roster.NextRole(roster.Find(2)!, "Ann").ShouldBe(SurvivorRole.Idle);
    }

    [Test]
    public void LeavingThePartyClearsTheLeaderAndPartyMembersDoNotWork()
    {
        SurvivorRoster roster = MakeRoster(2);
        roster.TrySetRole(1, SurvivorRole.Guard).ShouldBeTrue();
        roster.GuardStrength.ShouldBe(2);
        roster.TrySetRole(1, SurvivorRole.Party, -1, "Ann").ShouldBeTrue();
        roster.GuardStrength.ShouldBe(0);
        roster.CraftSpeed.ShouldBe(0);
        roster.FarmYield.ShouldBe(0);
        roster.IsWorking(roster.Find(1)!).ShouldBeTrue();
        roster.TrySetRole(1, SurvivorRole.Idle).ShouldBeTrue();
        roster.Find(1)!.Leader.ShouldBe(string.Empty);
        roster.PartyOf("Ann").ShouldBeEmpty();
    }

    [Test]
    public void SpecialistsCannotJoinAParty()
    {
        CampaignState campaign = new(new Dictionary<SourceKind, int>(), id => new Vector2(100f * id, 0));
        SurvivorRoster roster = new(campaign);
        SurvivorEncounter specialist = Meet(900) with { Specialist = Specialist.Engineer };
        roster.Add(specialist).ShouldBeTrue();
        roster.TrySetRole(900, SurvivorRole.Party, -1, "Ann").ShouldBeFalse();
    }

    [Test]
    public void MembershipSurvivesSavingAndLoading()
    {
        SurvivorRoster roster = MakeRoster(3);
        roster.TrySetRole(1, SurvivorRole.Party, -1, "Ann").ShouldBeTrue();
        roster.TrySetRole(2, SurvivorRole.Party, -1, "Bob").ShouldBeTrue();
        string json = JsonSerializer.Serialize(roster.ToData());
        json.ShouldContain("\"Party\"");
        SurvivorData data = JsonSerializer.Deserialize<SurvivorData>(json)!;
        SurvivorRoster loaded = MakeRoster(0);
        loaded.Load(data);
        loaded.Find(1)!.Role.ShouldBe(SurvivorRole.Party);
        loaded.Find(1)!.Leader.ShouldBe("Ann");
        loaded.Find(2)!.Leader.ShouldBe("Bob");
        loaded.Find(3)!.Role.ShouldBe(SurvivorRole.Idle);
        loaded.Find(3)!.Leader.ShouldBe(string.Empty);
        loaded.PartyOf("Ann").Count().ShouldBe(1);
    }

    [Test]
    public void OldSavesWithoutALeaderStillLoad()
    {
        SurvivorData data = JsonSerializer.Deserialize<SurvivorData>("{\"Members\":[{\"Id\":4,\"Name\":\"Old\",\"Role\":\"Guard\"}],\"Recruited\":[4]}")!;
        SurvivorRoster loaded = MakeRoster(0);
        loaded.Load(data);
        loaded.Find(4)!.Leader.ShouldBe(string.Empty);
        loaded.Find(4)!.Role.ShouldBe(SurvivorRole.Guard);
    }

    [Test]
    public void HandcarsAndBoatsNeedTheirTunnelAndProject()
    {
        TransportRules.Ride(ZoneKind.Tunnel, AccessType.Subway, true, false).ShouldBe(RideKind.Handcar);
        TransportRules.Ride(ZoneKind.Tunnel, AccessType.Subway, false, true).ShouldBe(RideKind.None);
        TransportRules.Ride(ZoneKind.Tunnel, AccessType.LargeSewer, false, true).ShouldBe(RideKind.Boat);
        TransportRules.Ride(ZoneKind.Tunnel, AccessType.LargeSewer, true, false).ShouldBe(RideKind.None);
        TransportRules.Ride(ZoneKind.Tunnel, AccessType.Sewer, true, true).ShouldBe(RideKind.None);
        TransportRules.Ride(ZoneKind.Tunnel, AccessType.Catacomb, true, true).ShouldBe(RideKind.None);
        TransportRules.Ride(ZoneKind.Street, AccessType.Subway, true, true).ShouldBe(RideKind.None);
        TransportRules.Ride(ZoneKind.Room, AccessType.Street, true, true).ShouldBe(RideKind.None);
    }

    [Test]
    public void RidesAreFasterThanWalking()
    {
        TransportRules.Factor(RideKind.None).ShouldBe(1f);
        TransportRules.Factor(RideKind.Handcar).ShouldBe(1.6f);
        TransportRules.Factor(RideKind.Boat).ShouldBe(1.8f);
    }

    [Test]
    public void TheRealCityGivesHandcarsDowntownAndBoatsInTheLargeSewer()
    {
        CityMap city = CityMap.Generate(12345);
        ZoneInfo subway = city.Zones[city.TunnelInto(District.Downtown)];
        ZoneInfo large = city.Zones[city.TunnelInto(District.Waterfront)];
        ZoneInfo sewer = city.Zones[city.TunnelInto(District.Military)];
        TransportRules.Ride(subway.Kind, subway.Access, true, true).ShouldBe(RideKind.Handcar);
        TransportRules.Ride(large.Kind, large.Access, true, true).ShouldBe(RideKind.Boat);
        TransportRules.Ride(sewer.Kind, sewer.Access, true, true).ShouldBe(RideKind.None);
        foreach (ZoneInfo street in city.Zones.Where(z => z.Kind == ZoneKind.Street))
        {
            TransportRules.Ride(street.Kind, street.Access, true, true).ShouldBe(RideKind.None);
        }
    }

    [Test]
    public void RidePaintingGivesTwoDistinctSprites()
    {
        ImageTexture handcar = TransportArt.Of(RideKind.Handcar);
        ImageTexture boat = TransportArt.Of(RideKind.Boat);
        handcar.GetWidth().ShouldBeGreaterThan(30);
        boat.GetWidth().ShouldBeGreaterThan(30);
        handcar.ShouldNotBeSameAs(boat);
        TransportArt.Of(RideKind.Handcar).ShouldBeSameAs(handcar);
    }
}
