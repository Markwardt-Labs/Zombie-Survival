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
    public void TheWearAndBloodOfAWeaponReachPeersThroughTheTellsAndTheModsThroughTheCode()
    {
        int look = ModLook.Combine(WeaponLooks.Code("axe"), ModLook.Mask("sharpened,reinforced"));
        for (int wear = 0; wear <= 3; wear++)
        {
            foreach (bool bloody in new[] { false, true })
            {
                int sent = ModLook.WithCondition(look, wear, bloody);
                int received = ModLook.FromWire(ModLook.ToWire(sent));
                ModLook.WearOf(received).ShouldBe(0, "the code on the wire carries no condition");
                FigureTell tells = FigureTellRules.FromWire(FigureTellRules.ToWire(FigureTellRules.WeaponTells(sent), false));
                int rebuilt = ModLook.WithCondition(received, FigureTellRules.WeaponWearOf(tells), (tells & FigureTell.WeaponBloody) != 0);
                ModLook.WearOf(rebuilt).ShouldBe(wear);
                ModLook.BloodyOf(rebuilt).ShouldBe(bloody);
                ModLook.MaskOf(rebuilt).ShouldBe(ModLook.Mask("sharpened,reinforced"));
                ModLook.ConditionParts(rebuilt).ShouldBe(ModLook.ConditionParts(sent));
            }
        }
    }

    [Test]
    public void EveryZombieKindFitsBesideTheEliteAndLeaderBitsOfTheSnapshot()
    {
        foreach (ZombieKind kind in Enum.GetValues<ZombieKind>())
        {
            ((byte)kind & 0xC0).ShouldBe(0, $"{kind} would collide with the elite or leader bit");
            ((byte)((byte)kind | 0x80 | 0x40) & ~0xC0).ShouldBe((byte)kind);
        }
    }

    [Test]
    public void EveryHandToolFitsTheSevenBitsOfTheWorkByte()
    {
        foreach (CrewTool tool in Enum.GetValues<CrewTool>())
        {
            ((int)tool & ~0x7F).ShouldBe(0, $"{tool} does not fit in the work byte");
            ((CrewTool)(((int)tool | 0x80) & 0x7F)).ShouldBe(tool);
        }

        foreach (ItemDef def in ItemCatalog.All.Where(i => i.IsUsable))
        {
            FieldUseLook.Using(def.Id, def.Kind).ShouldBeOneOf(Enum.GetValues<CrewTool>());
        }
    }

    [Test]
    public void TheActBitsOfAZombieKeepBurningRingingAndCharredApart()
    {
        for (int bits = 0; bits < 8; bits++)
        {
            byte sent = ZombieTellRules.ActBits((bits & 1) != 0, (bits & 2) != 0, (bits & 4) != 0);
            ((int)sent).ShouldBe(bits);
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
