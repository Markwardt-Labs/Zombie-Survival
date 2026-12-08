namespace Markwardt.ZombieSurvival;

internal static partial class DialogueModules
{
    /// <summary>Adds the nodes of the four places of the fifth wave: a counter each and one small service that needs only what is at hand.</summary>
    private static void AddFifthService(DialogueBuilder b, SpecialService service, DialogueCondition open)
    {
        switch (service)
        {
            case SpecialService.Quartermaster:
                b.Node("svc")
                    .Choice("A hot field ration", "svc.ration", when: open)
                    .Choice("Rations and plain gear", "svc.stock", when: open);
                b.Node("svc.ration")
                    .Say("A tin on the burner and a spoon of salt. It will not win a prize, but your legs will remember it for a few minutes. Twice a day, the burner has a temper.")
                    .Choice($"A hot ration ({Stack("beans", 1)})", "svc.done", needs: Req.All(Req.Has("beans"), Req.Left("ration", 2)), why: "You lack the can, or you have eaten enough today", effects: [Fx.Use("ration"), Fx.Take("beans"), Fx.Heal(10), Fx.Buff(PlaceBuffKind.Hearty)])
                    .Choice("Back", "svc");
                AddDeals(b, "svc.stock", "Plain gear for people who go out and come back. Scrap for the packs, cloth for the issue. Boots go to people I know.", PlaceOffers.Stock(service), false);
                break;
            case SpecialService.Chandler:
                b.Node("svc")
                    .Choice("Rope, lamps and waders", "svc.stock", when: open);
                AddDeals(b, "svc.stock", "Rope by the length, an oil lantern, a tarp that has seen rain and waders for a friend. Pay in scrap or cloth, I patch with whatever I get.", PlaceOffers.Stock(service), false);
                break;
            case SpecialService.Locksmith:
                b.Node("svc")
                    .Choice("File the burrs off my weapon", "svc.repair", when: open)
                    .Choice("Picks and small tools", "svc.stock", when: open);
                AddRepair(b, "A burr here, a bent pin there. A file, a drop of oil and two scrap, and it works like it did the day it came out. Two a day, my fingers are not what they were.", 2, "wire", 1, 2);
                AddDeals(b, "svc.stock", "Picks, drivers and wire. Pay in scrap, I trade it for brass on the other side of the street.", PlaceOffers.Stock(service), false);
                break;
            default:
                b.Node("svc")
                    .Choice("Sit by the lamp a while", "svc.sit", when: open)
                    .Choice("Lamps and oil", "svc.stock", when: open);
                b.Node("svc.sit")
                    .Say("Sit, sit. Do not say anything unless you want to. I find the flame does the talking, and it steadies a person for a little while. Once a day, otherwise I would never get you out of the chair.")
                    .Choice("Take the chair by the lamp", "svc.done", needs: Req.Left("sit", 1), why: "You sat by the lamp today already", effects: [Fx.Use("sit"), Fx.Heal(8), Fx.Buff(PlaceBuffKind.Steady)])
                    .Choice("Back", "svc");
                AddDeals(b, "svc.stock", "Lamps, lamp oil, an empty bottle for the rest. Pay in scrap, I melt what I get and pour it back into oil cans.", PlaceOffers.Stock(service), false);
                break;
        }
    }
}
