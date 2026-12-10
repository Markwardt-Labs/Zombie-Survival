namespace Markwardt.ZombieSurvival;

/// <summary>The hints of the sixth wave: each waits until the player has met the thing it explains, whether an item in the bag or a sound of the city.</summary>
internal static class HintPlanSixth
{
    public static IReadOnlyList<Hint> All { get; } =
    [
        new() { Id = "scythe", Title = "A scythe cuts wide", Text = "A scythe is slow and its reach is long, and the cut is deep. It suits a doorway or a gap where the dead come in a line, and does badly when you are swarmed.", When = c => c.Seen("scythe") },
        new() { Id = "pickhandle", Title = "A stick with a knock", Text = "A pick handle is cheap, quick and knocks the dead back. Some of its blows stagger what they hit, which buys the step you need to hit twice.", When = c => c.Seen("pickhandle") },
        new() { Id = "boltcutters", Title = "Cutters open locks fast", Text = "Bolt cutters force a lock in half the time of a crowbar and wear far less doing it. They are a poor weapon, so put them away before a fight.", When = c => c.Seen("boltcutters") },
        new() { Id = "apron", Title = "Light armor adds up", Text = "A leather apron, a pot helm and a ring vest each stop a share of the damage, and the shares add up over body and head. Light plates wear out, so carry a spare.", When = c => c.Seen("leatherapron") || c.Seen("pothelm") || c.Seen("ringvest") },
        new() { Id = "medbag", Title = "Carry the bag, not the box", Text = "A medic's bag makes bandages and medicine heal a little more, as long as it sits in your bag. A tool roll does the same for crafting, and keeps a few more materials.", When = c => c.Seen("medbag") || c.Seen("toolroll") },
        new() { Id = "broth", Title = "Hot food mends slowly", Text = "Bone broth, chowder and venison stew restore health and then keep mending for a few seconds. Camp coffee and rehydration salts bring your breath back faster. Eat before the fight, not in it.", When = c => c.Seen("bonebroth") || c.Seen("fishchowder") || c.Seen("campcoffee") },
        new() { Id = "poultice", Title = "A poultice and a balm", Text = "A yarrow poultice and a resin balm close a bleed and keep it from opening again for a while. Charcoal tablets and elderberry cordial deal with sickness.", When = c => c.Seen("yarrowpoultice") || c.Seen("resinbalm") || c.Seen("charcoaltabs") },
        new() { Id = "flare", Title = "A red flare in the sky", Text = "A flare going up draws the dead in the streets around it. If you see one, someone is in trouble, and whoever is nearest will answer it.", When = c => c.Get(PlayStat.SixthCues) >= 1 },
        new() { Id = "horn", Title = "Horns and sirens", Text = "A train horn, a siren or a pack of dogs howling carries across the district and brings the dead to the sound, not to you. Stay out of the street until it fades.", When = c => c.Get(PlayStat.SixthCues) >= 3 },
        new() { Id = "shutter", Title = "Slamming shutters and glass", Text = "A shutter that slams or glass that breaks pulls the dead for a few moments. It is rarely aimed at you. Stay still, keep low and let it pass.", When = c => c.Get(PlayStat.SixthCues) >= 6 },
        new() { Id = "lurker", Title = "Things that wait", Text = "A lurker stands still in a dark corner until you pass. Look into dark doorways before you walk by and throw a firecracker to bring it out where you can fight it.", When = c => c.Get(PlayStat.Kills) >= 100 && c.Night },
        new() { Id = "rotter", Title = "Things that rot", Text = "A rotter is slow and heavy and carries sickness. Fight it with room behind you and keep a remedy ready afterward.", When = c => c.Get(PlayStat.Kills) >= 140 && c.PlayMinutes >= 70 },
        new() { Id = "mauler", Title = "Things that maul", Text = "A mauler hits hard but swings slowly. Sidestep, strike and step back. Reach beats a knife, and armor takes the sting out of one blow.", When = c => c.Get(PlayStat.Kills) >= 200 && c.PlayMinutes >= 90 },
        new() { Id = "apiary", Title = "Honey, cobblers and millers", Text = "Some places trade in small things: honey and herbs, boots and gloves, oat cakes and bread, tin and bottles. Visit them once and they treat you as a friend by the third time.", When = c => c.Get(PlayStat.Barters) >= 2 },
        new() { Id = "garrison", Title = "Optional projects keep going", Text = "After the beacon the base can still grow: more fields, a radio mast and a garrison are all optional and cost only supplies. None of them is needed to win.", When = c => c.Get(PlayStat.OptionalProjects) >= 3 },
    ];
}
