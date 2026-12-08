namespace Markwardt.ZombieSurvival;

internal static partial class DialogueModules
{
    /// <summary>Adds the nodes of the four places of the sixth wave: a counter each and one small service that needs only what is at hand.</summary>
    private static void AddSixthService(DialogueBuilder b, SpecialService service, DialogueCondition open)
    {
        switch (service)
        {
            case SpecialService.Beekeeper:
                b.Node("svc")
                    .Choice("A spoon of honey", "svc.honey", when: open)
                    .Choice("Honey, cake and herbs", "svc.stock", when: open);
                b.Node("svc.honey")
                    .Say("From the dark jar, the one that tastes of clover. Slowly, and do not lick the spoon in front of the bees. Once a day, it is not an endless jar.")
                    .Choice("Take a spoonful", "svc.done", needs: Req.Left("honey", 1), why: "You had your spoon today already", effects: [Fx.Use("honey"), Fx.Heal(8), Fx.Buff(PlaceBuffKind.Hearty)])
                    .Choice("Back", "svc");
                AddDeals(b, "svc.stock", "Honey by the jar, a cake when the oven allows, herbs from the border. The balm of wax and resin goes to friends, I make it only when I trust the hands.", PlaceOffers.Stock(service), false);
                break;
            case SpecialService.Cobbler:
                b.Node("svc")
                    .Choice("Resole my boots while I sit", "svc.sole", when: open)
                    .Choice("Boots, gloves and leather", "svc.stock", when: open);
                b.Node("svc.sole")
                    .Say("Put them on the last, wait with a cup of something and say nothing about the smell. A quarter of an hour and the road will feel half as long. Once a day, my awl is not what it was.")
                    .Choice($"Resole them ({Stack("cloth", 1)})", "svc.done", needs: Req.All(Req.Has("cloth"), Req.Left("sole", 1)), why: "You lack the cloth, or the boots were done today", effects: [Fx.Use("sole"), Fx.Take("cloth"), Fx.Buff(PlaceBuffKind.Hearty)])
                    .Choice("Back", "svc");
                AddDeals(b, "svc.stock", "Boots, gloves, leather by the piece, and a stiff apron for the ones who work near a fire. The apron goes to people I have seen twice.", PlaceOffers.Stock(service), false);
                break;
            case SpecialService.Miller:
                b.Node("svc")
                    .Choice("A hot bowl of porridge", "svc.bowl", when: open)
                    .Choice("Oat cakes and bread", "svc.stock", when: open);
                b.Node("svc.bowl")
                    .Say("Salt, a pat of fat and a ladle. It is not clever, and it is warm all the way down. Once a day, or there would be no oats left for anyone.")
                    .Choice($"A bowl ({Stack("scrap", 1)})", "svc.done", needs: Req.All(Req.Has("scrap"), Req.Left("bowl", 1)), why: "You lack a piece of scrap, or you ate here today", effects: [Fx.Use("bowl"), Fx.Take("scrap"), Fx.Heal(10), Fx.Buff(PlaceBuffKind.Hearty)])
                    .Choice("Back", "svc");
                AddDeals(b, "svc.stock", "Oat cakes in bundles, bread when the oven behaves, porridge by the bag and a hard biscuit for the ones who travel.", PlaceOffers.Stock(service), false);
                break;
            default:
                b.Node("svc")
                    .Choice("Patch my weapon with cut sheet", "svc.repair", when: open)
                    .Choice("Canteens, bottles and helms", "svc.stock", when: open);
                AddRepair(b, "A square of tin, a rivet and a hot iron. It will not look better, but it will hold. Twice a day, the iron takes time to heat.", 2, "sheet", 1, 2);
                AddDeals(b, "svc.stock", "Canteens, corked bottles, a pot helm for the head. Sheet goes only to friends, I need it for my own work.", PlaceOffers.Stock(service), false);
                break;
        }
    }
}
