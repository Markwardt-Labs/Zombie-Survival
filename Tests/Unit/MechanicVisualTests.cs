namespace Markwardt.ZombieSurvival;

public class MechanicVisualTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void IdsAreUniqueAndNamed()
    {
        MechanicVisuals.All.Count.ShouldBeGreaterThan(0);
        MechanicVisuals.All.Select(m => m.Id).Distinct().Count().ShouldBe(MechanicVisuals.All.Count);
        foreach (MechanicVisual entry in MechanicVisuals.All)
        {
            entry.Id.ShouldNotBeNullOrWhiteSpace();
            entry.Name.ShouldNotBeNullOrWhiteSpace();
        }
    }

    [Test]
    public void EveryEntryHasAnAreaAndAnOwner()
    {
        foreach (MechanicVisual entry in MechanicVisuals.All)
        {
            Enum.IsDefined(entry.Area).ShouldBeTrue(entry.Id);
            Enum.IsDefined(entry.Owner).ShouldBeTrue(entry.Id);
            Enum.IsDefined(entry.Status).ShouldBeTrue(entry.Id);
        }

        foreach (VisualArea area in Enum.GetValues<VisualArea>())
        {
            MechanicVisuals.All.Any(m => m.Area == area).ShouldBeTrue(area.ToString());
        }
    }

    [Test]
    public void VisibleEntriesSayWhatThePlayerSees()
    {
        foreach (MechanicVisual entry in MechanicVisuals.All.Where(m => m.Status == VisualStatus.Visible))
        {
            entry.Representation.ShouldNotBeNullOrWhiteSpace(entry.Id);
            entry.Proof.ShouldNotBeNullOrWhiteSpace(entry.Id);
        }
    }

    [Test]
    public void GapsSayWhatToBuild()
    {
        foreach (MechanicVisual entry in MechanicVisuals.All.Where(m => m.Status != VisualStatus.Visible))
        {
            entry.Fix.ShouldNotBeNullOrWhiteSpace(entry.Id);
            entry.Concept.ShouldBeInRange(1, 3, entry.Id);
        }

        foreach (MechanicVisual entry in MechanicVisuals.Partial)
        {
            entry.Representation.ShouldNotBeNullOrWhiteSpace(entry.Id);
        }
    }

    [Test]
    public void MissingAndPartialListsMatchTheStatuses()
    {
        MechanicVisuals.Missing.ShouldAllBe(m => m.Status == VisualStatus.Missing);
        MechanicVisuals.Partial.ShouldAllBe(m => m.Status == VisualStatus.Partial);
        (MechanicVisuals.Missing.Count + MechanicVisuals.Partial.Count + MechanicVisuals.All.Count(m => m.Status == VisualStatus.Visible)).ShouldBe(MechanicVisuals.All.Count);
    }

    [Test]
    public void MissingCountOnlyGoesDown()
    {
        MechanicVisuals.Missing.Count.ShouldBeLessThanOrEqualTo(MechanicVisuals.ExpectedMissingCeiling);
    }

    [Test]
    public void NamedTypesExist()
    {
        HashSet<string> types = typeof(MechanicVisuals).Assembly.GetTypes().Select(t => t.Name).ToHashSet();
        foreach (MechanicVisual entry in MechanicVisuals.All.Where(m => m.Proof.Length > 0))
        {
            foreach (string name in entry.Proof.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
            {
                types.Contains(name).ShouldBeTrue($"{entry.Id}: {name}");
            }
        }
    }

    [Test]
    public void TextHasNoEmDash()
    {
        foreach (MechanicVisual entry in MechanicVisuals.All)
        {
            $"{entry.Name}{entry.Representation}{entry.Fix}".Contains((char)0x2014).ShouldBeFalse(entry.Id);
        }
    }

    [Test]
    public void TheWorldShowsNoNonDiegeticEffects()
    {
        // The game is immersive: no rings or waves for sounds, level up or discovery effects, floating icons or numbers, auras or rank markers in the world.
        string[] removedTypes = ["NoiseRing", "CuePop", "CueKind", "EliteMark", "DogMarker", "SkillBadgeRules"];
        HashSet<string> types = typeof(MechanicVisuals).Assembly.GetTypes().Select(t => t.Name).ToHashSet();
        foreach (string type in removedTypes)
        {
            types.Contains(type).ShouldBeFalse(type);
        }

        string[] bannedNames = ["Ring", "Glint", "Sparkle", "LevelUp", "Glow", "Ping", "Halo", "Aura", "Empowered"];
        foreach (string name in Enum.GetNames<FxKind>().Concat(Enum.GetNames<TellPulse>()).Concat(Enum.GetNames<FigureTell>()))
        {
            bannedNames.Any(b => name.Contains(b, StringComparison.OrdinalIgnoreCase)).ShouldBeFalse(name);
        }

        string[] bannedWords = ["sound ring", "ground ring", "ring of light", "sparkle", "aura", "pip ", "gold star", "level up ring"];
        foreach (MechanicVisual entry in MechanicVisuals.All)
        {
            bannedWords.Any(w => entry.Representation.Contains(w, StringComparison.OrdinalIgnoreCase)).ShouldBeFalse(entry.Id);
            entry.Proof.Split(',', StringSplitOptions.TrimEntries).Intersect(removedTypes).ShouldBeEmpty(entry.Id);
        }
    }
}
