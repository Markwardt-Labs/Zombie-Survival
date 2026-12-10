namespace Markwardt.ZombieSurvival;

public sealed partial class ActorSprite
{
    private static readonly float weatherSeconds = 0.5f;

    private Func<WorldEventKind>? sky;

    private (SurvivorLook Look, WeaponStyle Weapon, int Width, int Code)? person;

    private WorldEventKind wornFor = WorldEventKind.None;

    private float skyTimer;

    private DrawLayer? umbrella;

    private WeaponStyle[] spares = [];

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

    /// <summary>Names the other weapons the person takes up, so every weather paints them along with the one in hand and none is ever shown on the picture of another.</summary>
    public void KeepReady(params WeaponStyle[] weapons)
    {
        spares = weapons;
        PrepareDressed(wornFor);
    }

    // Starts painting every sheet the person needs in a weather; true once all are there.
    private bool PrepareDressed(WorldEventKind weather)
    {
        if (person is not { } who)
        {
            return true;
        }

        bool ready = true;
        foreach (WeaponStyle held in spares.Prepend(who.Weapon))
        {
            int code = held == who.Weapon ? who.Code : 0;
            SurvivorLook dressed = WeatherWearRules.Dress(who.Look, weather, held == WeaponStyle.None);
            ArtLibrary.PrepareSurvivor(dressed, held, code);
            ready &= ArtLibrary.SurvivorReady(dressed, held, code);
        }

        return ready;
    }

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

        // A change of clothes on a figure already shown waits until every sheet is painted, so the picture, the umbrella and the other weapons change as one.
        if (delta > 0f && frames != null && !PrepareDressed(now))
        {
            skyTimer = 0.05f;
            return;
        }

        wornFor = now;
        if (person is { } who)
        {
            ShowSurvivor(who.Look, who.Weapon, who.Width, who.Code);
            PrepareDressed(now);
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
