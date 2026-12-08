namespace Markwardt.ZombieSurvival;

/// <summary>The hints of the tenth wave: each waits until the player has met the thing it explains, whether a jar in the bag, a find searched or a noise heard out in the city.</summary>
internal static class HintPlanTenth
{
    public static IReadOnlyList<Hint> All { get; } =
    [
        new() { Id = "sugarwalk", Title = "Sugar for the road", Text = "Jam and ginger snaps give a lot of breath and only a little health. Eat them before a run or a climb, and keep the bandages for blood.", When = c => c.Seen("jamjar") || c.Seen("gingersnaps") },
        new() { Id = "brinejar", Title = "A jar that keeps", Text = "A jar of pickles heals a little and wakes you a lot, and it never spoils in the bag. Carry one for the day the larder runs dry.", When = c => c.Seen("picklejar") },
        new() { Id = "cordialnerves", Title = "Steady hands", Text = "Elderflower cordial heals a little and steadies the nerves for forty seconds. Drink it when your hands shake, before a hard fight or after a scare.", When = c => c.Seen("cordial") },
        new() { Id = "chalkroad", Title = "Chalk and traders", Text = "A stick of chalk has no use in a fight, but traders pay for it, and a mark on a corner gets you home in the dark.", When = c => c.Seen("chalk") },
        new() { Id = "mirrortrade", Title = "A mirror for the market", Text = "A signal mirror cannot hurt the dead, but travelers like it and pay well. Keep it clean, and keep it for the trader.", When = c => c.Seen("signalmirror") },
        new() { Id = "tenthfinds", Title = "Small places, small finds", Text = "Moving boxes, a yard sale, a shed, a picnic basket, a well bucket, a toolbox, a bike basket, a cooler, a school bench and a harbor locker all hold a jar or two. They are quick to search and most are only guarded at night.", When = c => c.Get(PlayStat.TenthFinds) >= 1 },
        new() { Id = "noisecues", Title = "Listen to the street", Text = "A kettle, bottles, a clock, a lid, a vane, a tarp, a barrel fire or a lamp out in the city is a noise. The dead go to it. Walk the other way and the street ahead is quieter.", When = c => c.Get(PlayStat.TenthCues) >= 1 },
        new() { Id = "kettlecue", Title = "A whistling window", Text = "A kettle whistling in a lit window draws the dead of a street toward it. It is only a stove. Do not go up to look.", When = c => c.Get(PlayStat.TenthCues) >= 3 },
        new() { Id = "clockcue", Title = "A striking clock", Text = "A town clock that strikes far off calls the dead from several streets. The ring grows on screen, so you can see how far the sound goes.", When = c => c.Get(PlayStat.TenthCues) >= 4 },
        new() { Id = "lidcue", Title = "A rattling lid", Text = "A manhole lid that jumps on a plume of steam pulls a few of the dead out of the dark. Step wide of it.", When = c => c.Get(PlayStat.TenthCues) >= 5 },
        new() { Id = "firecue", Title = "A barrel that flares", Text = "A barrel fire throws light and sparks and draws the dead. It also lights the street for you, so use it to see what is coming, then leave.", When = c => c.Get(PlayStat.TenthCues) >= 6 },
        new() { Id = "lampcue", Title = "A lamp that hums", Text = "A buzzing street lamp flickers and calls the dead at night. Walk the dark side of the street and do not stand under it.", When = c => c.Get(PlayStat.TenthCues) >= 7 },
        new() { Id = "tarpvane", Title = "Flaps and creaks", Text = "A cracking tarp or a grinding weathervane is a small noise that carries a short way. It rarely pulls more than a straggler or two.", When = c => c.Get(PlayStat.TenthCues) >= 8 },
        new() { Id = "bottlelane", Title = "Bottles in the gutter", Text = "Rolling bottles clink down a street and stop. The noise is small and close, and it is easy to stay out of its way.", When = c => c.Get(PlayStat.TenthCues) >= 2 },
        new() { Id = "usedsmall", Title = "Small things add up", Text = "Jars, biscuits and cordial keep for a long time. A few in the bag make the gap between one hard fight and the next a lot shorter.", When = c => c.Get(PlayStat.TenthUsed) >= 5 },
    ];
}
