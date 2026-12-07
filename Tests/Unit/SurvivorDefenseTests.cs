namespace Markwardt.ZombieSurvival;

public class SurvivorDefenseTests(Node testScene) : TestClass(testScene)
{
    private static float Threat(ZombieKind kind, float healthFactor = 1f)
    {
        ZombieStats stats = ZombieStats.For(kind);
        return SurvivorDefenseRules.ThreatOf(stats.Health * healthFactor, stats.Damage, stats.Cooldown);
    }

    private static SurvivorEncounter Meet(int id)
        => new()
        {
            Id = id,
            Zone = 0,
            Position = Vector2.Zero,
            Name = $"Person{id}",
            Trade = SurvivorTrade.Cook,
            Personality = "Quiet.",
            Look = new SurvivorLook(),
            Cost = [],
        };

    private static SurvivorRoster Roster()
    {
        CampaignState campaign = new(new Dictionary<SourceKind, int>(), id => Vector2.Zero);
        campaign.SetBase(0);
        return new SurvivorRoster(campaign);
    }

    [Test]
    public void ASurvivorIsInViewOnlyNearTheScreen()
    {
        SurvivorDefenseRules.Sees(0f, 0f).ShouldBeTrue();
        SurvivorDefenseRules.Sees(-SurvivorDefenseRules.ViewHalfWidth, SurvivorDefenseRules.ViewHalfHeight).ShouldBeTrue();
        SurvivorDefenseRules.Sees(SurvivorDefenseRules.ViewHalfWidth + 1f, 0f).ShouldBeFalse();
        SurvivorDefenseRules.Sees(0f, SurvivorDefenseRules.ViewHalfHeight + 1f).ShouldBeFalse();
    }

    [Test]
    public void ASurvivorStaysUndiscoveredUntilSeen()
    {
        SurvivorDiscovery state = new(false, 0f);

        SurvivorDefenseRules.Discover(state, false, 10f, 1f).Active.ShouldBeFalse();
        SurvivorDefenseRules.Discover(state, false, float.PositiveInfinity, 100f).Active.ShouldBeFalse();
        SurvivorDefenseRules.Discover(state, true, 10f, 0.1f).Active.ShouldBeTrue();
    }

    [Test]
    public void ADiscoveredSurvivorIsKeptWhileAPlayerIsNearAndLostAfterTheDelayFar()
    {
        SurvivorDiscovery state = new(true, 0f);
        float far = SurvivorDefenseRules.LoseDistance + 1f;

        state = SurvivorDefenseRules.Discover(state, false, SurvivorDefenseRules.LoseDistance, 60f);
        state.Active.ShouldBeTrue();
        state.LostSeconds.ShouldBe(0f);

        state = SurvivorDefenseRules.Discover(state, false, far, SurvivorDefenseRules.LoseSeconds - 1f);
        state.Active.ShouldBeTrue();
        state = SurvivorDefenseRules.Discover(state, false, far, 0.5f);
        state.Active.ShouldBeTrue();
        state = SurvivorDefenseRules.Discover(state, false, far, 1f);
        state.Active.ShouldBeFalse();
        state.LostSeconds.ShouldBe(0f);
    }

    [Test]
    public void ComingBackBeforeTheDelayEndsClearsTheCountdown()
    {
        float far = SurvivorDefenseRules.LoseDistance + 100f;
        SurvivorDiscovery state = SurvivorDefenseRules.Discover(new SurvivorDiscovery(true, 0f), false, far, SurvivorDefenseRules.LoseSeconds - 1f);

        state = SurvivorDefenseRules.Discover(state, false, SurvivorDefenseRules.LoseDistance - 1f, 0.1f);

        state.Active.ShouldBeTrue();
        state.LostSeconds.ShouldBe(0f);
    }

    [Test]
    public void ALostSurvivorIsDiscoveredAgainWhenSeen()
    {
        SurvivorDiscovery lost = SurvivorDefenseRules.Discover(new SurvivorDiscovery(true, 0f), false, float.PositiveInfinity, SurvivorDefenseRules.LoseSeconds);
        lost.Active.ShouldBeFalse();

        SurvivorDefenseRules.Discover(lost, true, 100f, 0.1f).Active.ShouldBeTrue();
    }

    [Test]
    public void NoThreatIsCalm()
        => SurvivorDefenseRules.Decide(0f, 3f, false, false).ShouldBe(SurvivorStance.Calm);

    [Test]
    public void ASurvivorFightsWhatTheyCanTakeAndRunsFromBigThreats()
    {
        float strength = SurvivorDefenseRules.Strength(SurvivorTrade.Cook);

        SurvivorDefenseRules.Decide(Threat(ZombieKind.Runner), strength, false, false).ShouldBe(SurvivorStance.Fight);
        SurvivorDefenseRules.Decide(Threat(ZombieKind.Runner) * 2f, strength, false, false).ShouldBe(SurvivorStance.Fight);
        SurvivorDefenseRules.Decide(Threat(ZombieKind.Runner) * 4f, strength, false, false).ShouldBe(SurvivorStance.Flee);
        SurvivorDefenseRules.Decide(Threat(ZombieKind.Brute), strength, false, false).ShouldBe(SurvivorStance.Flee);
        SurvivorDefenseRules.Decide(Threat(ZombieKind.Grinder), strength, false, false).ShouldBe(SurvivorStance.Flee);
    }

    [Test]
    public void AnEliteIsTooMuchEvenWhenItsKindIsWeak()
        => SurvivorDefenseRules.Decide(Threat(ZombieKind.Stalker, 3f), SurvivorDefenseRules.Strength(SurvivorTrade.Cook), false, false).ShouldBe(SurvivorStance.Flee);

    [Test]
    public void ASoldierIsBraverThanOthers()
    {
        SurvivorDefenseRules.Strength(SurvivorTrade.Soldier).ShouldBeGreaterThan(SurvivorDefenseRules.Strength(SurvivorTrade.Nurse));
        float threat = SurvivorDefenseRules.Strength(SurvivorTrade.Nurse) + 0.3f;

        SurvivorDefenseRules.Decide(threat, SurvivorDefenseRules.Strength(SurvivorTrade.Nurse), false, false).ShouldBe(SurvivorStance.Flee);
        SurvivorDefenseRules.Decide(threat, SurvivorDefenseRules.Strength(SurvivorTrade.Soldier), false, false).ShouldBe(SurvivorStance.Fight);
    }

    [Test]
    public void AFleeingSurvivorKeepsRunningUntilTheThreatDropsWellBelowTheirStrength()
    {
        float strength = 3f;

        SurvivorDefenseRules.Decide(strength * 0.9f, strength, true, false).ShouldBe(SurvivorStance.Flee);
        SurvivorDefenseRules.Decide(strength * 0.9f, strength, false, false).ShouldBe(SurvivorStance.Fight);
        SurvivorDefenseRules.Decide(strength * 0.5f, strength, true, false).ShouldBe(SurvivorStance.Fight);
    }

    [Test]
    public void ACorneredSurvivorFightsInsteadOfRunning()
        => SurvivorDefenseRules.Decide(Threat(ZombieKind.Brute), 3f, true, true).ShouldBe(SurvivorStance.Fight);

    [Test]
    public void ASurvivorIsHarderToKillThanAPartyMember()
    {
        SurvivorDefenseRules.MaxHealth.ShouldBeGreaterThan(PartyRules.MaxHealth * 2f);
        SurvivorDefenseRules.Reduce(10f).ShouldBe(6f, 0.001f);
        SurvivorDefenseRules.Reduce(0.5f).ShouldBe(1f);

        float bruteHit = ZombieStats.For(ZombieKind.Brute).Damage;
        int hitsToKill = (int)MathF.Ceiling(SurvivorDefenseRules.MaxHealth / SurvivorDefenseRules.Reduce(bruteHit));
        int partyHitsToDown = (int)MathF.Ceiling(PartyRules.MaxHealth / bruteHit);
        hitsToKill.ShouldBeGreaterThan(partyHitsToDown * 3);
    }

    [Test]
    public void ARegularSurvivorDiesAndASpecialistOnlyFalls()
    {
        SurvivorDefenseRules.Fall(1f, false).ShouldBe(SurvivorFall.Stands);
        SurvivorDefenseRules.Fall(0f, false).ShouldBe(SurvivorFall.Dead);
        SurvivorDefenseRules.Fall(-5f, false).ShouldBe(SurvivorFall.Dead);
        SurvivorDefenseRules.Fall(0f, true).ShouldBe(SurvivorFall.Down);
        SurvivorDefenseRules.Fall(10f, true).ShouldBe(SurvivorFall.Stands);
    }

    [Test]
    public void HealthComesBackSlowlyOnlyAfterAQuietSpell()
    {
        SurvivorDefenseRules.Regen(SurvivorDefenseRules.RegenDelay - 0.1f, 1f).ShouldBe(0f);
        SurvivorDefenseRules.Regen(SurvivorDefenseRules.RegenDelay, 1f).ShouldBe(SurvivorDefenseRules.RegenPerSecond);
        (SurvivorDefenseRules.RegenPerSecond * 60f).ShouldBeLessThan(SurvivorDefenseRules.MaxHealth);
    }

    [Test]
    public void TheirSwingsAreModest()
    {
        SurvivorDefenseRules.Damage(0f).ShouldBe(SurvivorDefenseRules.DamageMin);
        SurvivorDefenseRules.Damage(1f).ShouldBe(SurvivorDefenseRules.DamageMax);
        SurvivorDefenseRules.Damage(5f).ShouldBe(SurvivorDefenseRules.DamageMax);
        SurvivorDefenseRules.DamageMax.ShouldBeLessThanOrEqualTo(PartyRules.DamageMax);
    }

    [Test]
    public void NoiseGrowsWhenMovingAndMostWhenFighting()
    {
        SurvivorDefenseRules.Noise(false, false).ShouldBeLessThan(SurvivorDefenseRules.Noise(false, true));
        SurvivorDefenseRules.Noise(false, true).ShouldBeLessThan(SurvivorDefenseRules.Noise(true, false));
    }

    [Test]
    public void ADeadSurvivorIsGoneForGoodAndSurvivesSaving()
    {
        SurvivorRoster roster = Roster();

        roster.Lose(7).ShouldBeTrue();
        roster.Lose(7).ShouldBeFalse();
        roster.IsLost(7).ShouldBeTrue();
        roster.IsGone(7).ShouldBeTrue();
        roster.HasRecruited(7).ShouldBeFalse();
        roster.Add(Meet(7)).ShouldBeFalse();
        roster.Count.ShouldBe(0);

        SurvivorRoster loaded = Roster();
        loaded.Load(JsonSerializer.Deserialize<SurvivorData>(JsonSerializer.Serialize(roster.ToData()))!);
        loaded.IsLost(7).ShouldBeTrue();
        loaded.Add(Meet(7)).ShouldBeFalse();
        loaded.Add(Meet(8)).ShouldBeTrue();
        loaded.IsLost(8).ShouldBeFalse();
    }

    [Test]
    public void ARecruitedSurvivorCannotBeLost()
    {
        SurvivorRoster roster = Roster();
        roster.Add(Meet(3)).ShouldBeTrue();

        roster.Lose(3).ShouldBeFalse();

        roster.IsLost(3).ShouldBeFalse();
        roster.IsGone(3).ShouldBeTrue();
    }

    [Test]
    public void OldSavesWithoutTheLostListStillLoad()
    {
        SurvivorRoster roster = Roster();

        roster.Load(JsonSerializer.Deserialize<SurvivorData>("{\"Members\":[],\"Recruited\":[4]}")!);

        roster.HasRecruited(4).ShouldBeTrue();
        roster.IsLost(4).ShouldBeFalse();
    }
}
