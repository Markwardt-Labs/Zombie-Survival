namespace Markwardt.ZombieSurvival;

/// <summary>The work station on the counter of a special location: the tool of its trade beside a tray of the goods it sells. Painted once per trade.</summary>
public static partial class PlaceStationArt
{
    private static readonly Color outline = new(0.07f, 0.06f, 0.07f);

    private static readonly Color wood = new(0.48f, 0.33f, 0.2f);

    private static readonly Color darkWood = new(0.3f, 0.2f, 0.13f);

    private static readonly Color steel = new(0.62f, 0.65f, 0.7f);

    private static readonly Color darkSteel = new(0.32f, 0.34f, 0.4f);

    private static readonly Color brass = new(0.82f, 0.64f, 0.28f);

    private static readonly Color paper = new(0.88f, 0.84f, 0.7f);

    private static readonly Color red = new(0.72f, 0.22f, 0.2f);

    private static readonly Color green = new(0.35f, 0.58f, 0.3f);

    private static readonly Color blue = new(0.28f, 0.45f, 0.68f);

    private static readonly Color flame = new(1f, 0.8f, 0.35f);

    private static readonly Dictionary<(SpecialService, int), Texture2D> stations = [];

    private static Texture2D? stand;

    /// <summary>Returns the station of a trade, its bottom row resting on the counter. A good with its bit set in <paramref name="soldOut"/> is gone from the tray.</summary>
    public static Texture2D Station(SpecialService service, int soldOut = 0)
    {
        if (!stations.TryGetValue((service, soldOut), out Texture2D? texture))
        {
            texture = Paint(service, soldOut).ToTexture();
            stations[(service, soldOut)] = texture;
        }

        return texture;
    }

    /// <summary>Returns the small trestle a station stands on where a room has no counter for it.</summary>
    public static Texture2D Stand()
    {
        if (stand == null)
        {
            PixelCanvas c = new(48, 14);
            c.Rect(1, 1, 46, 4, wood);
            c.Rect(1, 1, 46, 1, wood.Lightened(0.2f));
            c.Rect(4, 5, 3, 9, darkWood);
            c.Rect(41, 5, 3, 9, darkWood);
            c.Line(7, 11, 40, 7, darkWood);
            c.Outline(outline);
            stand = c.ToTexture();
        }

        return stand;
    }

    /// <summary>Paints the station of a trade: the tool on the left, the goods in a shallow tray on the right.</summary>
    public static PixelCanvas Paint(SpecialService service, int soldOut = 0)
    {
        IReadOnlyList<string> goods = PlaceWares.ItemsOf(service);
        PixelCanvas c = new(22 + (goods.Count == 0 ? 0 : (goods.Count * 13) + 4), 20);
        PixelCanvas tool = new(22, 20);
        PaintTool(tool, service);
        tool.Outline(outline);
        c.Blit(tool, 0, 0);
        if (goods.Count > 0)
        {
            int width = (goods.Count * 13) + 3;
            c.Rect(22, 16, width, 3, wood);
            c.Rect(22, 16, width, 1, wood.Lightened(0.25f));
            c.Frame(22, 16, width, 4, outline);
            for (int i = 0; i < goods.Count; i++)
            {
                if ((soldOut & (1 << i)) != 0)
                {
                    // Nothing left of this one today: only the crumpled cloth it was wrapped in.
                    c.Rect(25 + (i * 13), 15, 7, 1, paper.Darkened(0.25f));
                    c.Rect(27 + (i * 13), 14, 3, 1, paper);
                    continue;
                }

                c.Blit(DeliverableArt.Small(goods[i]), 23 + (i * 13), 3);
            }
        }

        return c;
    }

    // Every tool is drawn into a 22x20 box standing on its bottom row.
    private static void PaintTool(PixelCanvas c, SpecialService service)
    {
        switch (service)
        {
            case SpecialService.Gunsmith:
                c.Rect(7, 14, 8, 5, darkSteel);
                c.Rect(8, 10, 2, 4, steel);
                c.Rect(12, 10, 2, 4, steel);
                c.Rect(1, 9, 20, 2, steel);
                c.Rect(14, 11, 6, 4, wood);
                break;
            case SpecialService.Doctor:
                c.Rect(3, 9, 15, 10, paper);
                c.Rect(9, 11, 3, 7, red);
                c.Rect(7, 13, 7, 3, red);
                c.Rect(7, 7, 7, 2, darkSteel);
                break;
            case SpecialService.Radio:
                c.Rect(2, 9, 17, 10, darkSteel);
                c.Ellipse(4, 11, 6, 6, paper);
                c.Line(6, 14, 8, 12, red);
                c.Rect(12, 11, 5, 1, steel);
                c.Rect(12, 13, 5, 1, steel);
                c.Rect(13, 16, 2, 2, green.Lightened(0.35f));
                c.Line(16, 9, 20, 0, steel);
                break;
            case SpecialService.Fence:
                c.Ellipse(2, 5, 10, 10, brass);
                c.Ellipse(4, 7, 6, 6, blue.Lightened(0.4f));
                c.Line(10, 13, 14, 18, darkWood, 2);
                c.Ellipse(13, 15, 5, 4, brass);
                c.Ellipse(16, 13, 5, 4, brass.Lightened(0.25f));
                break;
            case SpecialService.Mechanic:
                c.Ellipse(1, 7, 13, 12, darkSteel);
                c.Ellipse(5, 11, 5, 4, steel);
                c.Line(13, 18, 19, 8, steel, 2);
                c.Rect(17, 5, 4, 4, steel);
                c.Rect(19, 4, 1, 3, Colors.Transparent);
                break;
            case SpecialService.Chaplain:
                c.Rect(3, 10, 3, 9, paper);
                c.Rect(8, 6, 3, 13, paper);
                c.Rect(13, 12, 3, 7, paper);
                c.Rect(4, 7, 1, 3, flame);
                c.Rect(9, 3, 1, 3, flame);
                c.Rect(14, 9, 1, 3, flame);
                c.Rect(1, 18, 20, 2, brass);
                break;
            case SpecialService.Barkeep:
                c.Rect(3, 8, 5, 11, green);
                c.Rect(4, 4, 3, 4, green.Darkened(0.2f));
                c.Rect(10, 10, 5, 9, brass.Darkened(0.25f));
                c.Rect(11, 6, 3, 4, brass.Darkened(0.4f));
                c.Rect(3, 12, 5, 3, paper);
                c.Rect(16, 13, 4, 6, blue.Lightened(0.35f));
                break;
            case SpecialService.Librarian:
                c.Rect(2, 15, 17, 4, red);
                c.Rect(3, 11, 15, 4, blue);
                c.Rect(4, 7, 16, 4, green);
                c.Rect(4, 8, 14, 1, paper);
                c.Rect(3, 12, 13, 1, paper);
                c.Rect(2, 16, 15, 1, paper);
                break;
            case SpecialService.Coach:
                c.Rect(1, 12, 4, 7, darkSteel);
                c.Rect(15, 12, 4, 7, darkSteel);
                c.Rect(5, 14, 10, 2, steel);
                c.Ellipse(7, 4, 8, 8, red);
                c.Line(10, 4, 9, 11, red.Darkened(0.3f));
                break;
            case SpecialService.Farmer:
                c.Ellipse(2, 8, 12, 12, wood.Lightened(0.35f));
                c.Rect(5, 6, 6, 4, wood.Lightened(0.35f));
                c.Rect(5, 9, 6, 1, darkWood);
                c.Rect(5, 3, 2, 3, green.Lightened(0.2f));
                c.Rect(9, 2, 2, 4, green);
                c.Line(16, 6, 16, 19, darkWood);
                c.Rect(14, 4, 5, 4, steel);
                break;
            case SpecialService.Cartographer:
                c.Rect(1, 11, 18, 8, paper);
                c.Line(3, 17, 8, 13, red);
                c.Line(8, 13, 13, 16, red);
                c.Line(2, 13, 16, 12, blue);
                c.Ellipse(13, 5, 8, 8, brass);
                c.Line(17, 7, 17, 10, red);
                break;
            case SpecialService.Vet:
                c.Rect(2, 14, 17, 5, blue);
                c.Rect(4, 13, 13, 2, wood);
                c.Line(5, 8, 15, 8, paper, 2);
                c.Ellipse(3, 6, 4, 4, paper);
                c.Ellipse(14, 6, 4, 4, paper);
                break;
            case SpecialService.Smuggler:
                c.Bevel(2, 8, 17, 11, wood);
                c.Rect(6, 8, 2, 11, darkSteel);
                c.Rect(13, 8, 2, 11, darkSteel);
                c.Rect(9, 12, 3, 4, brass);
                break;
            case SpecialService.Tailor:
                c.Ellipse(6, 1, 9, 6, paper.Darkened(0.2f));
                c.Polygon([new(5, 5), new(16, 5), new(14, 14), new(7, 14)], red.Darkened(0.15f));
                c.Rect(10, 14, 2, 4, darkWood);
                c.Rect(6, 18, 10, 2, darkWood);
                c.Line(7, 7, 14, 12, brass);
                break;
            case SpecialService.Cook:
                c.Rect(3, 10, 14, 9, darkSteel);
                c.Rect(2, 9, 16, 2, steel);
                c.Line(12, 9, 19, 2, wood, 2);
                c.Rect(6, 5, 1, 3, paper.WithAlpha(0.7f));
                c.Rect(9, 3, 1, 4, paper.WithAlpha(0.7f));
                break;
            case SpecialService.Oracle:
                c.Ellipse(4, 4, 13, 13, blue.Lightened(0.35f));
                c.Rect(7, 6, 3, 3, Colors.White);
                c.Polygon([new(5, 19), new(7, 15), new(14, 15), new(16, 19)], brass);
                break;
            case SpecialService.Marshal:
                c.Rect(2, 9, 13, 10, paper);
                c.Rect(4, 12, 9, 1, darkSteel);
                c.Rect(4, 15, 7, 1, darkSteel);
                c.Polygon([new(15, 3), new(17, 8), new(21, 9), new(17, 11), new(15, 16), new(13, 11), new(9, 9), new(13, 8)], brass);
                break;
            case SpecialService.Bowyer:
                c.Rect(6, 11, 9, 8, wood);
                c.Line(8, 11, 5, 2, paper);
                c.Line(11, 11, 11, 1, paper);
                c.Line(13, 11, 16, 3, paper);
                c.Rect(4, 1, 3, 3, red);
                c.Rect(10, 0, 3, 3, green);
                c.Rect(15, 2, 3, 3, red);
                c.Rect(6, 14, 9, 1, darkWood);
                break;
            case SpecialService.Herbalist:
                c.Rect(2, 2, 18, 2, darkWood);
                for (int i = 0; i < 3; i++)
                {
                    c.Line(5 + (i * 6), 4, 5 + (i * 6), 7, wood);
                    c.Polygon([new(3 + (i * 6), 8), new(8 + (i * 6), 8), new(5 + (i * 6), 17)], i == 1 ? green.Lightened(0.2f) : green);
                }

                break;
            case SpecialService.Cutler:
                c.Ellipse(3, 5, 12, 12, steel.Darkened(0.2f));
                c.Ellipse(8, 10, 2, 2, darkWood);
                c.Rect(4, 17, 10, 2, darkWood);
                c.Line(12, 6, 20, 1, steel.Lightened(0.3f), 2);
                break;
            case SpecialService.Brewer:
                c.Ellipse(2, 8, 13, 11, brass);
                c.Rect(6, 6, 5, 3, brass.Darkened(0.25f));
                c.Line(13, 11, 18, 7, brass, 2);
                c.Rect(16, 14, 5, 5, paper);
                c.Rect(18, 10, 1, 3, paper.WithAlpha(0.7f));
                break;
            case SpecialService.Trapper:
                c.Rect(2, 17, 18, 2, darkSteel);
                for (int i = 0; i < 5; i++)
                {
                    c.Polygon([new(3 + (i * 3), 17), new(5 + (i * 3), 11 + Math.Abs(2 - i)), new(6 + (i * 3), 17)], steel);
                }

                c.Ellipse(8, 14, 5, 3, brass);
                break;
            case SpecialService.Quartermaster:
                c.Bevel(3, 9, 16, 10, green.Darkened(0.3f));
                c.Rect(6, 12, 10, 2, paper);
                c.Rect(8, 15, 6, 1, paper);
                c.Rect(5, 5, 6, 4, wood.Lightened(0.2f));
                break;
            case SpecialService.Chandler:
                c.Ellipse(1, 9, 15, 10, wood.Lightened(0.3f));
                c.Ellipse(4, 11, 9, 6, darkWood);
                c.Ellipse(6, 12, 5, 4, wood.Lightened(0.3f));
                c.Line(14, 13, 20, 18, wood.Lightened(0.3f), 2);
                break;
            case SpecialService.Locksmith:
                c.Rect(2, 4, 17, 15, wood);
                for (int i = 0; i < 3; i++)
                {
                    c.Ellipse(4 + (i * 5), 6, 4, 4, brass);
                    c.Rect(5 + (i * 5), 10, 1, 6, brass);
                    c.Rect(6 + (i * 5), 14, 1, 2, brass);
                }

                break;
            case SpecialService.Lamplighter:
                c.Rect(6, 7, 9, 10, flame);
                c.Rect(9, 10, 3, 5, Colors.White);
                c.Rect(5, 5, 11, 2, darkSteel);
                c.Rect(5, 17, 11, 2, darkSteel);
                c.Line(7, 5, 10, 1, darkSteel);
                c.Line(13, 5, 10, 1, darkSteel);
                c.Line(10, 7, 10, 9, darkSteel);
                break;
            case SpecialService.Beekeeper:
                for (int i = 0; i < 4; i++)
                {
                    c.Ellipse(3 + i, 15 - (i * 4), 15 - (i * 2), 5, i % 2 == 0 ? brass : brass.Darkened(0.18f));
                }

                c.Rect(9, 16, 3, 3, outline);
                c.Rect(18, 6, 2, 2, flame);
                c.Rect(19, 5, 1, 1, paper);
                break;
            case SpecialService.Cobbler:
                c.Rect(9, 12, 3, 6, darkSteel);
                c.Rect(5, 18, 11, 2, darkSteel);
                c.Polygon([new(2, 8), new(14, 8), new(19, 10), new(18, 13), new(3, 13)], wood.Lightened(0.2f));
                c.Rect(3, 3, 6, 5, wood.Lightened(0.2f));
                break;
            case SpecialService.Miller:
                c.Ellipse(2, 12, 16, 7, steel.Darkened(0.15f));
                c.Ellipse(3, 8, 14, 7, steel);
                c.Ellipse(8, 10, 4, 2, outline);
                c.Line(15, 10, 20, 4, wood, 2);
                break;
            case SpecialService.Tinsmith:
                c.Rect(2, 10, 7, 9, steel);
                c.Rect(2, 12, 7, 1, darkSteel);
                c.Rect(2, 16, 7, 1, darkSteel);
                c.Line(11, 18, 18, 7, darkSteel, 2);
                c.Line(18, 18, 11, 7, steel, 2);
                break;
            case SpecialService.Weaver:
                c.Rect(3, 4, 2, 15, darkWood);
                c.Rect(16, 4, 2, 15, darkWood);
                c.Rect(3, 5, 15, 2, wood);
                for (int i = 0; i < 5; i++)
                {
                    c.Rect(6 + (i * 2), 7, 1, 9, i % 2 == 0 ? red : paper);
                }

                c.Rect(5, 13, 11, 4, blue);
                break;
            case SpecialService.Smoker:
                c.Rect(1, 2, 20, 2, darkWood);
                for (int i = 0; i < 3; i++)
                {
                    c.Rect(5 + (i * 6), 4, 1, 3, steel);
                    c.Ellipse(3 + (i * 6), 6, 5, 11, new Color(0.66f, 0.4f, 0.22f).Darkened(i == 1 ? 0.2f : 0f));
                    c.Polygon([new(5 + (i * 6), 15), new(3 + (i * 6), 19), new(8 + (i * 6), 19)], wood);
                }

                break;
            case SpecialService.Cidermaker:
                c.Ellipse(3, 5, 15, 14, wood);
                c.Rect(4, 8, 13, 1, darkSteel);
                c.Rect(4, 15, 13, 1, darkSteel);
                c.Rect(9, 12, 3, 2, brass);
                c.Rect(10, 14, 1, 3, brass);
                c.Ellipse(14, 1, 6, 6, red);
                c.Rect(17, 0, 1, 2, green);
                break;
            case SpecialService.Apothecary:
                c.Rect(1, 9, 6, 10, blue.Lightened(0.25f));
                c.Rect(8, 6, 6, 13, brass.Darkened(0.1f));
                c.Rect(15, 11, 6, 8, green);
                c.Rect(2, 7, 4, 2, darkWood);
                c.Rect(9, 4, 4, 2, darkWood);
                c.Rect(16, 9, 4, 2, darkWood);
                c.Rect(9, 11, 4, 3, paper);
                break;
            case SpecialService.Armorer:
                c.Rect(10, 12, 2, 6, darkWood);
                c.Rect(6, 18, 10, 2, darkWood);
                c.Ellipse(4, 2, 14, 13, steel);
                c.Rect(4, 9, 14, 2, darkSteel);
                c.Rect(10, 9, 2, 6, outline);
                c.Rect(7, 4, 3, 2, Colors.White);
                break;
            case SpecialService.Farrier:
                c.Polygon([new(1, 9), new(18, 9), new(14, 13), new(13, 16), new(17, 19), new(5, 19), new(8, 16), new(7, 13)], darkSteel);
                c.Rect(3, 9, 14, 1, steel);
                c.Ellipse(8, 1, 8, 8, brass.Darkened(0.2f));
                c.Rect(10, 4, 4, 5, Colors.Transparent);
                break;
            case SpecialService.Greengrocer:
                c.Rect(9, 9, 2, 10, brass);
                c.Rect(2, 8, 16, 1, brass);
                c.Rect(6, 18, 8, 2, brass.Darkened(0.2f));
                c.Rect(2, 13, 7, 2, brass.Darkened(0.15f));
                c.Rect(12, 13, 7, 2, brass.Darkened(0.15f));
                c.Ellipse(2, 9, 6, 5, green.Lightened(0.2f));
                c.Ellipse(13, 9, 5, 5, red);
                break;
            case SpecialService.Butcher:
                c.Bevel(2, 12, 17, 7, wood);
                c.Polygon([new(5, 3), new(15, 3), new(15, 11), new(5, 11)], steel);
                c.Rect(15, 4, 6, 3, darkWood);
                c.Rect(7, 5, 2, 2, outline);
                c.Rect(5, 10, 10, 1, red.Darkened(0.2f));
                break;
            case SpecialService.Outfitter:
                c.Ellipse(4, 3, 13, 9, green.Darkened(0.1f));
                c.Rect(4, 7, 13, 12, green.Darkened(0.1f));
                c.Rect(6, 12, 9, 5, green.Lightened(0.12f));
                c.Rect(3, 4, 15, 3, red.Darkened(0.2f));
                c.Rect(9, 13, 3, 1, brass);
                break;
            case SpecialService.Healer:
                c.Polygon([new(3, 11), new(18, 11), new(15, 18), new(6, 18)], paper.Darkened(0.25f));
                c.Rect(7, 18, 7, 2, paper.Darkened(0.4f));
                c.Line(11, 12, 18, 3, wood, 2);
                c.Rect(6, 9, 6, 2, green);
                break;
            case SpecialService.Cookhouse:
                c.Ellipse(1, 11, 15, 7, darkSteel);
                c.Ellipse(3, 12, 11, 4, outline);
                c.Line(14, 13, 21, 9, darkSteel, 2);
                c.Ellipse(5, 11, 7, 4, brass.Lightened(0.15f));
                c.Rect(7, 6, 1, 3, paper.WithAlpha(0.7f));
                break;
            default:
                c.Ellipse(3, 5, 13, 12, red);
                c.Rect(3, 12, 13, 4, red.Darkened(0.25f));
                c.Rect(10, 8, 7, 4, blue.Lightened(0.3f));
                c.Line(2, 18, 20, 18, steel, 2);
                break;
        }
    }
}
