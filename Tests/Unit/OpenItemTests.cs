namespace Markwardt.ZombieSurvival;

public class OpenItemTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void LaterGroupsPutMoreGrowthsOnTheDead()
    {
        CampaignHideRules.Stage(1).ShouldBe(0);
        CampaignHideRules.Stage(2).ShouldBe(1);
        CampaignHideRules.Stage(99).ShouldBe(CampaignHideRules.MostGrowths);
        for (int stage = 1; stage <= CampaignHideRules.MostGrowths; stage++)
        {
            CampaignHideRules.Marks(41, stage).Count.ShouldBe(stage);
            CampaignHideRules.Marks(41, stage).Take(stage - 1).ShouldBe(CampaignHideRules.Marks(41, stage - 1));
        }

        for (int variant = 0; variant < HideGrowthArt.Variants; variant++)
        {
            HideGrowthArt.Paint(variant).Width.ShouldBeGreaterThan(4);
        }

        ActorSprite sprite = new();
        TestScene.AddChild(sprite);
        sprite.SetFrames(ArtLibrary.Zombie(ZombieKind.Walker, 0));
        sprite.SetHardening(CampaignHideRules.Stage(4), 41);
        sprite.Hardening.ShouldBe(3);
        sprite.Free();
    }

    [Test]
    public void EveryCrewDoesSomethingWhenItsLeaderFalls()
    {
        HostileGangs.OnLeaderLost(HostileGang.Burners, true).ShouldBe(LeaderLoss.Rage);
        HostileGangs.OnLeaderLost(HostileGang.Convicts, false).ShouldBe(LeaderLoss.Rage);
        HostileGangs.OnLeaderLost(HostileGang.Toll, true).ShouldBe(LeaderLoss.Falter);
        HostileGangs.OnLeaderLost(HostileGang.Wardens, true).ShouldBe(LeaderLoss.Falter);
        HostileGangs.OnLeaderLost(HostileGang.None, true).ShouldBe(LeaderLoss.Falter);
        HostileGangs.OnLeaderLost(HostileGang.None, false).ShouldBe(LeaderLoss.Flee);
        HostileGangs.OnLeaderLost(HostileGang.Poachers, false).ShouldBe(LeaderLoss.Flee);
        HostileGangs.PaceFactor(HostileMood.Raging).ShouldBeGreaterThan(1f);
        HostileGangs.PaceFactor(HostileMood.Faltering).ShouldBeLessThan(1f);
        HostileGangs.CooldownFactor(HostileMood.Steady).ShouldBe(1f);
        FigureTellRules.Posture(FigureTell.Enraged).Tint.ShouldNotBe(Colors.White);
    }

    [Test]
    public void BodiesThatFallOnOneSpotLieBesideEachOther()
    {
        ZoneInfo zone = new() { Id = 0, Kind = ZoneKind.Room, Width = 400, Height = 300, Floor = ZoneInfo.RoomFloor(400, 200) };
        Vector2 feet = zone.Floor.GetCenter();
        LyingRules.Spread(zone, feet, -24f, 8f, []).ShouldBe(Vector2.Zero);
        List<Rect2> down = [LyingRules.Resting(feet, -24f, 8f)];
        for (int i = 0; i < 3; i++)
        {
            Vector2 shift = LyingRules.Spread(zone, feet, -24f, 8f, down);
            shift.ShouldNotBe(Vector2.Zero);
            Rect2 spot = LyingRules.Resting(feet + shift, -24f, 8f);
            LyingRules.Piled(spot, down).ShouldBeLessThan(spot.Area / 2f);
            Math.Abs(shift.X).ShouldBeLessThanOrEqualTo(LyingRules.MostShift);
            down.Add(spot);
        }
    }

    [Test]
    public void AWideWindowIsCountedForTheDaysHappenings()
    {
        // Just past the standard view of a player in the middle of a street, but on the screen of a wide window.
        DailyPlanner.InSight(1640f, 1200f, 2400f, 640f).ShouldBeFalse();
        DailyPlanner.InSight(1640f, 1200f, 2400f, 860f).ShouldBeTrue();
        CameraRules.WidthShown(0f).ShouldBe(CameraRules.ViewSize.X);
        CameraRules.WidthShown(99999f).ShouldBe(CameraRules.WidestView);

        using MemoryStream stream = new();
        using BinaryWriter writer = new(stream);
        new PlayerWire(2, 0, Vector2.Zero, true, AnimClip.Idle, 0, WeaponStyle.None, 0, 50f, 0, 0u, 0u, 853).Write(writer);
        stream.Position = 0;
        using BinaryReader reader = new(stream);
        PlayerWire.Read(reader).View.ShouldBe((ushort)853);
    }

    [Test]
    public void AGuardsRifleIsPaintedBeforeTheNewCoatShows()
    {
        SurvivorLook look = SurvivorLook.Decode(string.Empty) with { Accessory = 0 };
        WorldEventKind sky = WorldEventKind.None;
        ActorSprite sprite = new();
        TestScene.AddChild(sprite);
        sprite.SetFrames(ArtLibrary.Survivor(look, WeaponStyle.Pipe));
        sprite.ShowSurvivor(look, WeaponStyle.Pipe);
        sprite.FollowWeather(() => sky);
        sprite.KeepReady(WeaponStyle.Pipe, WeaponStyle.Rifle);
        sky = WorldEventKind.ColdSnap;
        for (int i = 0; i < 200 && sprite.DressedFor != sky; i++)
        {
            sprite.Step(0.6f);
            OS.DelayMsec(10);
        }

        sprite.DressedFor.ShouldBe(sky);
        ArtLibrary.SurvivorReady(sprite.Worn(look), WeaponStyle.Rifle).ShouldBeTrue();
        sprite.Free();
    }

    [Test]
    public void TheTellsThatWereSilentNowSound()
    {
        foreach (string sound in new[] { "sniff", "heavegrunt", "rageyell" })
        {
            SoundBank.Has(sound).ShouldBeTrue(sound);
            SoundBank.Get(sound).ShouldNotBeNull();
        }

        foreach (ZombieKind kind in Enum.GetValues<ZombieKind>().Where(ZombieTellRules.Telegraphs))
        {
            ZombieTellRules.WindupSound(kind).ShouldNotBeNull(kind.ToString());
        }
    }
}
