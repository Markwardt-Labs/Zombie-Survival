namespace Markwardt.ZombieSurvival;

/// <summary>The sky and air of the weather events, drawn over the picture under the vignette: fog that thickens toward the screen edges and drifts, the shimmer and warm wash of a heatwave, the dark lid of storm clouds and the pale wash of a cold snap. The scene tint of <see cref="LightRig"/> does the rest.</summary>
public sealed partial class WeatherOverlay : Control
{
    private static readonly Vector2 picture = new(640f, 360f);

    private static readonly int blobCount = 9;

    private WorldEventKind kind;

    private float level;

    private float target;

    private float time;

    private float light = 1f;

    public WeatherOverlay()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        SetAnchorsPreset(LayoutPreset.FullRect);
        Visible = false;
    }

    /// <summary>Gets how strongly the weather shows now, from zero to one.</summary>
    public float Level => level;

    /// <summary>Gets the weather being drawn.</summary>
    public WorldEventKind Kind => kind;

    /// <summary>Sets the weather to show and how strongly; zero fades it out. The fade eases, so entering a building does not cut the weather off.</summary>
    public void Set(WorldEventKind weather, float strength)
    {
        if (strength > 0f && weather != kind)
        {
            kind = weather;
            level = 0f;
        }

        target = strength;
    }

    /// <summary>Sets how bright the scene is, from zero to one, so the fog is grey at night instead of milky.</summary>
    public void SetLight(float brightness)
        => light = Math.Clamp(brightness, 0f, 1f);

    /// <summary>Returns the share of its day color the fog keeps for a scene brightness.</summary>
    public static float FogLight(float brightness)
        => Math.Clamp(0.3f + (brightness * 0.9f), 0.3f, 1f);

    /// <summary>Returns how opaque the fog is at a distance from the middle of the picture along one axis, as a share of its edge value: clear in the middle third and thickest at the edge.</summary>
    public static float EdgeDensity(float fraction)
    {
        float edge = Math.Clamp((Math.Abs(fraction) - 0.33f) / 0.67f, 0f, 1f);
        return edge * edge;
    }

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        level = Mathf.MoveToward(level, target, dt * 0.35f);
        Visible = level > 0.01f && kind != WorldEventKind.None;
        if (!Visible)
        {
            return;
        }

        time += dt;
        QueueRedraw();
    }

    public override void _Draw()
    {
        switch (kind)
        {
            case WorldEventKind.Fog:
                DrawFog();
                break;
            case WorldEventKind.Heatwave:
                DrawHeat();
                break;
            case WorldEventKind.Storm or WorldEventKind.Thunderstorm:
                DrawClouds(kind == WorldEventKind.Thunderstorm ? 0.34f : 0.22f);
                break;
            case WorldEventKind.ColdSnap:
                DrawRect(new Rect2(Vector2.Zero, picture), new Color(0.8f, 0.9f, 1f, 0.07f * level));
                break;
        }
    }

    private void DrawFog()
    {
        float keep = FogLight(light);
        Color fog = new(0.78f * keep, 0.82f * keep, 0.86f * keep);
        DrawRect(new Rect2(Vector2.Zero, picture), fog with { A = 0.2f * level });
        float side = picture.X * 0.36f;
        float top = picture.Y * 0.36f;
        Color edge = fog with { A = 0.34f * level };
        Color clear = fog with { A = 0f };
        DrawPolygon([new Vector2(0f, 0f), new Vector2(side, 0f), new Vector2(side, picture.Y), new Vector2(0f, picture.Y)], [edge, clear, clear, edge]);
        DrawPolygon([new Vector2(picture.X - side, 0f), new Vector2(picture.X, 0f), new Vector2(picture.X, picture.Y), new Vector2(picture.X - side, picture.Y)], [clear, edge, edge, clear]);
        Color lid = fog with { A = 0.2f * level };
        DrawPolygon([new Vector2(0f, 0f), new Vector2(picture.X, 0f), new Vector2(picture.X, top), new Vector2(0f, top)], [lid, lid, clear, clear]);
        DrawPolygon([new Vector2(0f, picture.Y - top), new Vector2(picture.X, picture.Y - top), new Vector2(picture.X, picture.Y), new Vector2(0f, picture.Y)], [clear, clear, lid, lid]);
        for (int i = 0; i < blobCount; i++)
        {
            float speed = 4f + ((i % 3) * 3f);
            float x = ((((i * 97f) + (time * speed)) % 760f) - 60f);
            float y = 150f + ((i * 41f) % 190f);
            DrawSetTransform(new Vector2(x, y), 0f, new Vector2(1f, 0.22f));
            for (int ring = 0; ring < 14; ring++)
            {
                DrawCircle(Vector2.Zero, 130f - (ring * 8f), fog with { A = 0.012f * level });
            }
        }

        DrawSetTransform(Vector2.Zero, 0f, Vector2.One);
    }

    private void DrawHeat()
    {
        DrawRect(new Rect2(Vector2.Zero, picture), new Color(1f, 0.78f, 0.45f, 0.07f * level));
        for (int row = 0; row < 7; row++)
        {
            float y = 205f + (row * 17f);
            Vector2[] points = new Vector2[41];
            for (int i = 0; i < points.Length; i++)
            {
                float x = i * 16f;
                points[i] = new Vector2(x, y + (MathF.Sin((x * 0.045f) + (time * 1.6f) + row) * 1.6f));
            }

            DrawPolyline(points, new Color(1f, 0.95f, 0.8f, 0.07f * level), 1f);
        }
    }

    private void DrawClouds(float strength)
    {
        Color lid = new(0.1f, 0.12f, 0.17f);
        int steps = 22;
        float height = 150f / steps;
        for (int i = 0; i < steps; i++)
        {
            float density = strength * level * (1f - (i / (float)steps)) * 0.75f;
            DrawRect(new Rect2(0f, i * height, picture.X, height + 1f), lid with { A = density });
        }
    }
}
