namespace Markwardt.ZombieSurvival;

internal static partial class DialogueModules
{
    /// <summary>The ids of the topics of the seventh page of lore: reach and quiet weapons, heavy blows, coats, oilskins, the heat, plate that rings, stimulants, syrups, wise dogs, quiet days, inspections, the factions, the ten day rhythm and the days after the beacon.</summary>
    internal static readonly string[] LastTopics = ["reach", "quiet", "heavy", "coats", "oilskins", "heat", "plate", "lift", "syrups", "dogwise", "quietdays", "inspect", "factions", "tendays", "afterward"];

    /// <summary>Adds the seventh page of lore topics. Each waits for something the speaker could see: an item in your bag, a base that has stood a while, or how far the campaign has come.</summary>
    internal static void AddLoreLast(DialogueBuilder b)
    {
        b.Node("lore.last")
            .Voice(
                "One more handful, then. Pick.",
                "These I learned the slow way. Which?",
                "A few last things. Choose.",
                "Plenty left in the tin. What do you want?",
                "I am running out of years, not words. Which?",
                "Go on. The last of it.")
            .Choice("A long pole.", "lore.reach", when: Req.Any(Req.HasAny("pikepole", "pitchfork", "scythe"), Req.Group(2)))
            .Choice("A quiet weapon.", "lore.quiet", when: Req.Any(Req.HasAny("rollingpin", "cane", "tonfa"), Req.Night, Req.Group(3)))
            .Choice("A heavy hammer.", "lore.heavy", when: Req.Any(Req.HasAny("warhammer", "mallet"), Req.Group(3)))
            .Choice("A wool coat.", "lore.coats", when: Req.Any(Req.HasAny("woolcoat", "woolcap", "wintercoat"), Req.Group(2)))
            .Choice("An oilskin.", "lore.oilskins", when: Req.Any(Req.HasAny("oilskin", "poncho"), Req.Group(2)))
            .Choice("A hot spell.", "lore.heat", when: Req.Any(Req.HasAny("sunhat", "canteen"), Req.Group(2)))
            .Choice("Plate that rings.", "lore.plate", when: Req.Any(Req.HasAny("brigandine", "sallet", "tireplate"), Req.Group(3)))
            .Choice("A lift and a crash.", "lore.lift", when: Req.Any(Req.HasAny("caffeinepills", "ginsengtea", "campcoffee"), Req.Group(3)))
            .Choice("Syrups and ciders.", "lore.syrups", when: Req.Any(Req.HasAny("coughsyrup", "valerianroot", "hardcider", "chamomile"), Req.Group(3)))
            .Choice("A clever dog.", "lore.dogwise", when: Req.Any(Req.Skill(SkillKind.Scavenging, 3), Req.Group(3)))
            .Choice("A quiet day.", "lore.quietdays", when: Req.BaseSet)
            .Choice("An inspection.", "lore.inspect", when: Req.BaseSet)
            .Choice("Who watches who.", "lore.factions", when: Req.Group(3))
            .Choice("Ten days at a time.", "lore.tendays", when: Req.Group(2))
            .Choice("The days after.", "lore.afterward", when: Req.Any(Req.Beacon(BeaconPhase.Won), Req.Group(3)))
            .Choice("The kitchen and the company.", "lore.ninth")
            .Choice("Back", "lore.late");
        AddLoreNode(b, "lore.reach", "A pike pole or a pitchfork reaches past a bat. Use them from a doorway or a gap and the dead come one at a time. In the open, with a crowd, a short blade is quicker.", [
            (Req.Skill(SkillKind.Melee, 3), "You hold a pole the right way, low in the hand. Keep the point at the chest and never at the head."),
            (Req.Trade(SurvivorTrade.Soldier), "Every army that ever lasted had spears. Guns were the exception.")]);
        AddLoreNode(b, "lore.quiet", "A rolling pin or a weighted cane makes less noise than anything else you can swing. They do not hit hard, so they suit one at a time, a closed door and a lot of patience.", [
            (Req.Night, "At night a quiet swing is worth three loud ones. The dead nearby hear nothing and you keep your breath."),
            (Req.Skill(SkillKind.Stealth, 3), "You will use it well. Quiet people make good use of quiet tools.")]);
        AddLoreNode(b, "lore.heavy", "A war hammer or a mallet staggers the dead and booms with every swing. Take it out when you mean to fight, put it away when you mean to be quiet. Never use it in a house with a sleeper.", [
            (Req.Skill(SkillKind.Melee, 5), "At your level a hammer is a door that closes in their face. Do not overuse it, the noise carries."),
            (Req.Trade(SurvivorTrade.Mechanic), "A hammer is a tool first. It makes a poor weapon only for people who forget that.")]);
        AddLoreNode(b, "lore.coats", "A wool coat gives back part of the breath a cold snap takes, and a hot cup adds to it. In a heat wave it does the opposite. Check the sky before you pick your coat.", [
            (Req.Has("woolcoat"), "That is a good coat. Wear it for the cold and take it off for the work, or you will sweat through the lining."),
            (Req.Night, "Nights are colder than the days make you think. A coat in the bag is better than a coat at home.")]);
        AddLoreNode(b, "lore.oilskins", "Rain slows your breath unless you wear an oilskin or keep a poncho in the bag. An hour wet in a thunderstorm costs more than it looks. Hail is worse, and a hood helps with that too.", [
            (Req.Has("oilskin"), "An oilskin lasts a lifetime if you wipe it down. It stinks a little, and that is the sign it is working."),
            (Req.Night, "Rain at night is the best cover there is, and the worst for your feet.")]);
        AddLoreNode(b, "lore.heat", "A straw hat takes the edge off a heat wave and a canteen does the rest. Plate and brigandines are ovens in summer, so leave the metal at the base when you walk far.", [
            (Req.Has("sunhat"), "Good hat. Keep it dry and it will keep you sane."),
            (Req.Skill(SkillKind.Medicine, 3), "You know how to pace yourself in the sun. Not everyone does.")]);
        AddLoreNode(b, "lore.plate", "A brigandine, a sallet and a tire plate protect the most, and they ring on every step. The dead hear you sooner. A hunting cloak does the opposite: it protects little and makes no sound. Choose the night you are walking into.", [
            (Req.Has("brigandine"), "A brigandine is a good coat of plates. It hangs well, and it clatters like a kitchen. Wear it at the gate, not on the road."),
            (Req.Trade(SurvivorTrade.Soldier), "We had a rule: loud armor on the wall, quiet armor on the road.")]);
        AddLoreNode(b, "lore.lift", "Caffeine pills and ginseng tea bring your breath back faster for a while, and a crash follows when they wear off. Take them before a long fight, not after. A scientist at the base can make the crash shorter.", [
            (Req.Has("smellingsalts"), "Smelling salts end the crash at once. Keep a vial in the bag and you can pick the moment."),
            (Req.Night, "Everybody wants a lift at night. The crash arrives at dawn, when you least want it.")]);
        AddLoreNode(b, "lore.syrups", "Cough syrup, valerian, chamomile and cider calm or dull you, and a little drowsiness comes with them. Your breath returns slower. Take them at the base, never on the road.", [
            (Req.Sick, "You look like you need all four. Start with the chamomile and the bed."),
            (Req.Trade(SurvivorTrade.Nurse), "Everything that dulls pain also dulls everything else. The trick is to use it when you can afford to be dull.")]);
        AddLoreNode(b, "lore.dogwise", "A dog learns from the one who walks with it. It sits at hidden stashes from further the more you search, and barks at the ones that lie still from further the quieter you walk. Nobody trained that, it just watches you.", [
            (Req.Skill(SkillKind.Stealth, 3), "Your dog will bark at a lurker before you see it. Trust the bark."),
            (Req.Night, "A dog at night is a pair of ears you do not have to feed twice.")]);
        AddLoreNode(b, "lore.quietdays", "Some days at the base nothing happens. Nobody comes, nobody falls ill, nothing breaks. Count them. They are the only wealth any of us have.", [
            (Req.Night, "A quiet day ends with a quiet night. Sleep on it, do not look for trouble."),
            (Req.Trade(SurvivorTrade.Cook), "On a quiet day I make the good soup. Nobody knows why, and I have stopped explaining.")]);
        AddLoreNode(b, "lore.inspect", "Now and then a patrol of the wardens looks the base over. They are not here to take anything. If the wall holds and someone stands guard, they note it and move on. A gatehouse eases the questions.", [
            (Req.Trade(SurvivorTrade.Soldier), "We did the same, in my time. The ones who passed were the ones who kept a ledger."),
            (Req.BaseSet, "A tidy base is a reputation. People talk about tidy bases.")]);
        AddLoreNode(b, "lore.factions", "The traders, the wardens and the Ashen all notice what you do. Deals and jobs earn the traders, guards and held raids earn the wardens, and the Ashen fear someone who keeps beating them. Nobody asks you to choose.", [
            (Req.Trade(SurvivorTrade.Scout), "I judge a place by who they say good morning to. Count how many say it to you."),
            (Req.Group(4), "At your age here, someone is already keeping a ledger on you. Make it a short one.")]);
        AddLoreNode(b, "lore.tendays", "The dead do not rest and neither does the city. Every ten days the raids come a little bigger and a little sooner. A base that stops growing slowly falls behind.", [
            (Req.Night, "Count the days at night, when you cannot do anything else. It helps."),
            (Req.Trade(SurvivorTrade.Soldier), "We called it the tide. You did not fight it, you just built the wall higher before it came.")]);
        AddLoreNode(b, "lore.afterward", "After the beacon the hordes are over, but the dead of the streets still come for the base now and then, in smaller raids. The defense and the garrison still matter, and the radio network and the farm are for the long years.", [
            (Req.Beacon(BeaconPhase.Won), "You won. Now the real work starts: keeping a place worth winning for."),
            (Req.BaseSet, "A base with no raids is a village. A base with a few is a home.")]);
    }
}
