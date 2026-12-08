namespace Markwardt.ZombieSurvival;

internal static partial class DialogueModules
{
    /// <summary>Adds the nodes of the six places of the seventh wave: a counter each and one small service that needs only what is at hand.</summary>
    private static void AddSeventhService(DialogueBuilder b, SpecialService service, DialogueCondition open)
    {
        switch (service)
        {
            case SpecialService.Weaver:
                AddSmallService(b, open, "Darn my coat", "darn", "A needle, a length of wool and ten minutes. Stand still, and the sleeve will hold through the next cold snap. Once a day, my eyes are not what they were.", ("cloth", 1), 0, PlaceBuffKind.Steady, "Caps, coats and cloth", "Caps, sun hats and cloth by the length. The heavy coat goes to people who have been here twice, it takes me a week of evenings.", service);
                break;
            case SpecialService.Smoker:
                AddSmallService(b, open, "A warm strip off the rack", "strip", "Still warm from the smoke, with a little salt. Eat it slowly, it is more than it looks. Once a day, or there would be nothing on the rack.", null, 8, PlaceBuffKind.Hearty, "Pemmican, pork and jerky", "Pemmican for the road, salt pork for the cheap days, jerky by the strip, cornbread when the oven is on.", service);
                break;
            case SpecialService.Cidermaker:
                AddSmallService(b, open, "A warm cup", "cup", "Hot, with a clove in it and nothing stronger. Hold it in both hands and say nothing for a minute. Once a day, there is only so much clove.", null, 6, PlaceBuffKind.Steady, "Ciders and bottles", "Hard cider, mulled cider, bottles to carry, and tea for the ones who will not drink the rest.", service);
                break;
            case SpecialService.Apothecary:
                AddSmallService(b, open, "A tonic for the tired", "tonic", "Honey, willow and a pinch of something I will not name. It will not mend anything, it will only make the next hour easier. Once a day, it is not an endless bottle.", null, 10, PlaceBuffKind.Steady, "Syrups, pills and gels", "Syrup, ibuprofen, aloe gel and chamomile. Smelling salts go only to people I trust with a sharp smell.", service);
                break;
            case SpecialService.Armorer:
                b.Node("svc")
                    .Choice("Patch my weapon with cut sheet", "svc.repair", when: open)
                    .Choice("Plate and helms", "svc.stock", when: open);
                AddRepair(b, "A square of tin, a rivet and a hot iron. It will not look better, but it will hold. Twice a day, the iron takes time to heat.", 2, "sheet", 1, 2);
                AddDeals(b, "svc.stock", "A sallet for the head, a tire plate for the chest and a brigandine for the ones who fight in a doorway. Remember that plate rings and cooks.", PlaceOffers.Stock(service), false);
                break;
            default:
                b.Node("svc")
                    .Choice("Put an edge back on a tool", "svc.repair", when: open)
                    .Choice("Forks, mallets and canes", "svc.stock", when: open);
                AddRepair(b, "A whetstone, a bit of oil and a steady hand. It will cut again, if not like new. Twice a day, my wrists are not young.", 2, "planks", 1, 2);
                AddDeals(b, "svc.stock", "A fork for reach, a mallet for weight, shears for the hedge and the neighbour, and a cane for the quiet.", PlaceOffers.Stock(service), false);
                break;
        }
    }

    private static void AddSmallService(DialogueBuilder b, DialogueCondition open, string serviceText, string use, string say, (string Item, int Count)? cost, int heal, PlaceBuffKind buff, string stockText, string stockSay, SpecialService service)
    {
        b.Node("svc")
            .Choice(serviceText, "svc.small", when: open)
            .Choice(stockText, "svc.stock", when: open);
        NodeBuilder node = b.Node("svc.small").Say(say);
        if (cost is { } c)
        {
            node.Choice($"{serviceText} ({Stack(c.Item, c.Count)})", "svc.done", needs: Req.All(Req.Has(c.Item), Req.Left(use, 1)), why: "You lack what it needs, or you had it today", effects: [Fx.Use(use), Fx.Take(c.Item), Fx.Buff(buff)]);
        }
        else
        {
            node.Choice(serviceText, "svc.done", needs: Req.Left(use, 1), why: "You had it today already", effects: [Fx.Use(use), Fx.Heal(heal), Fx.Buff(buff)]);
        }

        node.Choice("Back", "svc");
        AddDeals(b, "svc.stock", stockSay, PlaceOffers.Stock(service), false);
    }
}
