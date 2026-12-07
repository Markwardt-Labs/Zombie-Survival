namespace Markwardt.ZombieSurvival;

/// <summary>The animated night street behind the main menu: dim buildings, a survivor and shambling zombies.</summary>
public partial class MenuBackdrop : Control
{
    private readonly List<(Texture2D Texture, Vector2 Position)> buildings = [];

    private readonly List<(ActorSprite Sprite, float Speed)> walkers = [];

    private readonly ActorSprite hero = new();

    private SurvivorLook look;

    public MenuBackdrop(SurvivorLook look)
    {
        this.look = look;
        SetAnchorsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Ignore;
        TextureFilter = TextureFilterEnum.Nearest;
        BuildingType[] types = [BuildingType.House, BuildingType.Diner, BuildingType.Apartments, BuildingType.Church, BuildingType.Pharmacy, BuildingType.Office, BuildingType.Bar];
        float x = -20;
        for (int i = 0; i < types.Length && x < 660; i++)
        {
            BuildingInfo info = new()
            {
                Id = 1000 + i,
                Type = types[i],
                Seed = 4000 + (i * 37),
                Width = Math.Clamp(BuildingSizes.Range(types[i]).X + 20, 120, 320),
                Ruin = 2,
                CenterX = 0,
                Infestation = Infestation.Empty,
                Street = 0,
            };
            FacadeInfo facade = ArtLibrary.Facade(info);
            buildings.Add((facade.Texture, new Vector2(x, 262 - facade.Texture.GetHeight())));
            x += facade.Texture.GetWidth() + 6;
        }

        hero.Position = new Vector2(500, 318);
        AddChild(hero);
        hero.SetFrames(ArtLibrary.Survivor(look, WeaponStyle.None));
        hero.Face(false);
        for (int i = 0; i < 5; i++)
        {
            ActorSprite zombie = new();
            zombie.SetFrames(ArtLibrary.Zombie(i == 3 ? ZombieKind.Brute : i == 1 ? ZombieKind.Runner : ZombieKind.Walker, i));
            zombie.Position = new Vector2(-80 - (i * 70), 296 + ((i * 17) % 40));
            zombie.Play(AnimClip.Walk);
            walkers.Add((zombie, 14f + (i * 4f)));
            AddChild(zombie);
        }
    }

    /// <summary>Changes the survivor shown.</summary>
    public void SetLook(SurvivorLook newLook)
    {
        look = newLook;
        hero.SetFrames(ArtLibrary.Survivor(look, WeaponStyle.None));
    }

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        hero.Step(dt);
        hero.Play(AnimClip.Idle);
        for (int i = 0; i < walkers.Count; i++)
        {
            (ActorSprite sprite, float speed) = walkers[i];
            sprite.Step(dt);
            sprite.Position += new Vector2(speed * dt, 0);
            sprite.Face(true);
            if (sprite.Position.X > 420)
            {
                sprite.Position = new Vector2(-60 - (i * 40), sprite.Position.Y);
            }
        }
    }

    public override void _Draw()
    {
        GroundSet ground = ArtLibrary.Ground;
        DrawRect(new Rect2(0, 0, 640, 360), new Color(0.07f, 0.06f, 0.11f));
        SkyLayers sky = ground.Skies[(int)SkyPhase.Dusk];
        DrawTextureRect(sky.Backdrop, new Rect2(0, 0, 640, 200), false);
        DrawTextureRect(sky.Clouds, new Rect2(0, 0, 640, 200), false);
        foreach (Texture2D layer in sky.Skyline)
        {
            DrawTextureRect(layer, new Rect2(0, 0, 640, 200), false);
        }

        foreach ((Texture2D texture, Vector2 position) in buildings)
        {
            DrawTexture(texture, position, new Color(0.62f, 0.6f, 0.75f));
        }

        DrawTextureRect(ground.Sidewalk, new Rect2(0, 262, 640, 30), true, new Color(0.7f, 0.7f, 0.8f));
        DrawTextureRect(ground.Curb, new Rect2(0, 292, 640, 12), true, new Color(0.7f, 0.7f, 0.8f));
        DrawTextureRect(ground.Asphalt, new Rect2(0, 304, 640, 56), true, new Color(0.75f, 0.75f, 0.85f));
        DrawRect(new Rect2(0, 0, 640, 360), new Color(0.02f, 0.01f, 0.05f, 0.35f));
    }
}
