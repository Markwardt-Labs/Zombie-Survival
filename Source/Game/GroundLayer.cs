namespace Markwardt.ZombieSurvival;

/// <summary>Draws the flat ground of the city: back lots, sidewalks, roads, avenues and the manor lawn.</summary>
public partial class GroundLayer : Node2D
{
    private readonly CityMap city;

    private readonly List<(Texture2D Texture, Vector2 Position)> decals = [];

    public GroundLayer(CityMap city)
    {
        this.city = city;
        TextureFilter = TextureFilterEnum.Nearest;
        SeededRandom random = SeededRandom.From(city.Seed, 44);
        Texture2D[] set = ArtLibrary.Ground.Decals;
        if (set.Length > 0)
        {
            for (int row = 0; row < CityMap.Rows; row++)
            {
                float top = CityMap.StreetTop(row);
                for (int i = 0; i < 90; i++)
                {
                    decals.Add((random.Pick(set), new Vector2(random.Range(CityMap.Margin, CityMap.Width - CityMap.Margin), top + random.Range(8, CityMap.StreetDepth - 12))));
                }
            }
        }
    }

    public override void _Draw()
    {
        GroundSet ground = ArtLibrary.Ground;
        Rect2 bounds = city.Bounds;
        DrawTextureRect(ground.Sky, new Rect2(bounds.Position.X, bounds.Position.Y - 140, bounds.Size.X, 200 + 140), true);
        float width = CityMap.Width;
        for (int row = 0; row < CityMap.Rows; row++)
        {
            float blockTop = row * (CityMap.BlockDepth + CityMap.StreetDepth);
            float baseY = CityMap.StreetTop(row);
            if (row > 0)
            {
                blockTop -= 0;
            }

            DrawTextureRect(ground.Roof, new Rect2(0, blockTop, width, baseY - blockTop), true);
            DrawStreet(ground, baseY, width);
        }

        foreach (Avenue avenue in city.Avenues)
        {
            float top = CityMap.StreetTop(avenue.Row - 1) + CityMap.StreetDepth - 10;
            float bottom = CityMap.StreetTop(avenue.Row) + 12;
            float w = avenue.X1 - avenue.X0;
            DrawTextureRect(ground.Asphalt, new Rect2(avenue.X0 + 14, top, w - 28, bottom - top), true);
            DrawTextureRect(ground.Sidewalk, new Rect2(avenue.X0, top, 14, bottom - top), true);
            DrawTextureRect(ground.Sidewalk, new Rect2(avenue.X1 - 14, top, 14, bottom - top), true);
            DrawRect(new Rect2(avenue.X0 + 14, top, 2, bottom - top), new Color(0, 0, 0, 0.35f));
            DrawRect(new Rect2(avenue.X1 - 16, top, 2, bottom - top), new Color(0, 0, 0, 0.35f));
            for (float y = top + 14; y < bottom - 20; y += 40)
            {
                DrawTextureRect(ground.RoadDash, new Rect2(avenue.CenterX - 1.5f, y, 3, 28), false, null, true);
            }
        }

        ManorGrounds manor = city.Manor;
        Rect2 yard = manor.Yard;
        DrawTextureRect(ground.Grass, new Rect2(manor.X0, manor.HouseBaseY - 20, manor.X1 - manor.X0, manor.FenceY - manor.HouseBaseY + 24), true);
        DrawTextureRect(ground.Gravel, new Rect2(manor.GateX - 36, manor.HouseBaseY + 4, 72, manor.FenceY - manor.HouseBaseY + 10), true);
        DrawRect(new Rect2(manor.GateX - 36, manor.HouseBaseY + 4, 2, manor.FenceY - manor.HouseBaseY + 10), new Color(0, 0, 0, 0.3f));
        DrawRect(new Rect2(manor.GateX + 34, manor.HouseBaseY + 4, 2, manor.FenceY - manor.HouseBaseY + 10), new Color(0, 0, 0, 0.3f));
        if (yard.Size.X < 0)
        {
            return;
        }

        foreach ((Texture2D texture, Vector2 position) in decals)
        {
            DrawTexture(texture, position - (texture.GetSize() / 2f));
        }
    }

    private void DrawStreet(GroundSet ground, float baseY, float width)
    {
        DrawTextureRect(ground.Sidewalk, new Rect2(0, baseY, width, 34), true);
        DrawRect(new Rect2(0, baseY, width, 3), new Color(0, 0, 0, 0.45f));
        DrawTextureRect(ground.Asphalt, new Rect2(0, baseY + 44, width, 44), true);
        DrawTextureRect(ground.Curb, new Rect2(0, baseY + 34, width, 12), true);
        DrawTextureRect(ground.Curb, new Rect2(0, baseY + 88, width, 12), true);
        DrawTextureRect(ground.Sidewalk, new Rect2(0, baseY + 98, width, CityMap.StreetDepth - 98), true);
        DrawRect(new Rect2(0, baseY + 46, width, 2), new Color(0, 0, 0, 0.25f));
        for (float x = 20; x < width; x += 64)
        {
            DrawTextureRect(ground.RoadDash, new Rect2(x, baseY + 65, 28, 3), false);
        }
    }
}
