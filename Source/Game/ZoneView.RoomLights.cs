namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    private static readonly float manorReach = 1.9f;

    private readonly List<RoomLamp> roomLamps = [];

    private IReadOnlyList<RoomFixture> roomFixtures = [];

    private IReadOnlyList<RoomTrace> roomTraces = [];

    /// <summary>Gets the signs of people painted on this floor.</summary>
    public IReadOnlyList<RoomTrace> Traces => roomTraces;

    /// <summary>Gets the lights burning in this view, for automated runs.</summary>
    public IReadOnlyList<RoomLamp> RoomLampNodes => roomLamps;

    /// <summary>Gets the plan of the lights of this floor.</summary>
    public IReadOnlyList<RoomFixture> RoomFixtures => roomFixtures;

    // The lights and the traces of people are planned once for the floor from the seeds of its rooms; fortified homes and the base are the occupied buildings.
    private void PlanRoomLights()
    {
        if (!Zone.IsRoom || Zone.BuildingId < 0)
        {
            return;
        }

        BuildingInfo building = world.City.Buildings[Zone.BuildingId];
        // The manor is lived in while it is the base or no other has been chosen.
        bool occupied = world.IsPlaceBuilding(building.Id) || world.Campaign.Base == building.Id || (building.IsManor && world.Campaign.Base < 0);
        roomFixtures = RoomLights.Plan(Zone, building.District ?? Zone.District, occupied, building.Ruin);
        // The manor shows its people through its keepsakes, not through litter.
        if (!building.IsManor)
        {
            roomTraces = RoomTraces.Plan(Zone, occupied);
        }
    }

    // Lights a piece of furniture: the bright part sits on its picture, so it moves and hides with the piece.
    private void AttachRoomLight(PlacedProp prop, Node2D holder, Sprite2D sprite)
    {
        foreach (RoomFixture fixture in roomFixtures)
        {
            if (fixture.PropIndex != prop.Index)
            {
                continue;
            }

            RoomLamp lamp = NewRoomLamp(fixture);
            lamp.Position = sprite.Position;
            Texture2D texture = sprite.Texture;
            float width = texture.GetWidth();
            bool flip = sprite.FlipH;

            // The place of a part of the picture, mirrored with the picture.
            Vector2 At(float x, float y, float w = 0f)
                => new(flip ? width - x - w : x, y);

            Vector2 source = At(width / 2f, texture.GetHeight() * 0.3f);
            switch (fixture.Kind)
            {
                case RoomLightKind.Candle:
                    int[] columns = prop.Def.Id switch { "altar" => [7, 43], "candle_stand_hall" => [4, 8, 12, 16], _ => [3, 7, 11] };
                    Image image = texture.GetImage();
                    foreach (int column in columns)
                    {
                        int tip = 0;
                        while (tip < image.GetHeight() - 1 && image.GetPixel(Math.Min(column, image.GetWidth() - 1), tip).A < 0.5f)
                        {
                            tip++;
                        }

                        lamp.AddGlow(RoomLightArt.Flame, At(column - 1f, tip - 4f, 3f));
                    }

                    source = At(width / 2f, 6f);
                    break;
                case RoomLightKind.Lantern:
                    lamp.AddGlow(RoomLightArt.Glass, At(4f, 6f, 4f));
                    source = At(6f, 9f);
                    break;
                case RoomLightKind.Lamp:
                    lamp.AddGlow(RoomLightArt.Shade, At(0f, 0f, 14f));
                    source = At(7f, 8f);
                    break;
                case RoomLightKind.Neon:
                    Texture2D tubes = RoomLightArt.NeonOfProp($"{prop.Def.Id}:{prop.Seed}", texture);
                    lamp.AddGlow(tubes, Vector2.Zero, flip);
                    lamp.Tint(RoomLightArt.ColorOf(tubes));
                    source = At(width / 2f, texture.GetHeight() / 2f);
                    break;
                case RoomLightKind.Screen or RoomLightKind.Television:
                    bool television = fixture.Kind == RoomLightKind.Television;
                    (int X, int Y, int Width, int Height)[] screens = prop.Def.Id switch
                    {
                        "computer_desk" => [(10, 4, 18, 10)],
                        "crt_television" => [(8, 6, 15, 15)],
                        "tv_stand" => [(7, 4, 34, 13)],
                        "vital_monitor" => [(4, 3, 14, 10)],
                        "monitor_wall" => [(2, 2, 17, 12), (40, 2, 17, 12), (21, 16, 17, 12)],
                        _ => [],
                    };
                    foreach ((int x, int y, int w, int h) in screens)
                    {
                        lamp.AddGlow(RoomLightArt.Screen(w, h, television, fixture.Seed + x), At(x, y, w), flip);
                        source = At(x + (w / 2f), y + (h / 2f));
                    }

                    break;
            }

            lamp.SetSource(source);
            holder.AddChild(lamp);
            return;
        }
    }

    // The lights that need no furniture: fittings on the back wall and candles or a lantern left on the floor.
    private void BuildRoomFixtures()
    {
        foreach (RoomFixture fixture in roomFixtures)
        {
            if (fixture.PropIndex >= 0)
            {
                continue;
            }

            RoomLamp lamp = NewRoomLamp(fixture);
            lamp.Position = new Vector2(fixture.X, fixture.Wall ? fixture.Y - 1f : fixture.Y);
            switch (fixture.Kind)
            {
                case RoomLightKind.Tube:
                    lamp.AddBody(RoomLightArt.Tube, new Vector2(-18f, -70f));
                    lamp.AddGlow(RoomLightArt.TubeGlow, new Vector2(-13f, -66f));
                    lamp.SetSource(new Vector2(0f, -50f));
                    break;
                case RoomLightKind.Neon:
                    lamp.AddBody(RoomLightArt.NeonBoard, new Vector2(-16f, -72f));
                    lamp.AddGlow(RoomLightArt.NeonStrokes(RoomLamp.NeonColor(fixture.Seed)), new Vector2(-16f, -72f));
                    lamp.SetSource(new Vector2(0f, -56f));
                    break;
                case RoomLightKind.Emergency:
                    float lift = fixture.Wall ? 66f : 12f;
                    lamp.AddBody(RoomLightArt.Emergency, new Vector2(-6f, -lift));
                    lamp.AddGlow(RoomLightArt.Bulb, new Vector2(-3f, -lift + 1f));
                    lamp.SetSource(new Vector2(0f, -lift + 8f));
                    break;
                case RoomLightKind.Lantern:
                    lamp.AddBody(RoomLightArt.Lantern, new Vector2(-5f, -15f));
                    lamp.AddGlow(RoomLightArt.Glass, new Vector2(-2f, -10f));
                    lamp.SetSource(new Vector2(0f, -10f));
                    break;
                default:
                    lamp.AddBody(RoomLightArt.Candles, new Vector2(-7f, -10f));
                    foreach ((float x, float y) in new[] { (-4f, -7f), (0f, -10f), (4f, -6f) })
                    {
                        lamp.AddGlow(RoomLightArt.Flame, new Vector2(x - 1f, y - 4f));
                    }

                    lamp.SetSource(new Vector2(0f, -10f));
                    break;
            }

            Entities.AddChild(lamp);
            Bind(lamp, fixture.X, fixture.Wall ? ZoneInfo.FloorTop : fixture.Y);
        }
    }

    private RoomLamp NewRoomLamp(RoomFixture fixture)
    {
        RoomType type = Zone.Sections[fixture.Section].Type;
        // Whoever keeps the manor turns the wicks right up: its halls are far wider and taller than any other room.
        RoomLamp lamp = new(fixture.Kind, fixture.Seed, type == RoomType.Medical, type == RoomType.Manor ? manorReach : 1f);
        roomLamps.Add(lamp);
        return lamp;
    }

    private void UpdateRoomLights(LightRig rig)
    {
        if (roomLamps.Count == 0)
        {
            return;
        }

        Color ambient = rig.Ambient;
        Color counter = new(1f / Math.Max(0.05f, ambient.R), 1f / Math.Max(0.05f, ambient.G), 1f / Math.Max(0.05f, ambient.B));
        bool generator = world.Campaign.Base == Zone.BuildingId && world.Campaign.HasProject(BaseProjects.Generator);
        bool power = generator || world.ActiveEvent is not (WorldEventKind.Blackout or WorldEventKind.PowerOutage);
        float time = Time.GetTicksMsec() / 1000f;
        foreach (RoomLamp lamp in roomLamps)
        {
            lamp.Apply(rig.Cycle.Daylight, power, time, GameSettings.Current.ReduceFlashing, counter);
        }
    }
}
