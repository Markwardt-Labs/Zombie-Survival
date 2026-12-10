namespace Markwardt.ZombieSurvival;

public class NpcFightTests(Node testScene) : TestClass(testScene)
{
    private sealed class FakeThreat : IThreatSource
    {
        public Vector2 Position { get; set; }

        public float Threat { get; set; } = 1f;

        public bool Present { get; set; } = true;
    }

    private sealed class FakeWorld : INpcWorld
    {
        public List<IThreatSource> Zombies { get; } = [];

        public float Allies { get; set; }

        public int Strikes { get; private set; }

        public IReadOnlyList<IThreatSource> Threats(int zone)
            => Zombies;

        public float AllyPower(int zone, Vector2 at, int exceptKey)
            => Allies;

        public bool CanMove(int zone, Vector2 from, Vector2 to)
            => to.X > -1000f && to.X < 1000f && (to.Y >= FireDepth || from.Y < FireDepth);

        /// <summary>Gets or sets how far down the burning ground reaches from the top, zero for none.</summary>
        public float FireDepth { get; set; }

        public Vector2? FireEscape(int zone, Vector2 position)
            => position.Y < FireDepth ? new Vector2(position.X, FireDepth + 1f) : null;

        public void Strike(NpcBody body)
            => Strikes++;

        public void Sound(string name, Vector2 position, int zone)
        {
        }
    }

    private static NpcBody Person(FakeWorld world, NpcKind kind = NpcKind.Stranger, bool helpless = false, bool downs = false, SurvivorTrade? trade = null)
        => new(world, new NpcSpec(NpcKeys.Of(kind, 7), kind, 0, Vector2.Zero, NpcRules.ProfileOf(kind, trade), kind == NpcKind.Crew ? 7 : -1, helpless, downs));

    private static void Run(NpcBody body, float seconds)
    {
        for (float t = 0f; t < seconds; t += 0.05f)
        {
            body.Tick(0.05f);
        }
    }

    private static List<TargetCandidate> Row(params (int Key, float Distance)[] humans)
        => humans.Select(h => new TargetCandidate(h.Key, h.Distance, false, 0)).ToList();

    [Test]
    public void APersonStepsOutOfBurningFuelBeforeAnythingElse()
    {
        FakeWorld world = new() { FireDepth = 20f };
        NpcBody person = Person(world);
        float whole = person.HealthFraction;

        person.Scorch(6f).ShouldBeFalse();
        Run(person, 2f);

        person.HealthFraction.ShouldBeLessThan(whole);
        person.Position.Y.ShouldBeGreaterThanOrEqualTo(world.FireDepth, "out of the fire and not walking back in");
        person.Engaged.ShouldBeTrue();
    }

    [Test]
    public void FireKillsAPersonAndOnlyDownsASpecialist()
    {
        NpcBody stranger = Person(new FakeWorld());
        NpcBody specialist = Person(new FakeWorld(), NpcKind.Crew, downs: true);

        stranger.Scorch(1000f).ShouldBeTrue();
        stranger.Dead.ShouldBeTrue();
        specialist.Scorch(1000f).ShouldBeFalse();
        specialist.Down.ShouldBeTrue();
    }

    [Test]
    public void ASurvivorIsWorthAboutWhatTheOldStrengthWas()
    {
        NpcProfile survivor = NpcRules.ProfileOf(NpcKind.Crew, SurvivorTrade.Cook);

        NpcRules.Limit(survivor.Power, 0f).ShouldBe(SurvivorDefenseRules.Strength(SurvivorTrade.Cook), 0.15f);
        NpcRules.ProfileOf(NpcKind.Stranger).Power.ShouldBeLessThan(survivor.Power);
        NpcRules.ProfileOf(NpcKind.Crew, SurvivorTrade.Soldier).Power.ShouldBeGreaterThan(survivor.Power);
    }

    [Test]
    public void APersonFightsUpToThirtyPercentMoreThanTheirPowerAndRunsAbove()
    {
        float power = 2f;
        float limit = power * NpcRules.FleeFactor;

        NpcRules.Decide(0f, power, 0f, false, false).ShouldBe(SurvivorStance.Calm);
        NpcRules.Decide(limit, power, 0f, false, false).ShouldBe(SurvivorStance.Fight);
        NpcRules.Decide(limit + 0.01f, power, 0f, false, false).ShouldBe(SurvivorStance.Flee);
    }

    [Test]
    public void FriendsRaiseTheLimitAndARunnerOnlyStopsWellBelowIt()
    {
        float power = 2f;
        float threat = 3.5f;

        NpcRules.Decide(threat, power, 0f, false, false).ShouldBe(SurvivorStance.Flee);
        NpcRules.Decide(threat, power, 1f, false, false).ShouldBe(SurvivorStance.Fight);
        float limit = NpcRules.Limit(power, 0f);
        NpcRules.Decide(limit * 0.9f, power, 0f, true, false).ShouldBe(SurvivorStance.Flee);
        NpcRules.Decide(limit * SurvivorDefenseRules.CalmShare * 0.99f, power, 0f, true, false).ShouldBe(SurvivorStance.Fight);
        NpcRules.Decide(100f, power, 0f, true, true).ShouldBe(SurvivorStance.Fight);
    }

    [Test]
    public void OneFirstSeenLongDownLiesThereAndOneJustStruckFalls()
    {
        SurvivorDefenseRules.LiesAlready(true, 12f).ShouldBeTrue();
        SurvivorDefenseRules.LiesAlready(true, 0f).ShouldBeFalse();
        SurvivorDefenseRules.LiesAlready(false, 12f).ShouldBeFalse();
    }

    [Test]
    public void ARunnerDoesNotTurnAboutAgainStraightAway()
    {
        SurvivorDefenseRules.FleeHeading(0f, 0f, 100f, 200f, true).ShouldBe(-1f);
        SurvivorDefenseRules.FleeHeading(0f, 0f, 100f, 101f, true).ShouldBe(1f);
        SurvivorDefenseRules.FleeHeading(-1f, 0.2f, 100f, 40f, false).ShouldBe(-1f);
        SurvivorDefenseRules.FleeHeading(-1f, SurvivorDefenseRules.FleeTurnSeconds, 100f, 40f, false).ShouldBe(1f);
        SurvivorDefenseRules.FleeHeading(-1f, 5f, 100f, 101f, true).ShouldBe(-1f);
    }

    [Test]
    public void ThreatAndFriendsCountLessTheFartherTheyAre()
    {
        NpcRules.ThreatWeight(0f).ShouldBe(1f);
        NpcRules.ThreatWeight(NpcRules.ThreatNear).ShouldBe(1f);
        NpcRules.ThreatWeight(NpcRules.ThreatFar).ShouldBe(NpcRules.ThreatEdge);
        NpcRules.ThreatWeight(190f).ShouldBeLessThan(NpcRules.ThreatWeight(150f));
        NpcRules.AllyWeight(50f).ShouldBe(1f);
        NpcRules.AllyWeight(NpcRules.AllyRadius).ShouldBe(0f);
        NpcRules.AllyWeight(150f).ShouldBeInRange(0.01f, 0.99f);
    }

    [Test]
    public void KeysRoundTripAndNeverMeetAcrossKinds()
    {
        int key = NpcKeys.Of(NpcKind.Trader, 4321);

        NpcKeys.KindOf(key).ShouldBe(NpcKind.Trader);
        NpcKeys.IdOf(key).ShouldBe(4321);
        NpcKeys.Of(NpcKind.Crew, 5).ShouldNotBe(NpcKeys.Of(NpcKind.Stranger, 5));
        NpcKeys.OfEncounter(3, 2, 1).ShouldNotBe(NpcKeys.OfEncounter(3, 2, 0));
        NpcKeys.OfEncounter(3, 2, 1).ShouldNotBe(NpcKeys.OfEncounter(3, 3, 1));
        NpcKeys.OfPlayer(2).ShouldNotBe(NpcKeys.OfParty(2));
        NpcKeys.OfParty(2).ShouldNotBe(NpcKeys.OfSurvivor(2));
    }

    [Test]
    public void EveryPersonOfEveryEncounterInACityHasItsOwnKey()
    {
        CityMap city = TestCities.Get(15);
        HashSet<string> keys = [];
        List<int> all = [];
        foreach (EncounterPlan plan in EncounterPlanner.Plan(city))
        {
            EncounterState state = new(plan, keys);
            IReadOnlyList<EncounterFigure> people = EncounterRegistry.Of(plan.Kind).Draw(plan, state).Figures;
            people.Count.ShouldBeLessThanOrEqualTo(4);
            for (int i = 0; i < people.Count; i++)
            {
                all.Add(NpcKeys.OfEncounter(plan.Zone, plan.Index, i));
            }
        }

        all.Count.ShouldBeGreaterThan(0);
        all.Distinct().Count().ShouldBe(all.Count);
    }

    [Test]
    public void NothingToPickGivesNobodyAndOneCandidateIsPicked()
    {
        NpcTargeting.Pick(1, NpcTargeting.None, []).ShouldBe(NpcTargeting.None);
        NpcTargeting.Pick(1, NpcTargeting.None, Row((5, 300f))).ShouldBe(5);
    }

    [Test]
    public void ThePickIsTheSameEveryTimeForTheSameZombie()
    {
        List<TargetCandidate> row = Row((1, 100f), (2, 110f), (3, 120f), (4, 130f));

        for (int zombie = 1; zombie <= 20; zombie++)
        {
            NpcTargeting.Pick(zombie, NpcTargeting.None, row).ShouldBe(NpcTargeting.Pick(zombie, NpcTargeting.None, row));
        }
    }

    [Test]
    public void APackOfEightSplitsOverAPlayerAndThreePeopleWhenTheyKeepCount()
    {
        List<int> keys = [NpcKeys.OfPlayer(1), NpcKeys.Of(NpcKind.Crew, 1), NpcKeys.Of(NpcKind.Stranger, 2), NpcKeys.OfSurvivor(3)];
        Dictionary<int, int> hunters = keys.ToDictionary(k => k, _ => 0);
        for (int zombie = 1; zombie <= 8; zombie++)
        {
            List<TargetCandidate> row = keys.Select((k, i) => new TargetCandidate(k, 100f + (i * 12f), false, hunters[k])).ToList();
            hunters[NpcTargeting.Pick(zombie * 17, NpcTargeting.None, row)]++;
        }

        hunters.Values.Max().ShouldBeLessThanOrEqualTo(4);
        hunters.Values.Count(h => h > 0).ShouldBe(4);
        hunters.Values.Min().ShouldBeGreaterThanOrEqualTo(1);
    }

    [Test]
    public void ZombiesThatCountNobodyStillPreferDifferentPeople()
    {
        List<TargetCandidate> row = Row((1, 100f), (2, 105f), (3, 110f), (4, 115f));

        List<int> picks = Enumerable.Range(1, 40).Select(z => NpcTargeting.Pick(z, NpcTargeting.None, row)).ToList();

        picks.Distinct().Count().ShouldBe(4);
        picks.GroupBy(p => p).Max(g => g.Count()).ShouldBeLessThan(25);
    }

    [Test]
    public void AZombieKeepsItsChoiceWhileItStaysAmongTheNearest()
    {
        List<TargetCandidate> row = Row((1, 100f), (2, 105f), (3, 110f));

        for (int zombie = 1; zombie <= 12; zombie++)
        {
            int first = NpcTargeting.Pick(zombie, NpcTargeting.None, row);
            NpcTargeting.Pick(zombie, first, row).ShouldBe(first);
        }

        int far = NpcTargeting.Pick(3, 3, Row((1, 100f), (3, 100f + NpcTargeting.WindowDistance + 5f)));
        far.ShouldBe(1);
    }

    [Test]
    public void ANearHumanBeatsOnesBeyondTheWindow()
    {
        List<TargetCandidate> row = Row((1, 60f), (2, 60f + NpcTargeting.WindowDistance + 1f), (3, 400f));

        for (int zombie = 1; zombie <= 20; zombie++)
        {
            NpcTargeting.Pick(zombie, NpcTargeting.None, row).ShouldBe(1);
        }
    }

    [Test]
    public void AHumanInReachIsHitBeforeAnyOtherAndAPlayerWinsATie()
    {
        List<TargetCandidate> row =
        [
            new TargetCandidate(10, 20f, false, 0),
            new TargetCandidate(11, 30f, true, 0),
            new TargetCandidate(NpcKeys.OfPlayer(1), 30f, true, 0),
        ];

        NpcTargeting.Pick(4, NpcTargeting.None, row).ShouldBe(11);
        NpcTargeting.Pick(4, NpcKeys.OfPlayer(1), row).ShouldBe(NpcKeys.OfPlayer(1));
        NpcTargeting.Pick(4, 10, row).ShouldBe(11);
    }

    [Test]
    public void SomeZombiesOfAHordePassThePlayersByButNotMost()
    {
        List<int> zombies = [.. Enumerable.Range(1, 3000)];
        float share = zombies.Count(NpcTargeting.PassesPlayersBy) / (float)zombies.Count;
        share.ShouldBeInRange(0.28f, 0.39f);
        // A horde of a few dozen has some of both.
        foreach (int first in new[] { 1, 40, 500, 1234 })
        {
            Enumerable.Range(first, 24).Count(NpcTargeting.PassesPlayersBy).ShouldBeInRange(1, 16);
        }
    }

    [Test]
    public void EveryFigureThatCanLeaveItsPostSaysWhereItIs()
    {
        // The talk key and the words of a person have to go with them when their body drives the figure away from its node.
        List<Type> linked = [.. typeof(NpcLink).Assembly.GetTypes().Where(t => t.GetFields(System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Any(f => f.FieldType == typeof(NpcLink)))];
        linked.Count.ShouldBeGreaterThanOrEqualTo(5);
        foreach (Type type in linked)
        {
            typeof(IPostedFigure).IsAssignableFrom(type).ShouldBeTrue(type.Name);
        }
    }

    [Test]
    public void RetargetingHappensEveryHalfSecondToSecond()
    {
        for (int zombie = 0; zombie < 50; zombie++)
        {
            float delay = NpcTargeting.RetargetDelay(zombie, zombie);
            delay.ShouldBeInRange(NpcTargeting.RetargetMin, NpcTargeting.RetargetMax);
        }
    }

    [Test]
    public void ACivilianFightsASingleWalkerAndSurvivesIt()
    {
        FakeWorld world = new();
        world.Zombies.Add(new FakeThreat { Position = new Vector2(60f, 0f), Threat = 1f });
        NpcBody person = Person(world);

        Run(person, 3f);

        person.Stance.ShouldBe(SurvivorStance.Fight);
        person.Engaged.ShouldBeTrue();
        person.Dead.ShouldBeFalse();
    }

    [Test]
    public void AZombieAtTheDoorSwingsBackWhenInReach()
    {
        FakeWorld world = new();
        world.Zombies.Add(new FakeThreat { Position = new Vector2(20f, 0f), Threat = 1f });
        NpcBody person = Person(world);

        Run(person, 2f);

        world.Strikes.ShouldBeGreaterThan(0);
    }

    [Test]
    public void ABigThreatMakesAPersonRunAwayAndTheyLeaveTheirPost()
    {
        FakeWorld world = new();
        world.Zombies.Add(new FakeThreat { Position = new Vector2(80f, 0f), Threat = 6f });
        NpcBody person = Person(world);

        Run(person, 2f);

        person.Stance.ShouldBe(SurvivorStance.Flee);
        person.Position.X.ShouldBeLessThan(-50f);
        person.Clip.ShouldBe(AnimClip.Walk);
        person.FacingRight.ShouldBeFalse();
    }

    [Test]
    public void APersonWithFriendsCloseByStandsAgainstWhatWouldHaveMadeThemRun()
    {
        FakeWorld world = new() { Allies = 2.3f };
        world.Zombies.Add(new FakeThreat { Position = new Vector2(80f, 0f), Threat = 4.2f });
        NpcBody person = Person(world);

        Run(person, 1f);

        person.Stance.ShouldBe(SurvivorStance.Fight);
    }

    [Test]
    public void ACorneredPersonFightsAndARunnerWalksBackWhenTheThreatIsGone()
    {
        FakeWorld world = new();
        FakeThreat threat = new() { Position = new Vector2(-980f, 0f), Threat = 8f };
        world.Zombies.Add(threat);
        NpcBody cornered = new(world, new NpcSpec(NpcKeys.Of(NpcKind.Stranger, 9), NpcKind.Stranger, 0, new Vector2(990f, 0f), NpcRules.ProfileOf(NpcKind.Stranger)));
        Run(cornered, 0.8f);
        cornered.Position.X.ShouldBeGreaterThan(985f);

        world.Zombies.Clear();
        NpcBody runner = Person(world);
        world.Zombies.Add(new FakeThreat { Position = new Vector2(60f, 0f), Threat = 8f });
        Run(runner, 2f);
        float away = runner.Position.X;
        world.Zombies.Clear();
        Run(runner, 12f);

        away.ShouldBeLessThan(-50f);
        runner.Position.DistanceTo(Vector2.Zero).ShouldBeLessThan(1f);
        runner.Engaged.ShouldBeFalse();
    }

    [Test]
    public void ACalmPersonAtTheirPostStaysUnengagedSoTheirFigureIdles()
    {
        FakeWorld world = new();
        NpcBody person = Person(world);

        Run(person, 2f);

        person.Engaged.ShouldBeFalse();
        person.Stance.ShouldBe(SurvivorStance.Calm);
    }

    [Test]
    public void ABlowIsSoftenedAndAProtectedPersonIgnoresTheNext()
    {
        NpcBody person = Person(new FakeWorld());
        float full = person.Health;

        person.Hurt(10f, 1f).ShouldBeFalse();
        person.Health.ShouldBe(full - (10f * person.Spec.Profile.DamageTaken), 0.01f);
        person.Hurt(10f, 1f).ShouldBeFalse();
        person.Health.ShouldBe(full - (10f * person.Spec.Profile.DamageTaken), 0.01f);
        person.Engaged.ShouldBeTrue();
    }

    [Test]
    public void EveryKindOfPersonCanBeKilledAndStaysDead()
    {
        foreach (NpcKind kind in new[] { NpcKind.Resident, NpcKind.Trader, NpcKind.Stranger, NpcKind.Encounter, NpcKind.Crew })
        {
            FakeWorld world = new();
            NpcBody person = Person(world, kind);

            bool killed = false;
            for (int i = 0; i < 40 && !killed; i++)
            {
                killed = person.Hurt(40f, -1f);
                person.Tick(1f);
            }

            killed.ShouldBeTrue(kind.ToString());
            person.Dead.ShouldBeTrue();
            person.Targetable.ShouldBeFalse();
            person.Clip.ShouldBe(AnimClip.Die);
            person.Hurt(40f, 1f).ShouldBeFalse();
            person.Reset();
            person.Dead.ShouldBeTrue();
        }
    }

    [Test]
    public void AnInjuredPersonOnTheGroundNeverRunsOrFights()
    {
        FakeWorld world = new();
        world.Zombies.Add(new FakeThreat { Position = new Vector2(50f, 0f), Threat = 8f });
        NpcBody person = Person(world, NpcKind.Encounter, true);

        Run(person, 2f);

        person.Position.ShouldBe(Vector2.Zero);
        person.Stance.ShouldBe(SurvivorStance.Calm);
        person.Hurt(500f, 1f).ShouldBeTrue();
    }

    [Test]
    public void ASpecialistIsKnockedDownNotKilledAndGetsUpWithHalfHealth()
    {
        NpcBody specialist = Person(new FakeWorld(), NpcKind.Crew, false, true, SurvivorTrade.Mechanic);

        specialist.Hurt(900f, 1f).ShouldBeFalse();

        specialist.Down.ShouldBeTrue();
        specialist.Dead.ShouldBeFalse();
        specialist.Targetable.ShouldBeFalse();
        Run(specialist, SurvivorDefenseRules.DownSeconds + 0.5f);
        specialist.Down.ShouldBeFalse();
        specialist.Targetable.ShouldBeTrue();
        specialist.HealthFraction.ShouldBeGreaterThanOrEqualTo(SurvivorDefenseRules.RiseShare);
    }

    [Test]
    public void ACalmPersonHealsAfterTheDelay()
    {
        NpcBody person = Person(new FakeWorld());
        person.Hurt(40f, 1f);
        float hurt = person.Health;

        Run(person, SurvivorDefenseRules.RegenDelay + 5f);

        person.Health.ShouldBeGreaterThan(hurt);
    }

    [Test]
    public void ARecruitWhoDiesLeavesTheRosterAndIsRecordedInTheSave()
    {
        (SurvivorRoster roster, _) = Roster();
        roster.Add(Meet(21, SurvivorTrade.Mechanic));
        roster.TrySetRole(21, SurvivorRole.Guard);
        int key = NpcKeys.Of(NpcKind.Crew, 21);

        roster.Fall(key).ShouldBeTrue();
        roster.Remove(21).ShouldBeTrue();
        roster.Fall(key).ShouldBeFalse();

        roster.Find(21).ShouldBeNull();
        roster.GuardStrength.ShouldBe(0);
        roster.HasFallen(key).ShouldBeTrue();
        roster.IsGone(21).ShouldBeTrue();
        roster.FallenCount.ShouldBe(1);
    }

    [Test]
    public void ADeadRecruitAtAnOutpostFreesTheOutpostForAnother()
    {
        (SurvivorRoster roster, CampaignState campaign) = Roster();
        campaign.AddOutpost(1);
        roster.Add(Meet(22, SurvivorTrade.Scout));
        roster.TrySetRole(22, SurvivorRole.Outpost, 1).ShouldBeTrue();
        roster.IsManned(1).ShouldBeTrue();

        roster.Fall(NpcKeys.Of(NpcKind.Crew, 22));
        roster.Remove(22);

        roster.IsManned(1).ShouldBeFalse();
        roster.FreeOutposts(null).ShouldContain(1);
    }

    [Test]
    public void TheDeadOfEveryKindSurviveASaveAndAnOldSaveLoadsWithNone()
    {
        (SurvivorRoster roster, _) = Roster();
        int[] keys = [NpcKeys.Of(NpcKind.Resident, 3), NpcKeys.Of(NpcKind.Trader, 12), NpcKeys.Of(NpcKind.Stranger, 3004), NpcKeys.OfEncounter(5, 1, 0), NpcKeys.Of(NpcKind.Crew, 40)];
        foreach (int key in keys)
        {
            roster.Fall(key);
        }

        string json = JsonSerializer.Serialize(new SaveData { Survivors = roster.ToData() });
        SaveData loaded = JsonSerializer.Deserialize<SaveData>(json)!;
        (SurvivorRoster again, _) = Roster();
        again.Load(loaded.Survivors);

        keys.ShouldAllBe(k => again.HasFallen(k));
        again.FallenCount.ShouldBe(keys.Length);
        again.ToData().Fallen.ShouldBe(keys.Order().ToList());

        (SurvivorRoster old, _) = Roster();
        old.Load(JsonSerializer.Deserialize<SurvivorData>("{\"Members\":[],\"Recruited\":[1],\"Lost\":[2]}")!);
        old.FallenCount.ShouldBe(0);
        old.IsLost(2).ShouldBeTrue();
    }

    [Test]
    public void AReloadedRosterKeepsDeadWaitingSurvivorsAndNewDeadSeparate()
    {
        (SurvivorRoster roster, _) = Roster();
        roster.Lose(8).ShouldBeTrue();
        roster.Fall(NpcKeys.Of(NpcKind.Stranger, 3000));

        SurvivorData data = JsonSerializer.Deserialize<SurvivorData>(JsonSerializer.Serialize(roster.ToData()))!;

        data.Lost.ShouldBe([8]);
        data.Fallen.ShouldBe([NpcKeys.Of(NpcKind.Stranger, 3000)]);
    }

    private static (SurvivorRoster Roster, CampaignState Campaign) Roster()
    {
        CampaignState campaign = new(new Dictionary<SourceKind, int>(), id => Vector2.Zero);
        campaign.SetBase(0);
        return (new SurvivorRoster(campaign), campaign);
    }

    private static SurvivorEncounter Meet(int id, SurvivorTrade trade)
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
}
