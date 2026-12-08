namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private float waterCarry;

    private float herbCarry;

    private float scrapCarry;

    private float honeyCarry;

    private float beanCarry;

    private float ciderCarry;

    private float porkCarry;

    private float chamomileCarry;

    /// <summary>Puts what the rain collector and the greenhouse made in this harvest into the storage (host only) and returns whether anything went in.</summary>
    private bool DepositProjectGoods()
    {
        bool raining = eventKind is WorldEventKind.Storm or WorldEventKind.Thunderstorm;
        waterCarry += ProjectGoods.Water(Campaign.HasProject(BaseProjects.RainCollector), raining, Campaign.HasProject(BaseProjects.RainNetwork));
        scrapCarry += ProjectGoods.Scrap(Campaign.HasProject(BaseProjects.SalvageYard));
        herbCarry += ProjectGoods.Herbs(Campaign.HasProject(BaseProjects.Greenhouse)) + ProjectGoods.ExpansionHerbs(Campaign.HasProject(BaseProjects.FarmExpansion));
        honeyCarry += ProjectGoods.Honey(Campaign.HasProject(BaseProjects.Apiary));
        beanCarry += ProjectGoods.ExtraBeans(Campaign.HasProject(BaseProjects.RootCellar), Campaign.HasProject(BaseProjects.FarmExpansion));
        ciderCarry += ProjectGoods.Cider(Campaign.HasProject(BaseProjects.CiderPress));
        porkCarry += ProjectGoods.Pork(Campaign.HasProject(BaseProjects.SaltBox));
        chamomileCarry += ProjectGoods.Chamomile(Campaign.HasProject(BaseProjects.HerbLoft));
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

        int honey = (int)honeyCarry;
        if (honey > 0)
        {
            honeyCarry -= honey;
            Manor.Deposit("honey", honey);
            stored = true;
        }

        foreach ((string item, int amount) in new[] { ("hardcider", (int)ciderCarry), ("saltpork", (int)porkCarry), ("chamomile", (int)chamomileCarry) })
        {
            if (amount > 0)
            {
                Manor.Deposit(item, amount);
                stored = true;
            }
        }

        ciderCarry -= (int)ciderCarry;
        porkCarry -= (int)porkCarry;
        chamomileCarry -= (int)chamomileCarry;

        int beans = (int)beanCarry;
        if (beans > 0)
        {
            beanCarry -= beans;
            Manor.Deposit("beans", beans);
            stored = true;
        }

        stored |= DepositNinthGoods();

        if (stored && Campaign.HasProject(BaseProjects.FarmExpansion))
        {
            BroadcastCue("harvestbell", 0.4f);
        }

        return stored;
    }
}
