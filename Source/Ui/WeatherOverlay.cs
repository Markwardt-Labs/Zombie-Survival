namespace Markwardt.ZombieSurvival;

/// <summary>The sky and air of the weather events, drawn over the picture under the vignette. The washes, the shimmer lines, the storm lid and the fog that thickens toward the screen edges belong to the screen; the flakes, leaves, paper, dust, ash, wisps, fog banks and dust devils stay in the world where they drift and the camera passes them as it passes the ground (<see cref="WeatherParticles"/>). Weather: banks of fog that drift, the shimmer, rising wisps, dust devils and warm wash of a heatwave, the dark lid of storm clouds, the pale wash and flakes of a cold snap, leaves and paper in a windstorm, blown dust and a dust devil in a dust storm and ash under a smoke pall (<see cref="WeatherParticles"/>). Everything moves smoothly and nothing flashes. The scene tint of <see cref="LightRig"/> does the rest.</summary>
public sealed partial class WeatherOverlay : Control
{
    private static readonly Vector2 picture = new(640f, 360f);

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

    /// <summary>Gets or sets the top left of the camera in the zone, which the sprites of the weather are drawn relative to so they stay in place in the world while the player walks.</summary>
    public Vector2 View { get; set; }

    /// <summary>Gets or sets how thick the fog is here compared with the common value of one (see WeatherRules.FogDensity).</summary>
    public float FogScale { get; set; } = 1f;

    /// <summary>Gets or sets whether the sprites stand still in time, for automated runs.</summary>
    public bool DebugFreeze { get; set; }

    /// <summary>Gets how strongly the weather shows now, from zero to one.</summary>
    public float Level => level;

    /// <summary>Gets the weather being drawn.</summary>
    public WorldEventKind Kind => kind;

    /// <summary>Sets the weather to show and how strongly; zero fades it out. The strength eases there, unless <see cref="Snap"/> is called.</summary>
    public void Set(WorldEventKind weather, float strength)
    {
        if (strength > 0f && weather != kind)
        {
            kind = weather;
            level = 0f;
            WeatherArt.Prepare(kind);
        }

        target = strength;
    }

    /// <summary>Shows the weather at the strength it was set to at once, as when the player arrives in another zone.</summary>
    public void Snap()
    {
        level = target;
        Visible = level > 0.01f && kind != WorldEventKind.None;
        QueueRedraw();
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

        if (!DebugFreeze)
        {
            time += dt;
        }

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
                DrawDevil(0.6f);
                DrawSprites(0.5f);
                break;
            case WorldEventKind.Storm or WorldEventKind.Thunderstorm or WorldEventKind.Hail:
                DrawClouds(kind == WorldEventKind.Thunderstorm ? 0.34f : kind == WorldEventKind.Hail ? 0.2f : 0.22f);
                break;
            case WorldEventKind.ColdSnap:
                DrawRect(new Rect2(Vector2.Zero, picture), new Color(0.8f, 0.9f, 1f, 0.07f * level));
                DrawSprites(0.9f);
                break;
            case WorldEventKind.Windstorm:
                DrawSprites(1f);
                break;
            case WorldEventKind.DustStorm:
                DrawRect(new Rect2(Vector2.Zero, picture), new Color(0.78f, 0.6f, 0.34f, 0.1f * level));
                DrawSprites(0.8f);
                DrawDevil(1f);
                break;
            case WorldEventKind.SmokePall:
                DrawRect(new Rect2(Vector2.Zero, picture), new Color(0.42f, 0.3f, 0.2f, 0.1f * level));
                DrawSprites(0.8f);
                break;
        }
    }

    // The plain sprites of the weather: each is a pure function of the clock, so a frame only places a few dozen textures.
    private void DrawSprites(float alpha)
    {
        float keep = FogLight(light);
        foreach (ParticleSpec spec in WeatherParticles.Of(kind))
        {
            if (spec.Sprite is WeatherSprite.Bank)
            {
                continue;
            }

            int frame = WeatherParticles.Frames(spec.Sprite) > 1 ? (int)((time * 4f) + (spec.Phase * 2f)) % 2 : 0;
            Vector2 at = WeatherParticles.PositionAt(spec, time, View);
            float fade = spec.Sprite == WeatherSprite.Wisp ? 0.5f + (0.5f * MathF.Sin((time * 0.8f) + spec.Phase)) : 1f;
            float a = spec.Sprite == WeatherSprite.Wisp ? 0.28f : 0.9f;
            DrawTexture(WeatherArt.Texture(WeatherArt.Key(spec.Sprite, spec.Variant, frame)), at, new Color(keep, keep, keep, a * fade * alpha * level));
        }
    }

    // A dust devil: grains turning around a column that crosses the world and fades in and out over its life.
    private void DrawDevil(float weight)
    {
        float strength = DustDevil.Strength(time) * weight;
        if (strength <= 0.02f)
        {
            return;
        }

        float keep = FogLight(light);
        for (int i = 0; i < DustDevil.Grains; i++)
        {
            Texture2D grain = WeatherArt.Texture(WeatherArt.Key(WeatherSprite.Mote, i % 2));
            DrawTexture(grain, DustDevil.Grain(i, time, View), new Color(keep, keep, keep, strength * 0.9f * level));
        }
    }

    private void DrawFog()
    {
        float keep = FogLight(light);
        Color fog = new(0.78f * keep, 0.82f * keep, 0.86f * keep);
        float thick = Math.Clamp(FogScale, 0.5f, 1.8f);
        DrawRect(new Rect2(Vector2.Zero, picture), fog with { A = Math.Min(0.5f, 0.2f * level * thick) });
        float side = picture.X * 0.36f;
        float top = picture.Y * 0.36f;
        Color edge = fog with { A = Math.Min(0.7f, 0.34f * level * thick) };
        Color clear = fog with { A = 0f };
        DrawPolygon([new Vector2(0f, 0f), new Vector2(side, 0f), new Vector2(side, picture.Y), new Vector2(0f, picture.Y)], [edge, clear, clear, edge]);
        DrawPolygon([new Vector2(picture.X - side, 0f), new Vector2(picture.X, 0f), new Vector2(picture.X, picture.Y), new Vector2(picture.X - side, picture.Y)], [clear, edge, edge, clear]);
        Color lid = fog with { A = Math.Min(0.5f, 0.2f * level * thick) };
        DrawPolygon([new Vector2(0f, 0f), new Vector2(picture.X, 0f), new Vector2(picture.X, top), new Vector2(0f, top)], [lid, lid, clear, clear]);
        DrawPolygon([new Vector2(0f, picture.Y - top), new Vector2(picture.X, picture.Y - top), new Vector2(picture.X, picture.Y), new Vector2(0f, picture.Y)], [clear, clear, lid, lid]);
        foreach (ParticleSpec bank in WeatherParticles.Of(WorldEventKind.Fog))
        {
            Vector2 at = WeatherParticles.PositionAt(bank, time, View);
            float width = 190f + ((bank.Variant + 1) * 60f);
            Texture2D texture = WeatherArt.Texture(WeatherArt.Key(WeatherSprite.Bank, bank.Variant));
            DrawTextureRect(texture, new Rect2(at - new Vector2(width / 2f, 0f), new Vector2(width, 54f)), false, fog with { A = Math.Min(0.7f, 0.34f * level * thick) });
        }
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
