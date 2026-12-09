namespace Markwardt.ZombieSurvival;

public class MechanicProofTests(Node testScene) : TestClass(testScene)
{
    private static readonly HashSet<string> typeNames = typeof(MechanicVisuals).Assembly.GetTypes().Select(t => t.Name).ToHashSet();

    private static IEnumerable<string> ProofOf(MechanicVisual entry)
        => entry.Proof.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

    [Test]
    public void EveryProofTypeResolvesToARealType()
    {
        foreach (MechanicVisual entry in MechanicVisuals.All)
        {
            foreach (string name in ProofOf(entry))
            {
                typeNames.Contains(name).ShouldBeTrue($"{entry.Id} names {name}, which is not a type");
            }
        }
    }

    [Test]
    public void EveryVisibleEntryNamesAtLeastOneProofAndNoDuplicates()
    {
        foreach (MechanicVisual entry in MechanicVisuals.All.Where(m => m.Status == VisualStatus.Visible))
        {
            List<string> proof = [.. ProofOf(entry)];
            proof.ShouldNotBeEmpty(entry.Id);
            proof.Distinct().Count().ShouldBe(proof.Count, $"{entry.Id} repeats a proof type");
        }
    }

    [Test]
    public void EveryVisibleEntryDescribesWhatThePlayerSees()
    {
        foreach (MechanicVisual entry in MechanicVisuals.All.Where(m => m.Status == VisualStatus.Visible))
        {
            entry.Representation.Trim().Length.ShouldBeGreaterThanOrEqualTo(20, $"{entry.Id}: {entry.Representation}");
            entry.Name.Trim().Length.ShouldBeGreaterThanOrEqualTo(3, entry.Id);
        }
    }

    [Test]
    public void ProofTypesAreNeverTestTypes()
    {
        // The export build leaves Tests/ out, so a proof can never name a test type.
        foreach (MechanicVisual entry in MechanicVisuals.All)
        {
            ProofOf(entry).ShouldAllBe(name => !name.EndsWith("Tests", StringComparison.Ordinal), entry.Id);
        }
    }

    [Test]
    public void IdsAreDottedAndLowerCase()
    {
        foreach (MechanicVisual entry in MechanicVisuals.All)
        {
            entry.Id.ShouldBe(entry.Id.ToLowerInvariant());
            entry.Id.Contains('.').ShouldBeTrue(entry.Id);
            entry.Id.ShouldNotContain(" ");
        }
    }
}
