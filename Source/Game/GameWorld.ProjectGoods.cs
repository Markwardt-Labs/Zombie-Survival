namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private float waterCarry;

    private float herbCarry;

    private float scrapCarry;

    /// <summary>Puts what the rain collector and the greenhouse made in this harvest into the storage (host only) and returns whether anything went in.</summary>
    private bool DepositProjectGoods()
    {
        bool raining = eventKind is WorldEventKind.Storm or WorldEventKind.Thunderstorm;
        waterCarry += ProjectGoods.Water(Campaign.HasProject(BaseProjects.RainCollector), raining, Campaign.HasProject(BaseProjects.RainNetwork));
        scrapCarry += ProjectGoods.Scrap(Campaign.HasProject(BaseProjects.SalvageYard));
        herbCarry += ProjectGoods.Herbs(Campaign.HasProject(BaseProjects.Greenhouse));
        bool stored = false;
        int water = (int)waterCarry;
        if (water > 0)
        {
            waterCarry -= water;
            Manor.Deposit("cleanwater", water);
            stored = true;
        }

        int scrap = (int)scrapCarry;
        if (scrap > 0)
        {
            scrapCarry -= scrap;
            Manor.Deposit("scrap", scrap);
            if (SeededRandom.From(Seed, 735, (int)(basePlayTime + playTime)).Chance(ProjectGoods.YardPartsChance))
            {
                Manor.Deposit(SeededRandom.From(Seed, 736, (int)playTime).Pick(["gears", "fittings", "springs"]), 1);
            }

            stored = true;
        }

        int herbs = (int)herbCarry;
        if (herbs > 0)
        {
            herbCarry -= herbs;
            Manor.Deposit("herbs", herbs);
            stored = true;
        }

        return stored;
    }
}
