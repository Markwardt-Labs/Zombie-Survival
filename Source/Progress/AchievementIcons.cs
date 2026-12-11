namespace Markwardt.ZombieSurvival;

/// <summary>The small pictures of the achievements, a motif from a palette of thirty painted shapes inside one of six frames in one of eight metals, with up to three pips for how far up the chain of its counter a feat is. A motif follows the counter an achievement measures, and the frame and the metal tell the feats of one motif apart, so every achievement has its own icon. A feat not yet earned is a dark silhouette of its frame with nothing inside, which hides what it is.</summary>
public static class AchievementIcons
{
    /// <summary>The number of motifs.</summary>
    public static readonly int MotifCount = 30;

    /// <summary>The number of frame shapes.</summary>
    public static readonly int FrameCount = 6;

    /// <summary>The number of metals.</summary>
    public static readonly int TintCount = 8;

    /// <summary>The width and height of an icon in pixels.</summary>
    public static readonly int Size = 20;

    private static readonly Color[] tints =
    [
        new(0.95f, 0.76f, 0.28f), new(0.78f, 0.82f, 0.88f), new(0.8f, 0.5f, 0.28f), new(0.3f, 0.78f, 0.74f),
        new(0.88f, 0.3f, 0.3f), new(0.7f, 0.46f, 0.9f), new(0.46f, 0.78f, 0.38f), new(0.4f, 0.6f, 0.92f),
    ];

    private static Dictionary<string, AchievementIcon>? specs;

    private static readonly Dictionary<string, ImageTexture> cache = [];

    /// <summary>Returns the icon of an achievement by its id, or a plain one for an id the catalog does not hold.</summary>
    public static AchievementIcon Spec(string id)
    {
        specs ??= BuildSpecs();
        return specs.TryGetValue(id, out AchievementIcon? icon) ? icon : new AchievementIcon(0, 0, 0, 0);
    }

    /// <summary>Returns the motif that a counter is shown by.</summary>
    public static int MotifOf(PlayStat stat)
    {
        string name = stat.ToString();
        return stat switch
        {
            PlayStat.Kills => 0,
            PlayStat.Searched => 1,
            PlayStat.Crafted => 2,
            PlayStat.BaseSet => 3,
            PlayStat.Connected => 4,
            PlayStat.Outposts or PlayStat.CampsFreed => 5,
            PlayStat.Tunnels or PlayStat.StationsHeld => 6,
            PlayStat.BlockagesCleared or PlayStat.Cleared => 7,
            PlayStat.SafeWater => 8,
            PlayStat.FishCaught => 9,
            PlayStat.Gathered or PlayStat.GardenHarvests => 10,
            PlayStat.SupplyCalls => 5,
            PlayStat.DogsBefriended or PlayStat.DogTricks or PlayStat.PetsBefriended or PlayStat.PacksRouted or PlayStat.FeralsFed or PlayStat.DensSearched => 11,
            PlayStat.Notes or PlayStat.RumorsHeard or PlayStat.Keepsakes or PlayStat.Errands => 12,
            PlayStat.SkillMax or PlayStat.SkillTotal or PlayStat.Standing => 13,
            PlayStat.Distance or PlayStat.Hauls => 14,
            PlayStat.Nights or PlayStat.QuietDays or PlayStat.PlayTime => 15,
            PlayStat.Survivors or PlayStat.Weddings => 16,
            PlayStat.Specialists or PlayStat.PartySize or PlayStat.Visitors => 17,
            PlayStat.RaidsRepelled or PlayStat.NoHitHordes or PlayStat.Hordes => 18,
            PlayStat.KindsKilled or PlayStat.Powers => 27,
            PlayStat.ElitesKilled or PlayStat.FinalRaid or PlayStat.Escalation => 24,
            PlayStat.Barters or PlayStat.Strangers or PlayStat.TraderRank => 20,
            PlayStat.Districts => 22,
            PlayStat.Deaths => 28,
            PlayStat.BombKills => 19,
            PlayStat.Dazed => 29,
            PlayStat.Pinned => 23,
            PlayStat.LanternsSet => 15,
            PlayStat.CampfireMeals => 21,
            _ => name switch
            {
                string n when n.Contains("Killed", StringComparison.Ordinal) => 19,
                string n when n.Contains("Remed", StringComparison.Ordinal) => 25,
                string n when n.Contains("Cue", StringComparison.Ordinal) => 29,
                string n when n.Contains("Dish", StringComparison.Ordinal) || n.Contains("Cooked", StringComparison.Ordinal) || n.Contains("Feast", StringComparison.Ordinal) || n.Contains("Food", StringComparison.Ordinal) => 21,
                string n when n.Contains("Place", StringComparison.Ordinal) => 22,
                string n when n.Contains("Project", StringComparison.Ordinal) || n.Contains("Tool", StringComparison.Ordinal) || n.Contains("Mech", StringComparison.Ordinal) || n.Contains("Mark", StringComparison.Ordinal) => 23,
                string n when n.Contains("Wear", StringComparison.Ordinal) || n.Contains("Arms", StringComparison.Ordinal) || n.Contains("Gear", StringComparison.Ordinal) || n.Contains("Dressed", StringComparison.Ordinal) => 26,
                string n when n.Contains("Rank", StringComparison.Ordinal) || n.Contains("Level", StringComparison.Ordinal) => 13,
                _ => (int)stat % MotifCount,
            },
        };
    }

    private static Dictionary<string, AchievementIcon> BuildSpecs()
    {
        Dictionary<string, AchievementIcon> result = [];
        Dictionary<int, int> used = [];
        Dictionary<PlayStat, int> chain = [];
        foreach (Achievement achievement in AchievementCatalog.All)
        {
            int motif = MotifOf(achievement.Stat);
            int k = used.GetValueOrDefault(motif);
            used[motif] = k + 1;
            int rank = chain.GetValueOrDefault(achievement.Stat);
            chain[achievement.Stat] = rank + 1;
            // k counts through frames first, then metals, so no two feats of a motif share both; the pips count how far up the chain of one counter a feat is.
            result[achievement.Id] = new AchievementIcon(motif, k % FrameCount, (k / FrameCount) % TintCount, Math.Min(3, rank));
        }

        return result;
    }

    /// <summary>Returns the texture of the icon of an achievement, painted the first time it is asked for and kept.</summary>
    public static ImageTexture Texture(string id)
    {
        if (!cache.TryGetValue(id, out ImageTexture? texture))
        {
            texture = Paint(Spec(id)).ToTexture();
            cache[id] = texture;
        }

        return texture;
    }

    private static ImageTexture? silhouette;

    /// <summary>Returns the texture of the silhouette that stands for a feat not earned yet.</summary>
    public static ImageTexture Silhouette()
        => silhouette ??= Paint(new AchievementIcon(-1, 0, 0, 0)).ToTexture();

    /// <summary>Paints an icon. A motif of minus one paints only the dark silhouette of the frame.</summary>
    public static PixelCanvas Paint(AchievementIcon icon)
    {
        PixelCanvas c = new(Size, Size);
        bool locked = icon.Motif < 0;
        Color metal = locked ? new Color(0.2f, 0.2f, 0.24f) : tints[icon.Tint % TintCount];
        Color body = locked ? new Color(0.1f, 0.1f, 0.13f) : metal.Darkened(0.62f);
        Frame(c, icon.Frame, metal, body);
        if (locked)
        {
            return c;
        }

        PixelCanvas glyph = new(16, 16);
        Glyph(glyph, icon.Motif, metal.Lightened(0.5f), body);
        c.Blit(glyph, 2, 2);
        for (int i = 0; i < icon.Pips; i++)
        {
            c.Rect(7 + (i * 3) - ((icon.Pips - 1) * 3 / 2), 17, 2, 2, metal.Lightened(0.35f));
        }

        return c;
    }

    private static void Frame(PixelCanvas c, int frame, Color edge, Color fill)
    {
        switch (frame % FrameCount)
        {
            case 0:
                c.Ellipse(0, 0, 20, 20, edge);
                c.Ellipse(2, 2, 16, 16, fill);
                break;
            case 1:
                c.Rect(0, 0, 20, 20, edge);
                c.Rect(2, 2, 16, 16, fill);
                c.Put(0, 0, new Color(0, 0, 0, 0));
                c.Put(19, 0, new Color(0, 0, 0, 0));
                c.Put(0, 19, new Color(0, 0, 0, 0));
                c.Put(19, 19, new Color(0, 0, 0, 0));
                break;
            case 2:
                c.Polygon([new Vector2I(1, 0), new Vector2I(18, 0), new Vector2I(18, 11), new Vector2I(10, 19), new Vector2I(1, 11)], edge);
                c.Polygon([new Vector2I(3, 2), new Vector2I(16, 2), new Vector2I(16, 10), new Vector2I(10, 16), new Vector2I(3, 10)], fill);
                break;
            case 3:
                c.Polygon([new Vector2I(5, 0), new Vector2I(15, 0), new Vector2I(19, 10), new Vector2I(15, 19), new Vector2I(5, 19), new Vector2I(1, 10)], edge);
                c.Polygon([new Vector2I(6, 2), new Vector2I(14, 2), new Vector2I(17, 10), new Vector2I(14, 17), new Vector2I(6, 17), new Vector2I(3, 10)], fill);
                break;
            case 4:
                c.Polygon([new Vector2I(10, 0), new Vector2I(19, 10), new Vector2I(10, 19), new Vector2I(1, 10)], edge);
                c.Polygon([new Vector2I(10, 3), new Vector2I(16, 10), new Vector2I(10, 16), new Vector2I(4, 10)], fill);
                break;
            default:
                c.Rect(0, 0, 20, 14, edge);
                c.Rect(2, 2, 16, 10, fill);
                c.Polygon([new Vector2I(3, 13), new Vector2I(8, 13), new Vector2I(5, 19)], edge);
                c.Polygon([new Vector2I(12, 13), new Vector2I(17, 13), new Vector2I(15, 19)], edge);
                break;
        }
    }

    // Each motif is a few filled shapes; the hole color cuts into them.
    private static void Glyph(PixelCanvas g, int motif, Color c, Color hole)
    {
        switch (motif)
        {
            case 0:
                g.Ellipse(3, 1, 10, 9, c);
                g.Rect(5, 9, 6, 5, c);
                g.Rect(5, 5, 2, 3, hole);
                g.Rect(9, 5, 2, 3, hole);
                g.Rect(7, 11, 1, 3, hole);
                g.Rect(9, 11, 1, 3, hole);
                break;
            case 1:
                g.Rect(2, 6, 12, 8, c);
                g.Rect(1, 3, 14, 4, c);
                g.Rect(6, 8, 4, 2, hole);
                g.Rect(1, 6, 14, 1, hole);
                break;
            case 2:
                g.Line(3, 13, 10, 6, c, 3);
                g.Ellipse(8, 1, 7, 7, c);
                g.Rect(11, 1, 3, 3, hole);
                break;
            case 3:
                g.Polygon([new Vector2I(0, 8), new Vector2I(8, 1), new Vector2I(15, 8)], c);
                g.Rect(2, 8, 12, 6, c);
                g.Rect(6, 10, 4, 4, hole);
                break;
            case 4:
                g.Rect(4, 6, 8, 6, c);
                g.Rect(5, 2, 2, 5, c);
                g.Rect(9, 2, 2, 5, c);
                g.Rect(7, 12, 2, 3, c);
                break;
            case 5:
                g.Rect(3, 1, 2, 14, c);
                g.Polygon([new Vector2I(5, 1), new Vector2I(14, 5), new Vector2I(5, 9)], c);
                break;
            case 6:
                g.Rect(1, 5, 14, 10, c);
                g.Ellipse(1, 2, 14, 8, c);
                g.Ellipse(4, 5, 8, 7, hole);
                g.Rect(4, 9, 8, 6, hole);
                break;
            case 7:
                g.Polygon([new Vector2I(0, 14), new Vector2I(4, 7), new Vector2I(7, 10), new Vector2I(10, 4), new Vector2I(15, 14)], c);
                g.Line(5, 14, 8, 10, hole);
                break;
            case 8:
                g.Polygon([new Vector2I(8, 0), new Vector2I(2, 9), new Vector2I(8, 15), new Vector2I(14, 9)], c);
                g.Ellipse(2, 6, 12, 9, c);
                g.Rect(5, 9, 2, 3, hole);
                break;
            case 9:
                g.Ellipse(1, 4, 10, 8, c);
                g.Polygon([new Vector2I(10, 8), new Vector2I(15, 3), new Vector2I(15, 13)], c);
                g.Rect(3, 6, 1, 1, hole);
                break;
            case 10:
                g.Polygon([new Vector2I(1, 14), new Vector2I(2, 5), new Vector2I(9, 1), new Vector2I(14, 2), new Vector2I(13, 9), new Vector2I(6, 14)], c);
                g.Line(2, 14, 11, 4, hole);
                break;
            case 11:
                g.Ellipse(4, 8, 8, 7, c);
                g.Ellipse(1, 5, 3, 4, c);
                g.Ellipse(5, 1, 3, 4, c);
                g.Ellipse(9, 1, 3, 4, c);
                g.Ellipse(12, 5, 3, 4, c);
                break;
            case 12:
                g.Rect(2, 2, 12, 12, c);
                g.Rect(7, 2, 2, 12, hole);
                g.Rect(3, 5, 3, 1, hole);
                g.Rect(10, 5, 3, 1, hole);
                g.Rect(3, 8, 3, 1, hole);
                g.Rect(10, 8, 3, 1, hole);
                break;
            case 13:
                g.Polygon([new Vector2I(8, 0), new Vector2I(10, 6), new Vector2I(15, 6), new Vector2I(11, 9), new Vector2I(12, 15), new Vector2I(8, 11), new Vector2I(4, 15), new Vector2I(5, 9), new Vector2I(1, 6), new Vector2I(6, 6)], c);
                break;
            case 14:
                g.Ellipse(2, 3, 5, 8, c);
                g.Rect(2, 12, 5, 2, c);
                g.Ellipse(9, 6, 5, 8, c);
                g.Rect(9, 15, 5, 1, c);
                break;
            case 15:
                g.Ellipse(1, 1, 14, 14, c);
                g.Ellipse(5, 0, 12, 12, hole);
                break;
            case 16:
                g.Ellipse(1, 2, 6, 6, c);
                g.Ellipse(8, 2, 6, 6, c);
                g.Polygon([new Vector2I(1, 6), new Vector2I(14, 6), new Vector2I(8, 14)], c);
                break;
            case 17:
                g.Ellipse(1, 2, 5, 5, c);
                g.Rect(0, 8, 7, 7, c);
                g.Ellipse(9, 2, 5, 5, c);
                g.Rect(8, 8, 7, 7, c);
                break;
            case 18:
                g.Polygon([new Vector2I(1, 1), new Vector2I(14, 1), new Vector2I(14, 8), new Vector2I(8, 15), new Vector2I(1, 8)], c);
                g.Line(7, 3, 7, 10, hole);
                break;
            case 19:
                g.Line(3, 12, 11, 3, c, 2);
                g.Rect(2, 11, 6, 2, c);
                g.Rect(2, 12, 2, 3, c);
                break;
            case 20:
                g.Ellipse(1, 1, 14, 14, c);
                g.Ellipse(4, 4, 8, 8, hole);
                g.Rect(7, 6, 2, 4, c);
                break;
            case 21:
                g.Polygon([new Vector2I(8, 0), new Vector2I(12, 6), new Vector2I(14, 11), new Vector2I(8, 15), new Vector2I(2, 11), new Vector2I(4, 5)], c);
                g.Polygon([new Vector2I(8, 7), new Vector2I(10, 11), new Vector2I(8, 13), new Vector2I(6, 11)], hole);
                break;
            case 22:
                g.Ellipse(3, 0, 10, 10, c);
                g.Polygon([new Vector2I(3, 7), new Vector2I(13, 7), new Vector2I(8, 15)], c);
                g.Rect(7, 3, 2, 2, hole);
                break;
            case 23:
                g.Ellipse(3, 3, 10, 10, c);
                g.Rect(7, 0, 2, 3, c);
                g.Rect(7, 13, 2, 3, c);
                g.Rect(0, 7, 3, 2, c);
                g.Rect(13, 7, 3, 2, c);
                g.Ellipse(6, 6, 4, 4, hole);
                break;
            case 24:
                g.Polygon([new Vector2I(0, 12), new Vector2I(1, 3), new Vector2I(5, 7), new Vector2I(8, 2), new Vector2I(11, 7), new Vector2I(14, 3), new Vector2I(15, 12)], c);
                g.Rect(0, 12, 16, 3, c);
                break;
            case 25:
                g.Rect(6, 1, 4, 14, c);
                g.Rect(1, 6, 14, 4, c);
                break;
            case 26:
                g.Rect(3, 2, 10, 12, c);
                g.Rect(0, 2, 4, 6, c);
                g.Rect(12, 2, 4, 6, c);
                g.Rect(6, 2, 4, 3, hole);
                break;
            case 27:
                g.Ellipse(0, 3, 16, 10, c);
                g.Ellipse(4, 4, 8, 8, hole);
                g.Ellipse(6, 6, 4, 4, c);
                break;
            case 28:
                g.Rect(7, 1, 2, 5, c);
                g.Rect(4, 3, 8, 2, c);
                g.Ellipse(1, 8, 14, 7, c);
                g.Rect(3, 10, 10, 1, hole);
                break;
            default:
                g.Polygon([new Vector2I(2, 12), new Vector2I(4, 5), new Vector2I(8, 1), new Vector2I(12, 5), new Vector2I(14, 12)], c);
                g.Rect(1, 12, 14, 2, c);
                g.Rect(7, 14, 2, 2, c);
                break;
        }
    }
}

/// <summary>The picture of an achievement: which motif, in which frame shape and metal, with how many pips.</summary>
/// <param name="Motif">The motif, from 0 to <see cref="AchievementIcons.MotifCount"/>, or minus one for a silhouette.</param>
/// <param name="Frame">The frame shape.</param>
/// <param name="Tint">The metal.</param>
/// <param name="Pips">The pips under the motif, from 0 to 3.</param>
public sealed record AchievementIcon(int Motif, int Frame, int Tint, int Pips);
