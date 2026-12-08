namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private float waterCarry;

    private float herbCarry;

    /// <summary>Puts what the rain collector and the greenhouse made in this harvest into the storage (host only) and returns whether anything went in.</summary>
    private bool DepositProjectGoods()
    {
        bool raining = eventKind is WorldEventKind.Storm or WorldEventKind.Thunderstorm;
        waterCarry += ProjectGoods.Water(Campaign.HasProject(BaseProjects.RainCollector), raining);
        herbCarry += ProjectGoods.Herbs(Campaign.HasProject(BaseProjects.Greenhouse));
        bool stored = false;
        int water = (int)waterCarry;
        if (water > 0)
        {
            waterCarry -= water;
            Manor.Deposit("cleanwater", water);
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
