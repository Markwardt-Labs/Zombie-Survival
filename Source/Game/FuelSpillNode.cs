namespace Markwardt.ZombieSurvival;

/// <summary>A leak of fuel on the road: the dark rainbow puddle and its tipped can, the flames over it while it burns and the scorch left after. A faint heat of film shimmer shows on the wet puddle.</summary>
public sealed partial class FuelSpillNode : Node2D
{
    private readonly GameWorld world;

    private readonly Sprite2D puddle = new() { ZIndex = -1 };

    private readonly Sprite2D can = new() { Centered = false };

    private readonly Flames flames;

    // Drawn with its own light, so the film still catches the eye in the dark.
    private readonly Node2D glint = new() { Material = new CanvasItemMaterial { LightMode = CanvasItemMaterial.LightModeEnum.Unshaded } };

    private float age;

    public FuelSpillNode(GameWorld world, FuelSpill spill)
    {
        this.world = world;
        Spill = spill;
        Name = $"FuelSpill{spill.Id}";
        Position = spill.Position;
        flames = new Flames(this);
        can.Position = (spill.Can - spill.Position) + new Vector2(-HazardArt.CanWidth / 2f, -HazardArt.CanHeight + 1f);
        can.FlipH = spill.Can.X < spill.Position.X;
        AddChild(puddle);
        AddChild(can);
        AddChild(glint);
        AddChild(flames);
        glint.Draw += DrawGlint;
        age = spill.Seed % 13 * 0.3f;
        Refresh();
    }

    public FuelSpill Spill { get; }

    private bool Burning => world.StreetHazards.Burning.ContainsKey(Spill.Id);

    public override void _Process(double delta)
    {
        age += (float)delta;
        Refresh();
        flames.Step((float)delta, Burning ? world.StreetHazards.Burning[Spill.Id] : 0f);
        glint.QueueRedraw();
    }

    private void Refresh()
    {
        bool burnt = !world.StreetHazards.Wet(Spill.Id);
        puddle.Texture = HazardArt.Spill(Spill.Radius, Spill.Seed, burnt);
        can.Texture = HazardArt.Can(world.StreetHazards.Drained(Spill.Id), burnt);
    }

    // The film keeps a dim shine of its own, and a brighter glint crosses it slowly.
    private void DrawGlint()
    {
        if (!world.StreetHazards.Wet(Spill.Id))
        {
            return;
        }

        float depth = Spill.Radius * StreetHazardRules.SpillSquash;
        for (int i = 0; i < 18; i++)
        {
            float angle = FigureMath.Hash(Spill.Seed, i, 31) * MathF.Tau;
            float reach = 0.35f + (FigureMath.Hash(Spill.Seed, i, 32) * 0.55f);
            Color film = (i % 3) switch
            {
                0 => new Color(0.65f, 0.35f, 0.75f, 0.3f),
                1 => new Color(0.25f, 0.62f, 0.75f, 0.3f),
                _ => new Color(0.75f, 0.68f, 0.3f, 0.26f),
            };
            glint.DrawRect(new Rect2((int)(MathF.Cos(angle) * reach * Spill.Radius), (int)(MathF.Sin(angle) * reach * depth), 3, 1), film);
        }

        float sweep = age * 0.22f % 1.6f;
        if (sweep < 1f)
        {
            float x = (sweep - 0.5f) * Spill.Radius * 1.4f;
            float y = MathF.Sin(sweep * MathF.PI) * -Spill.Radius * 0.1f;
            float alpha = 0.55f * MathF.Sin(sweep * MathF.PI);
            glint.DrawRect(new Rect2((int)x, (int)y, 5, 1), new Color(0.8f, 0.9f, 1f, alpha));
            glint.DrawRect(new Rect2((int)x + 2, (int)y + 1, 2, 1), new Color(0.9f, 0.7f, 1f, alpha));
        }
    }

    /// <summary>The fire over a burning puddle, with its light on the road and the smoke that rises from it.</summary>
    private sealed partial class Flames : Node2D
    {
        private readonly FuelSpillNode owner;

        private readonly PointLight2D light = new() { Texture = LightTextures.Radial, TextureScale = 2.6f, Color = new Color(1f, 0.55f, 0.2f), Position = new Vector2(0f, -12f), Enabled = false };

        private float burn;

        private float left;

        public Flames(FuelSpillNode owner)
        {
            this.owner = owner;
            Material = new CanvasItemMaterial { LightMode = CanvasItemMaterial.LightModeEnum.Unshaded };
            AddChild(light);
        }

        public void Step(float dt, float seconds)
        {
            left = seconds;
            burn = seconds > 0f ? burn + dt : 0f;
            light.Enabled = seconds > 0f;
            if (seconds > 0f)
            {
                float flicker = GameSettings.Current.ReduceFlashing ? 0f : (0.12f * MathF.Sin(burn * 17f)) + (0.08f * MathF.Sin(burn * 29f));
                light.Energy = (1.35f + flicker) * Math.Min(1f, seconds / 2f);
            }

            QueueRedraw();
        }

        public override void _Draw()
        {
            if (left <= 0f)
            {
                return;
            }

            FuelSpill spill = owner.Spill;
            float fade = Math.Min(1f, left / 2.5f);
            float radius = spill.Radius;
            float depth = radius * StreetHazardRules.SpillSquash;
            float damp = FireLight.RainShrink(FireLight.Damp);
            Oval(Vector2.Zero, radius * 1.1f, depth * 1.1f, new Color(1f, 0.45f, 0.08f, 0.14f * fade));
            Oval(Vector2.Zero, radius * 0.8f, depth * 0.8f, new Color(1f, 0.5f, 0.1f, 0.16f * fade));

            // Smoke first, so the flames stand in front of it.
            for (int i = 0; i < 12; i++)
            {
                float rise = ((burn * 0.45f) + FigureMath.Hash(spill.Seed, i, 21)) % 1f;
                float x = ((FigureMath.Hash(spill.Seed, i, 22) - 0.5f) * radius * 1.5f) + (rise * 16f);
                float size = 5f + (rise * 11f);
                DrawRect(new Rect2((int)(x - (size / 2f)), (int)(-18f - (rise * 52f)), (int)size, (int)(size * 0.8f)), new Color(0.1f, 0.09f, 0.1f, 0.42f * (1f - rise) * fade));
            }

            // Tongues from the back of the puddle to its front, tallest in the middle.
            int count = (int)(radius * 0.55f);
            for (int i = 0; i < count; i++)
            {
                float angle = FigureMath.Hash(spill.Seed, i, 23) * MathF.Tau;
                float reach = MathF.Sqrt((i + 0.5f) / count);
                float x = MathF.Cos(angle) * reach * radius * 0.92f;
                float y = MathF.Sin(angle) * reach * depth * 0.9f;
                float flicker = 0.7f + (0.3f * MathF.Sin((burn * (9f + (i % 5))) + (i * 2.1f)));
                float height = (9f + (FigureMath.Hash(spill.Seed, i, 24) * 17f)) * (1.15f - (reach * 0.4f)) * flicker * fade * damp * Math.Min(1f, 0.3f + (burn * 2f));
                int width = 4 + (int)(FigureMath.Hash(spill.Seed, i, 25) * 4f);
                Tongue(x, y, height, width, burn + i);
            }

            // The first catch is a ball of fire that is gone in half a second.
            if (burn < 0.5f)
            {
                float t = burn / 0.5f;
                float size = radius * (0.4f + (t * 0.7f));
                Vector2 heart = new(0f, -size * 0.6f);
                Oval(heart, size, size * 0.75f, new Color(0.9f, 0.3f, 0.06f, 0.7f * (1f - t)));
                Oval(heart + new Vector2(-size * 0.2f, -size * 0.1f), size * 0.7f, size * 0.55f, new Color(1f, 0.6f, 0.1f, 0.85f * (1f - t)));
                Oval(heart + new Vector2(size * 0.1f, size * 0.05f), size * 0.4f, size * 0.3f, new Color(1f, 0.93f, 0.6f, 0.95f * (1f - t)));
            }

            // Embers.
            for (int i = 0; i < 9; i++)
            {
                float rise = ((burn * (0.7f + (i * 0.05f))) + FigureMath.Hash(spill.Seed, i, 26)) % 1f;
                float x = ((FigureMath.Hash(spill.Seed, i, 27) - 0.5f) * radius * 1.7f) + (MathF.Sin((burn * 3f) + i) * 4f);
                DrawRect(new Rect2((int)x, (int)(-8f - (rise * 40f)), 1, 2), new Color(1f, 0.78f, 0.3f, (1f - rise) * fade));
            }
        }

        // A filled oval of whole pixel rows.
        private void Oval(Vector2 center, float halfWidth, float halfHeight, Color color)
        {
            for (int y = (int)-halfHeight; y < halfHeight; y += 2)
            {
                float across = halfWidth * MathF.Sqrt(Math.Max(0f, 1f - ((y + 1f) * (y + 1f) / (halfHeight * halfHeight))));
                DrawRect(new Rect2((int)(center.X - across), (int)center.Y + y, (int)(across * 2f), 2), color);
            }
        }

        private void Tongue(float x, float y, float height, int width, float time)
        {
            int rows = Math.Max(2, (int)(height / 2f));
            for (int row = 0; row < rows; row++)
            {
                float up = row / (float)rows;
                float w = Math.Max(1f, width * (1f - (up * up)));
                float lean = MathF.Sin((time * 7f) - (up * 4f)) * up * 3f;
                float top = y - ((row + 1) * 2f);
                DrawRect(new Rect2((int)(x + lean - (w / 2f)), (int)top, (int)MathF.Ceiling(w), 2), new Color(0.92f, 0.26f + (up * 0.1f), 0.05f, 0.9f - (up * 0.35f)));
                if (up < 0.62f && w > 2f)
                {
                    DrawRect(new Rect2((int)(x + lean - (w / 4f)), (int)top, (int)Math.Max(1f, w / 2f), 2), new Color(1f, 0.64f, 0.1f, 0.95f));
                }

                if (up < 0.3f && w > 3f)
                {
                    DrawRect(new Rect2((int)(x + lean) - 1, (int)top, 2, 2), new Color(1f, 0.93f, 0.55f));
                }
            }
        }
    }
}
