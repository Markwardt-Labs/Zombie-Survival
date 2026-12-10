namespace Markwardt.ZombieSurvival;

public sealed partial class ActorSprite
{
    private static readonly float weatherSeconds = 0.5f;

    private Func<WorldEventKind>? sky;

    private (SurvivorLook Look, WeaponStyle Weapon, int Width, int Code)? person;

    private WorldEventKind wornFor = WorldEventKind.None;

    private float skyTimer;

    private DrawLayer? umbrella;

    private int umbrellaColor = -1;

    private float umbrellaClock;

    /// <summary>Gets the weather the figure is dressed for, none when it goes as it is.</summary>
    public WorldEventKind DressedFor => wornFor;

    /// <summary>Gets whether the figure holds an umbrella up right now.</summary>
    public bool UnderUmbrella => umbrella is { Visible: true };

    /// <summary>Makes the person this figure shows dress for the weather over them (see <see cref="WeatherWearRules"/>). Give the weather over the figure: none while it is under a roof.</summary>
    public void FollowWeather(Func<WorldEventKind> over)
    {
        sky = over;
        skyTimer = 0f;
        KeepWeather(0f);
    }

    /// <summary>Returns the look as the figure wears it now, for pictures painted apart from the sheet.</summary>
    public SurvivorLook Worn(SurvivorLook look)
        => WeatherWearRules.Dress(look, wornFor, person is { Weapon: WeaponStyle.None });

    private void KeepWeather(float delta)
    {
        if (sky == null)
        {
            return;
        }

        if (umbrella is { Visible: true })
        {
            umbrellaClock += delta;
            umbrella.QueueRedraw();
        }

        skyTimer -= delta;
        if (skyTimer > 0f)
        {
            return;
        }

        skyTimer = weatherSeconds;
        WorldEventKind now = sky();
        if (now == wornFor)
        {
            return;
        }

        wornFor = now;
        if (person is { } who)
        {
            ShowSurvivor(who.Look, who.Weapon, who.Width, who.Code);
        }
    }

    // Held up only by someone standing or walking with nothing else to do with their hands.
    private void ShowUmbrella()
    {
        bool up = umbrellaColor >= 0 && frames != null && poseFrames == null && carryFrames == null && Clip is AnimClip.Idle or AnimClip.Walk;
        if (up && umbrella == null)
        {
            umbrella = new DrawLayer(PaintUmbrella, 0);
            pose.AddChild(umbrella);
        }

        if (umbrella != null)
        {
            umbrella.Visible = up;
        }
    }

    private void SetUmbrella(SurvivorLook look, WeaponStyle weapon)
    {
        umbrellaColor = WeatherWearRules.Umbrella(look, wornFor, weapon == WeaponStyle.None);
        umbrella?.QueueRedraw();
        ShowUmbrella();
    }

    private void PaintUmbrella(DrawLayer layer)
        => UmbrellaArt.Draw(layer, BodyHeight, FacingRight ? 1f : -1f, umbrellaClock, umbrellaColor);
}
