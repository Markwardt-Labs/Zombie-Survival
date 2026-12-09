namespace Markwardt.ZombieSurvival;

public sealed partial class WorldScene
{
    // The layer of the figures that must stand in front of the pavement, for a scene that has one.
    private DrawLayer? front;

    // The way the looters run, 1 to the right.
    private int looterWay = 1;

    /// <summary>The seconds the vehicles of a convoy take to cross the street.</summary>
    private static readonly float convoyPass = 14f;

    // Sorts the running looters on a line of the road in front of whatever stands on the pavement, while the broken shop front stays at the facade. The line and the way are the ones the props of the street hide least.
    private void AddFront((float Y, int Way) run)
    {
        YSortEnabled = true;
        looterWay = run.Way;
        front = new DrawLayer(PaintFront, 1) { Position = new Vector2(0f, run.Y - WorldSceneRules.YOf(SceneAnchor.Facade)) };
        AddChild(front);
    }

    private void ShowFront(bool shown)
    {
        if (front != null)
        {
            front.Visible = shown;
        }
    }

    private void PaintFront(DrawLayer layer)
        => PaintLooters(layer, Math.Clamp((seconds - age) / 1.5f, 0f, 1f), 0f);

    // The shapes of the four seventeenth round scenes, drawn from rects and lines like the tenth. Returns whether the kind is one of them.
    private bool PaintSeventeenth(DrawLayer layer)
    {
        float fade = Math.Clamp((seconds - age) / 1.5f, 0f, 1f);
        switch (kind)
        {
            case WorldSceneKind.ConvoyPass:
                PaintConvoy(layer, fade);
                return true;
            case WorldSceneKind.FlareHang:
                PaintFlare(layer, fade);
                return true;
            case WorldSceneKind.SurgeLamps:
                PaintSurge(layer, fade);
                return true;
            case WorldSceneKind.RaidSmash:
                PaintRaid(layer, fade);
                return true;
            default:
                return false;
        }
    }

    // An army column rolling by along the road: a jeep and two covered trucks with dust behind them, then the ruts and a ration crate that fell off the last one.
    private void PaintConvoy(DrawLayer layer, float fade)
    {
        Color olive = new(0.3f, 0.34f, 0.22f);
        float travel = Math.Clamp(age / convoyPass, 0f, 1f);
        float lead = -330f + (travel * 900f);
        for (int rut = 0; rut < 2; rut++)
        {
            float to = Math.Min(lead, 330f);
            if (to > -330f)
            {
                layer.DrawRect(new Rect2(-330f, -4f + (rut * 5f), to + 330f, 1), WithAlpha(new Color(0.1f, 0.09f, 0.08f), 0.4f * fade));
            }
        }

        (float Gap, float Length, bool Jeep)[] column = [(0f, 62f, true), (110f, 116f, false), (254f, 116f, false)];
        foreach ((float gap, float length, bool jeep) in column)
        {
            float nose = lead - gap;
            if (nose < -340f || nose - length > 340f)
            {
                continue;
            }

            float bounce = MathF.Sin((age * 14f) + gap) > 0.6f ? 1f : 0f;
            float top = jeep ? -34f : -52f;
            layer.DrawRect(new Rect2(nose - length - 1f, top - bounce - 1f, length + 2f, -top - 10f), new Color(0.07f, 0.07f, 0.08f));
            layer.DrawRect(new Rect2(nose - length, top - bounce, length, -top - 12f), olive);
            layer.DrawRect(new Rect2(nose - length, top - bounce, length, 3), olive.Lightened(0.18f));
            layer.DrawRect(new Rect2(nose - length, -15f, length, 3), olive.Darkened(0.35f));
            if (!jeep)
            {
                layer.DrawRect(new Rect2(nose - length + 3f, top + 3f - bounce, length - 40f, -top - 18f), new Color(0.44f, 0.46f, 0.33f));
                for (int rib = 0; rib < 5; rib++)
                {
                    layer.DrawRect(new Rect2(nose - length + 8f + (rib * ((length - 48f) / 4f)), top + 3f - bounce, 2, -top - 18f), olive.Darkened(0.25f));
                }

                layer.DrawRect(new Rect2(nose - 36f, top - bounce, 36, -top - 12f), olive.Darkened(0.08f));
                layer.DrawRect(new Rect2(nose - 26f, top + 4f - bounce, 22, 14), new Color(0.16f, 0.2f, 0.25f));
                layer.DrawRect(new Rect2(nose - 22f, top + 6f - bounce, 6, 10), new Color(0.62f, 0.48f, 0.38f));
                layer.DrawRect(new Rect2(nose - length + 14f, top + 12f - bounce, 18, 5), new Color(0.85f, 0.83f, 0.72f));
            }
            else
            {
                layer.DrawRect(new Rect2(nose - 32f, top + 4f - bounce, 20, 12), new Color(0.16f, 0.2f, 0.25f));
                layer.DrawRect(new Rect2(nose - 28f, top + 6f - bounce, 6, 9), new Color(0.62f, 0.48f, 0.38f));
                layer.DrawRect(new Rect2(nose - 52f, top - 8f - bounce, 2, 8), olive.Darkened(0.4f));
                layer.DrawRect(new Rect2(nose - 52f, top - 12f - bounce, 8, 4), new Color(0.78f, 0.2f, 0.16f));
            }

            layer.DrawRect(new Rect2(nose - 3f, -22f - bounce, 4, 4), new Color(0.95f, 0.88f, 0.55f));
            foreach (float wheel in new[] { nose - 18f, nose - length + 16f })
            {
                layer.DrawRect(new Rect2(wheel - 8f, -15f, 16, 15), new Color(0.07f, 0.07f, 0.08f));
                layer.DrawRect(new Rect2(wheel - 6f, -17f, 12, 2), new Color(0.07f, 0.07f, 0.08f));
                layer.DrawRect(new Rect2(wheel - 3f, -10f, 6, 6), new Color(0.42f, 0.42f, 0.44f));
            }

            for (int puff = 0; puff < 6 && travel < 1f; puff++)
            {
                float phase = ((age * 0.9f) + (puff * 0.17f) + (gap * 0.01f)) % 1f;
                Puff(layer, new Vector2(nose - length - (phase * 52f), -8f - (phase * 18f)), 6f + (phase * 11f), new Color(0.58f, 0.52f, 0.45f), 0.6f * (1f - phase) * fade);
            }
        }

        if (age > convoyPass - 2f)
        {
            // The ration crate that bounced off the tail of the column: olive planks with a stencil.
            float drop = Math.Clamp((age - (convoyPass - 2f)) / 0.5f, 0f, 1f);
            float y = -(1f - drop) * 14f;
            layer.DrawRect(new Rect2(-37, -33f + y, 28, 19), WithAlpha(new Color(0.07f, 0.07f, 0.08f), fade));
            layer.DrawRect(new Rect2(-36, -32f + y, 26, 17), WithAlpha(new Color(0.4f, 0.44f, 0.27f), fade));
            layer.DrawRect(new Rect2(-36, -32f + y, 26, 3), WithAlpha(new Color(0.55f, 0.6f, 0.4f), fade));
            layer.DrawRect(new Rect2(-36, -22f + y, 26, 2), WithAlpha(new Color(0.2f, 0.22f, 0.14f), fade));
            layer.DrawRect(new Rect2(-30, -28f + y, 14, 4), WithAlpha(new Color(0.9f, 0.86f, 0.72f), fade));
        }
    }

    // The additive glows of the seventeenth round: convoy headlamps, the hanging flare and the swelling street lamps. Returns whether the kind is one of them.
    private bool GlowSeventeenth(DrawLayer layer, Vector2 shift, float edgeShare)
    {
        switch (kind)
        {
            case WorldSceneKind.ConvoyPass:
                GlowConvoy(layer, shift, edgeShare);
                return true;
            case WorldSceneKind.FlareHang:
                GlowFlare(layer, shift, edgeShare);
                return true;
            case WorldSceneKind.SurgeLamps:
                GlowSurge(layer, shift, edgeShare);
                return true;
            case WorldSceneKind.RaidSmash:
                return true;
            default:
                return false;
        }
    }

    private void GlowConvoy(DrawLayer layer, Vector2 shift, float edgeShare)
    {
        float travel = Math.Clamp(age / convoyPass, 0f, 1f);
        if (travel >= 1f)
        {
            return;
        }

        float lead = -330f + (travel * 900f);
        foreach (float gap in new[] { 0f, 110f, 254f })
        {
            Halo(layer, new Vector2(lead - gap + 20f, -20f) + shift, 34f, new Color(1f, 0.92f, 0.6f), 0.55f * edgeShare);
        }
    }

    // A flare that climbs from a roof, opens a small canopy and hangs over the street, swaying down in its own red white light, then dies and falls; its casing smoulders on the pavement afterwards.
    private void PaintFlare(DrawLayer layer, float fade)
    {
        float rise = Math.Clamp(age / 1.4f, 0f, 1f);
        Vector2 at = FlareAt();
        if (age < 1.4f)
        {
            for (int i = 0; i < 8; i++)
            {
                float back = Math.Max(0f, rise - (i * 0.05f));
                Vector2 trail = new(-60f + (back * 60f), 60f - (back * 80f));
                Puff(layer, trail, 2f + (i * 0.4f), new Color(0.75f, 0.72f, 0.7f), 0.5f * (1f - (i / 8f)));
            }
        }
        else if (age < 14.5f)
        {
            layer.DrawRect(new Rect2(MathF.Round(at.X) - 9f, MathF.Round(at.Y) - 18f, 18, 3), new Color(0.92f, 0.9f, 0.88f));
            layer.DrawRect(new Rect2(MathF.Round(at.X) - 6f, MathF.Round(at.Y) - 21f, 12, 3), new Color(0.84f, 0.82f, 0.8f));
            layer.DrawRect(new Rect2(MathF.Round(at.X) - 3f, MathF.Round(at.Y) - 23f, 6, 2), new Color(0.76f, 0.74f, 0.72f));
            layer.DrawLine(new Vector2(MathF.Round(at.X) - 9f, MathF.Round(at.Y) - 15f), at, new Color(0.8f, 0.78f, 0.76f), 1f);
            layer.DrawLine(new Vector2(MathF.Round(at.X) + 9f, MathF.Round(at.Y) - 15f), at, new Color(0.8f, 0.78f, 0.76f), 1f);
            layer.DrawRect(new Rect2(MathF.Round(at.X) - 1f, MathF.Round(at.Y) - 1f, 3, 4), new Color(1f, 0.55f, 0.4f));
            for (int i = 0; i < 6; i++)
            {
                float phase = ((age * 0.5f) + (i / 6f)) % 1f;
                Puff(layer, at + new Vector2((Noise(seed, i) - 0.5f) * 6f, 4f + (phase * 26f)), 2f + (phase * 3f), new Color(0.55f, 0.52f, 0.52f), 0.4f * (1f - phase));
            }
        }
        else if (age < 17f)
        {
            float fall = (age - 14.5f) / 2.5f;
            layer.DrawRect(new Rect2(MathF.Round(at.X) - 1f, MathF.Round(at.Y + (fall * fall * 200f)), 2, 4), new Color(0.6f, 0.25f, 0.2f, 1f - fall));
        }

        if (age > 16.5f)
        {
            // The spent casing on the street, still smoking.
            float smoke = Math.Clamp(1f - ((age - 16.5f) / (seconds - 16.5f)), 0f, 1f);
            Vector2 ground = new(24f, 214f);
            layer.DrawRect(new Rect2(ground.X - 5f, ground.Y - 3f, 10, 3), WithAlpha(new Color(0.55f, 0.18f, 0.14f), fade));
            layer.DrawRect(new Rect2(ground.X - 5f, ground.Y - 3f, 3, 3), WithAlpha(new Color(0.75f, 0.7f, 0.55f), fade));
            for (int i = 0; i < 4; i++)
            {
                float phase = ((age * 0.35f) + (i * 0.25f)) % 1f;
                Puff(layer, ground + new Vector2(Noise(seed, i + 9) * 4f, -4f - (phase * 22f)), 2f + (phase * 4f), new Color(0.6f, 0.58f, 0.58f), 0.45f * (1f - phase) * smoke);
            }
        }
    }

    private Vector2 FlareAt()
    {
        float sway = MathF.Sin(age * 0.9f) * 14f;
        float hang = Math.Clamp((age - 1.4f) / 13f, 0f, 1f);
        return new Vector2(sway, -20f + (hang * 40f));
    }

    private void GlowFlare(DrawLayer layer, Vector2 shift, float edgeShare)
    {
        if (age < 1.4f)
        {
            float rise = age / 1.4f;
            Halo(layer, new Vector2(-60f + (rise * 60f), 60f - (rise * 80f)) + shift, 14f, new Color(1f, 0.6f, 0.4f), 0.7f * edgeShare);
            return;
        }

        if (age < 14.5f)
        {
            // The canopy and the burning head are drawn in the light layer so the night tint does not swallow them.
            Vector2 head = new(MathF.Round(FlareAt().X + shift.X), MathF.Round(FlareAt().Y + shift.Y));
            Color silk = new(0.8f, 0.62f, 0.55f, 0.75f * edgeShare);
            layer.DrawRect(new Rect2(head.X - 9f, head.Y - 18f, 18, 3), silk);
            layer.DrawRect(new Rect2(head.X - 6f, head.Y - 21f, 12, 3), silk);
            layer.DrawRect(new Rect2(head.X - 3f, head.Y - 23f, 6, 2), silk);
            layer.DrawLine(head + new Vector2(-9f, -15f), head, silk, 1f);
            layer.DrawLine(head + new Vector2(9f, -15f), head, silk, 1f);
            layer.DrawRect(new Rect2(head.X - 2f, head.Y - 2f, 5, 6), new Color(1f, 0.92f, 0.85f, edgeShare * (age < 13f ? 1f : 0.4f)));
        }

        float burn = age < 13f ? 1f : Math.Clamp(1f - ((age - 13f) / 1.5f), 0f, 1f);
        float shimmer = reduced ? 1f : 0.92f + (0.08f * MathF.Sin(age * 9f));
        Vector2 at = FlareAt() + shift;
        Halo(layer, at + new Vector2(0f, 2f), 170f, new Color(1f, 0.3f, 0.22f), 0.5f * burn * shimmer * edgeShare);
        Halo(layer, at + new Vector2(0f, 2f), 56f, new Color(1f, 0.75f, 0.62f), 0.7f * burn * shimmer * edgeShare);
        // The red light the flare throws on the fronts and the road below it.
        Halo(layer, new Vector2(at.X, 170f) + new Vector2(0f, 0f), 230f, new Color(1f, 0.28f, 0.2f), 0.3f * burn * shimmer * edgeShare);
        if (age > 16.5f)
        {
            Halo(layer, new Vector2(24f, 211f) + shift, 26f, new Color(1f, 0.35f, 0.2f), 0.8f * Math.Clamp(1f - ((age - 16.5f) / 18f), 0f, 1f) * edgeShare);
        }
    }

    // Three street lamps on the pavement that swell brighter for a couple of seconds as the surge builds, then burst one after another, leaving dark heads, glass on the stones and a thread of smoke.
    private void PaintSurge(DrawLayer layer, float fade)
    {
        foreach (int lamp in new[] { -1, 0, 1 })
        {
            float x = lamp * 70f;
            float popAt = 1.8f + ((lamp + 1) * 0.3f);
            bool burst = age > popAt;
            layer.DrawRect(new Rect2(x - 2f, -58, 4, 58), WithAlpha(new Color(0.1f, 0.1f, 0.12f), fade));
            layer.DrawRect(new Rect2(x - 1f, -58, 2, 58), WithAlpha(new Color(0.34f, 0.35f, 0.38f), fade));
            layer.DrawRect(new Rect2(x - 4f, -4, 8, 4), WithAlpha(new Color(0.18f, 0.18f, 0.2f), fade));
            layer.DrawRect(new Rect2(x - 3f, -64, 8, 6), WithAlpha(new Color(0.12f, 0.12f, 0.14f), fade));
            layer.DrawRect(new Rect2(x - 6f, -62, 11, 5), WithAlpha(new Color(0.2f, 0.2f, 0.23f), fade));
            if (!burst)
            {
                float ramp = Math.Clamp(age / popAt, 0f, 1f);
                layer.DrawRect(new Rect2(x - 5f, -58, 9, 2), WithAlpha(new Color(0.98f, 0.9f, 0.6f).Lerp(new Color(1f, 1f, 0.95f), ramp), fade));
                continue;
            }

            layer.DrawRect(new Rect2(x - 5f, -58, 3, 2), WithAlpha(new Color(0.35f, 0.32f, 0.3f), fade));
            // The scorch the burst left up the head.
            layer.DrawRect(new Rect2(x - 5f, -65, 8, 2), WithAlpha(new Color(0.04f, 0.04f, 0.05f), fade));
            float since = age - popAt;
            if (since < 0.25f && !reduced)
            {
                for (int i = 0; i < 5; i++)
                {
                    float a = Noise(seed + lamp, i) * MathF.Tau;
                    float d = since * 70f;
                    layer.DrawRect(new Rect2(MathF.Round(x - 1f + (MathF.Cos(a) * d)), MathF.Round(-57f + (MathF.Sin(a) * d)), 2, 2), new Color(1f, 0.92f, 0.6f, 1f - (since * 4f)));
                }
            }

            for (int i = 0; i < 7; i++)
            {
                float drop = Math.Clamp(since * 1.5f, 0f, 1f);
                layer.DrawRect(new Rect2(MathF.Round(x - 9f + (Noise(seed + lamp, i + 3) * 18f)), MathF.Round(-56f + (drop * (56f - (i % 3)))), 1, 1), WithAlpha(new Color(0.8f, 0.9f, 0.95f), fade * (drop >= 1f ? 0.8f : 0.6f)));
            }

            for (int i = 0; i < 3; i++)
            {
                float phase = ((age * 0.3f) + (i / 3f)) % 1f;
                Puff(layer, new Vector2(x + (MathF.Sin((age * 0.6f) + i) * 3f), -62f - (phase * 22f)), 1.5f + (phase * 3f), new Color(0.5f, 0.5f, 0.52f), 0.35f * (1f - phase) * fade);
            }
        }
    }

    private void GlowSurge(DrawLayer layer, Vector2 shift, float edgeShare)
    {
        foreach (int lamp in new[] { -1, 0, 1 })
        {
            float popAt = 1.8f + ((lamp + 1) * 0.3f);
            if (age > popAt)
            {
                GlowBurst(layer, shift, edgeShare, lamp, popAt);
                continue;
            }

            float ramp = Math.Clamp(age / popAt, 0f, 1f);
            float swell = reduced ? ramp : ramp * (0.85f + (0.15f * MathF.Sin(age * 7f)));
            Halo(layer, new Vector2(lamp * 70f, -56f) + shift, 24f + (ramp * 56f), new Color(1f, 0.95f, 0.7f), (0.35f + (0.65f * ramp)) * swell * edgeShare);
        }
    }

    // What a burst lamp still gives off: the burnt filament glowing orange with a warm patch on the stones under it, the glass catching that light, and now and then a few sparks dripping from the broken head, dying over the rest of the scene.
    private void GlowBurst(DrawLayer layer, Vector2 shift, float edgeShare, int lamp, float popAt)
    {
        float ember = Math.Clamp(1f - ((age - popAt) / (seconds - popAt)), 0f, 1f);
        float strength = MathF.Sqrt(ember) * edgeShare;
        Vector2 head = new Vector2(lamp * 70f, -57f) + shift;
        Color orange = new(1f, 0.52f, 0.2f);
        Halo(layer, head, 24f, orange, strength);
        Halo(layer, head, 9f, new Color(1f, 0.78f, 0.45f), strength);
        Halo(layer, new Vector2(head.X, shift.Y - 2f), 36f, orange, 0.6f * strength);
        layer.DrawRect(new Rect2(MathF.Round(head.X) - 3f, MathF.Round(head.Y) - 1f, 5, 2), new Color(1f, 0.62f, 0.28f, strength));
        for (int i = 0; i < 4; i++)
        {
            layer.DrawRect(new Rect2(MathF.Round(head.X - 8f + (Noise(seed + lamp, i + 3) * 16f)), MathF.Round(shift.Y - 2f - (i % 2)), 2, 1), new Color(1f, 0.72f, 0.4f, 0.85f * strength));
        }

        // One short fall of sparks about every second and a half, each lamp on its own beat: well under three flashes a second.
        float beat = ((age - popAt) * 0.65f) + (Noise(seed, lamp + 21) * 1f);
        float phase = beat - MathF.Floor(beat);
        if (reduced || phase > 0.45f || ember < 0.15f)
        {
            return;
        }

        int shower = (int)beat;
        Halo(layer, head, 18f, new Color(1f, 0.9f, 0.6f), (1f - (phase / 0.45f)) * 0.8f * edgeShare);
        for (int i = 0; i < 6; i++)
        {
            float aside = (Noise(seed + shower, i + lamp + 7) - 0.5f) * 26f;
            float fall = phase / 0.45f;
            Vector2 at = head + new Vector2(aside * fall, (fall * fall * 52f) - (Noise(seed + shower, i) * 8f * fall));
            layer.DrawRect(new Rect2(MathF.Round(at.X), MathF.Round(at.Y), 1, 2), new Color(1f, 0.85f - (0.35f * fall), 0.35f, (1f - (fall * 0.6f)) * edgeShare));
        }
    }

    // A shop front with its shutter wrenched off, three looters running out with crates and a crowbar, and what they dropped.
    private void PaintRaid(DrawLayer layer, float fade)
    {
        Color dark = new(0.14f, 0.13f, 0.15f);
        layer.DrawRect(new Rect2(-26, -42, 52, 42), WithAlpha(new Color(0.05f, 0.05f, 0.07f), 0.85f * fade));
        layer.DrawRect(new Rect2(-30, -46, 60, 4), WithAlpha(new Color(0.32f, 0.3f, 0.3f), fade));
        layer.DrawRect(new Rect2(-30, -46, 4, 46), WithAlpha(new Color(0.32f, 0.3f, 0.3f), fade));
        layer.DrawRect(new Rect2(26, -46, 4, 46), WithAlpha(new Color(0.32f, 0.3f, 0.3f), fade));
        layer.DrawLine(new Vector2(-26f, -40f), new Vector2(-10f, -8f), WithAlpha(new Color(0.55f, 0.55f, 0.58f), fade), 4f);
        layer.DrawLine(new Vector2(-10f, -8f), new Vector2(2f, -3f), WithAlpha(new Color(0.42f, 0.42f, 0.45f), fade), 4f);
        for (int i = 0; i < 6; i++)
        {
            layer.DrawRect(new Rect2(MathF.Round(-22f + (Noise(seed, i) * 44f)), -2f - (i % 2), 2, 1), WithAlpha(new Color(0.8f, 0.9f, 0.95f), fade * 0.8f));
        }

        if (age > 2f)
        {
            // What fell out of the bags in the rush: a split crate and a few tins.
            float drop = Math.Clamp((age - 2f) / 0.4f, 0f, 1f);
            float y = -(1f - drop) * 8f;
            layer.DrawRect(new Rect2(-18f, -10f + y, 18, 10), WithAlpha(new Color(0.5f, 0.38f, 0.22f), fade));
            layer.DrawRect(new Rect2(-18f, -10f + y, 18, 3), WithAlpha(new Color(0.64f, 0.5f, 0.3f), fade));
            layer.DrawRect(new Rect2(2f, -4f + y, 5, 4), WithAlpha(new Color(0.7f, 0.2f, 0.18f), fade));
            layer.DrawRect(new Rect2(9f, -3f + y, 5, 3), WithAlpha(new Color(0.8f, 0.7f, 0.25f), fade));
            layer.DrawRect(new Rect2(17f, -4f + y, 4, 4), WithAlpha(new Color(0.75f, 0.78f, 0.8f), fade));
        }
    }

    // Draws the three looters running with their loot, shifted down to a line in front of the pavement.
    private void PaintLooters(DrawLayer layer, float fade, float lower)
    {
        Color dark = new(0.14f, 0.13f, 0.15f);
        for (int looter = 0; looter < 3; looter++)
        {
            float start = looter * 0.8f;
            float t = age - start;
            if (t < 0f || t > 7f)
            {
                continue;
            }

            float x = looterWay * (-6f + (looter * 4f) + (t * 70f));
            float step = ((int)(age * 7f) + looter) % 2 == 0 ? 2f : -2f;
            float y = lower + (step > 0f ? -1f : 0f);
            Color jacket = looter == 0 ? new Color(0.55f, 0.2f, 0.18f) : looter == 1 ? new Color(0.34f, 0.4f, 0.24f) : new Color(0.22f, 0.32f, 0.5f);
            layer.DrawRect(new Rect2(x - 6f, y - 41f, 12, 30), WithAlpha(dark, fade));
            layer.DrawRect(new Rect2(x - 5f, y - 28f, 10, 16), WithAlpha(jacket, fade));
            layer.DrawRect(new Rect2(x - 5f, y - 28f, 10, 3), WithAlpha(jacket.Lightened(0.2f), fade));
            layer.DrawRect(new Rect2(x - 3f, y - 38f, 7, 9), WithAlpha(new Color(0.78f, 0.6f, 0.48f), fade));
            layer.DrawRect(new Rect2(x - 4f, y - 40f, 8, 4), WithAlpha(new Color(0.12f, 0.1f, 0.1f), fade));
            layer.DrawRect(new Rect2(x - 3f, y - 33f, 7, 3), WithAlpha(dark, fade));
            layer.DrawRect(new Rect2(x - 4f + step, y - 13f, 4, 13), WithAlpha(new Color(0.18f, 0.2f, 0.26f), fade));
            layer.DrawRect(new Rect2(x + 1f - step, y - 13f, 4, 13), WithAlpha(new Color(0.16f, 0.17f, 0.22f), fade));
            if (looter == 0)
            {
                layer.DrawLine(new Vector2(x + (looterWay * 4f), y - 24f), new Vector2(x + (looterWay * 16f), y - 36f), WithAlpha(new Color(0.6f, 0.6f, 0.64f), fade), 2f);
            }
            else
            {
                layer.DrawRect(new Rect2(x - 8f, y - 46f, 17, 12), WithAlpha(dark, fade));
                layer.DrawRect(new Rect2(x - 7f, y - 45f, 15, 10), WithAlpha(new Color(0.55f, 0.42f, 0.24f), fade));
                layer.DrawRect(new Rect2(x - 7f, y - 45f, 15, 3), WithAlpha(new Color(0.7f, 0.55f, 0.32f), fade));
            }

            if (t < 4f)
            {
                Puff(layer, new Vector2(x - (looterWay * 14f), lower - 4f), 3f + t, new Color(0.55f, 0.5f, 0.46f), 0.5f * (1f - (t / 4f)) * fade);
            }
        }
    }
}
