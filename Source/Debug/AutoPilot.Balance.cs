namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Runs the economy and pacing audit with no world: surveys the loot of sample cities, simulates the campaign, the food and the raids, prints the report and saves it as balance.txt in the output folder.</summary>
    private void BalanceAudit()
    {
        string report = BalanceReport.Build(BalanceReport.Survey);
        GD.Print(report);
        System.IO.File.WriteAllText($"{output}/balance.txt", report);
        GD.Print($"balance report saved to {output}/balance.txt");
    }
}
