namespace Markwardt.ZombieSurvival;

internal static partial class DialogueModules
{
    /// <summary>Adds the nodes of the six places of the ninth wave: a counter each and one small service that needs only what is at hand.</summary>
    private static void AddNinthService(DialogueBuilder b, SpecialService service, DialogueCondition open)
    {
        switch (service)
        {
            case SpecialService.Greengrocer:
                AddSmallService(b, open, "A fried egg on the house", "egg", "One egg, one pan, a little salt. Eat it standing, the pan is needed. Once a day, the hens have limits.", null, 8, PlaceBuffKind.Hearty, "Eggs, potatoes and flour", "Eggs and potatoes by the handful, herbs from the window box and flour for friends. Eat the eggs cooked.", service);
                break;
            case SpecialService.Butcher:
                AddSmallService(b, open, "A rasher off the block", "rasher", "Fried hard on the block with a knob of fat. It will not mend a thing, it will only hold you up. Once a day, it is not a diner.", null, 6, PlaceBuffKind.Hearty, "Bacon, pork and hooks", "Raw bacon for the pan, salt pork for the road, hooks and long knives for the ones who want to work close. Cook the bacon.", service);
                break;
            case SpecialService.Outfitter:
                AddSmallService(b, open, "Warm your hands at the stove", "warm", "A tin stove, a mug of something hot and a stool. It is not much. It is enough for the next cold hour. Once a day, the fuel is dear.", null, 6, PlaceBuffKind.Steady, "Stoves, poles and warmers", "A camp stove for a hot meal anywhere, a tent pole for reach, warmers for the pockets, an umbrella for the rain and felt socks for a quiet foot.", service);
                break;
            case SpecialService.Healer:
                AddSmallService(b, open, "A cup of nettle tea", "nettle", "Green, plain and hot. It does not cure anything. It only makes the day feel survivable. Once a day, I pick them at dawn.", null, 8, PlaceBuffKind.Steady, "Salves and teas", "A salve that keeps a wound from opening again, lozenges for the nerves, nettle and fever brews for the cold, and a strong poppy tea for the worst days. The poppy is slow, so take it at the base.", service);
                break;
            case SpecialService.Cookhouse:
                AddSmallService(b, open, "Sit for a pancake", "pancake", "A stack of three with a spoon of compote. Sit down for it, it is a bad habit to eat on the move. Once a day, the flour is counted.", null, 10, PlaceBuffKind.Hearty, "Skillets, cards and pastry", "A cast iron skillet for the strong of arm, recipe cards for the careful, flour and the odd hot pancake and a pie for friends.", service);
                break;
            default:
                b.Node("svc")
                    .Choice("Tighten something on my kit", "svc.repair", when: open)
                    .Choice("Helmets, wrenches and jackets", "svc.stock", when: open);
                AddRepair(b, "A spanner, a drop of oil and a few minutes. It will hold, if not like new. Twice a day, I only have two hands.", 2, "tape", 1, 2);
                AddDeals(b, "svc.stock", "A full face helmet, a lug wrench for the quick, a jacket that lets the wind through and a grip wrap for the tools. A long bush knife for the ones with friends.", PlaceOffers.Stock(service), false);
                break;
        }
    }
}
