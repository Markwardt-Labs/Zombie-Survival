namespace Markwardt.ZombieSurvival;

internal static partial class DialogueModules
{
    /// <summary>Adds the nodes of the five places of the fourth wave: a counter of goods each, and a small service that needs only what is at hand.</summary>
    private static void AddFourthService(DialogueBuilder b, SpecialService service, DialogueCondition open)
    {
        switch (service)
        {
            case SpecialService.Bowyer:
                b.Node("svc")
                    .Choice("Mend my bow or weapon", "svc.repair", when: open)
                    .Choice("Arrows and blades", "svc.stock", when: open);
                AddRepair(b, "Hand it here. Wax, a turn of string and a little scrap and it will fly true. Two a day, the string does not grow on trees.", 2, "rope", 1, 2);
                AddDeals(b, "svc.stock", "Arrows by the half dozen, a knife or two for throwing, and a bow for a friend who has been in often enough. Pay in scrap and planks, they all end up as shafts.", PlaceOffers.Stock(service), false);
                break;
            case SpecialService.Herbalist:
                b.Node("svc")
                    .Choice("Something bitter for a sickness", "svc.cure", when: open)
                    .Choice("Teas and powders", "svc.stock", when: open);
                b.Node("svc.cure")
                    .Say("Willow bark, ginger and a spoon of something I will not name. It tastes like a mistake and it works more often than it should. Once a day, and bring herbs, the garden is not what it was.")
                    .Choice($"Drink a cup ({Stack("herbs", 2)})", "svc.done", needs: Req.All(Req.Has("herbs", 2), Req.Left("brew", 1)), why: "You lack the herbs, or you drank a cup today", effects: [Fx.Use("brew"), Fx.Take("herbs", 2), Fx.Cure()])
                    .Choice("Back", "svc");
                AddDeals(b, "svc.stock", "Teas for a fever and a stomach, iodine for a cut and a styptic powder for friends. I take herbs, because herbs are what they are made of.", PlaceOffers.Stock(service), false);
                break;
            case SpecialService.Cutler:
                b.Node("svc")
                    .Choice("Sharpen my weapon", "svc.repair", when: open)
                    .Choice("Knives and stones", "svc.stock", when: open);
                AddRepair(b, "A dull blade is a lie you tell yourself. Give it here: a stone, a little oil and two scrap. Three a day, then my wrists need to rest.", 2, "cloth", 1, 3);
                AddDeals(b, "svc.stock", "Knives balanced to throw, a boning knife for close work and a stone to keep them honest. Pay in scrap, the lathe takes anything.", PlaceOffers.Stock(service), false);
                break;
            case SpecialService.Brewer:
                b.Node("svc")
                    .Choice("A hot cup", "svc.cup", when: open)
                    .Choice("Cups and soup to go", "svc.stock", when: open);
                b.Node("svc.cup")
                    .Say("A cup of whatever is hot, drunk here by the window. It warms you through and steadies the hands for a few minutes. Two a day, and I do not let it go cold.")
                    .Choice($"A hot cup ({Stack("water", 1)})", "svc.done", needs: Req.All(Req.Has("water"), Req.Left("cup", 2)), why: "You lack the water, or you have had enough today", effects: [Fx.Use("cup"), Fx.Take("water"), Fx.Heal(10), Fx.Buff(PlaceBuffKind.Steady)])
                    .Choice("Back", "svc");
                AddDeals(b, "svc.stock", "Cocoa, ginger and soup out of a flask. Pay in scrap and I will stir in a little something for the road.", PlaceOffers.Stock(service), false);
                break;
            default:
                b.Node("svc")
                    .Choice("What do you sell?", "svc.stock", when: open);
                AddDeals(b, "svc.stock", "Glass on a string, bolas for the legs, snares for the small ones. Everything here is meant to slow something down. Pay as you can, and set them where they will hold.", PlaceOffers.Stock(service), false);
                break;
        }
    }
}
