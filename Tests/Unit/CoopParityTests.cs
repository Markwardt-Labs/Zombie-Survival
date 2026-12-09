namespace Markwardt.ZombieSurvival;

public class CoopParityTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void ThePlayerSnapshotRoundTripsEveryFieldIncludingTheTells()
    {
        uint tells = FigureTellRules.ToWire(FigureTell.Bleeding | FigureTell.ColdBreath | FigureTell.Wet, true);
        PlayerWire sent = new(1234, 17, new Vector2(412.5f, 88f), false, AnimClip.Run, 3, WeaponStyle.Machete, 0x1234, 61.5f, 0x85, tells);
        using MemoryStream stream = new();
        using BinaryWriter writer = new(stream);
        sent.Write(writer);
        sent.Write(writer);
        stream.Position = 0;
        using BinaryReader reader = new(stream);
        PlayerWire.Read(reader).ShouldBe(sent);
        PlayerWire.Read(reader).ShouldBe(sent);
        stream.Position.ShouldBe(stream.Length);
    }

    [Test]
    public void OnlyTheConditionTellsTravelAndTheBatteryFlagRidesAlong()
    {
        FigureTell everything = (FigureTell)uint.MaxValue & ~(FigureTell)(1u << 31);
        FigureTell received = FigureTellRules.FromWire(FigureTellRules.ToWire(everything, false));
        received.ShouldBe(FigureTellRules.WireMask);
        received.HasFlag(FigureTell.Doubt).ShouldBeFalse();
        received.HasFlag(FigureTell.Crouched).ShouldBeFalse();
        received.HasFlag(FigureTell.Lured).ShouldBeFalse();

        uint low = FigureTellRules.ToWire(FigureTell.Sick, true);
        FigureTellRules.LowBatteryOf(low).ShouldBeTrue();
        FigureTellRules.FromWire(low).ShouldBe(FigureTell.Sick);
        FigureTellRules.LowBatteryOf(FigureTellRules.ToWire(FigureTell.Sick, false)).ShouldBeFalse();
        FigureTellRules.BeamLevel(FigureTellRules.RemoteLowSeconds, 0.2f, true).ShouldBeLessThan(1f);
    }

    [Test]
    public void EveryConditionTellOfTheLocalPlayerIsSentToPeers()
    {
        foreach (VitalKind kind in Enum.GetValues<VitalKind>())
        {
            FigureTell tell = FigureTellRules.ForVital(kind);
            FigureTellRules.FromWire(FigureTellRules.ToWire(tell, false)).ShouldBe(tell, kind.ToString());
        }

        foreach (FigureTell tell in new[] { FigureTell.Poisoned, FigureTell.Sick, FigureTell.Filtered, FigureTell.ColdBreath, FigureTell.Shiver, FigureTell.Sweat, FigureTell.Wet, FigureTell.Slowed, FigureTell.Winded })
        {
            FigureTellRules.FromWire(FigureTellRules.ToWire(tell, false)).ShouldBe(tell, tell.ToString());
        }
    }

    [Test]
    public void OnlyShortKnownSoundsOfDeedsAreSharedWithPeers()
    {
        foreach (string name in new[] { "search", "hammer", "door", "door_shut", "unlock", "pickup", "equip", "rustle", "splash" })
        {
            OwnSoundRules.Passes(name).ShouldBeTrue(name);
        }

        foreach (string name in new[] { "click", "hurt", "coins", "bed_wind", "calm", "no_such_sound", string.Empty, "a_name_that_is_far_longer_than_allowed" })
        {
            OwnSoundRules.Passes(name).ShouldBeFalse(name);
        }
    }
}
