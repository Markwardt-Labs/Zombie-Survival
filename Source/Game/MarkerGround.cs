namespace Markwardt.ZombieSurvival;

/// <summary>Where the pieces of a base, outpost or station marker that stand on the ground are put, and the ground they take. The zone view draws them from the same feet, and the world blocks them, so what stands on the pavement stops people like any prop. Pure.</summary>
public sealed record MarkerGround(int Zone, float Left, float Right, float DoorX, int DoorWidth, float GroundY, bool Manor, bool Node)
{
    /// <summary>The size of the ground blocker of each ground piece: at least its painted base, checked by `MoveIntoAuditTests`.</summary>
    private static readonly Dictionary<MarkerPiece, (float Width, float Depth)> feet = new()
    {
        [MarkerPiece.Banner] = (16f, 6f),
        [MarkerPiece.Sandbags] = (50f, 10f),
        [MarkerPiece.SandbagsPlanked] = (50f, 10f),
        [MarkerPiece.SandbagsWired] = (50f, 10f),
        [MarkerPiece.Palisade] = (48f, 6f),
        [MarkerPiece.Fence] = (48f, 6f),
        [MarkerPiece.Planters] = (40f, 10f),
        [MarkerPiece.Lamp] = (34f, 8f),
        [MarkerPiece.CrossSign] = (10f, 6f),
        [MarkerPiece.Flag] = (8f, 6f),
        [MarkerPiece.FlagCut] = (8f, 6f),
        [MarkerPiece.FlagBlocked] = (8f, 6f),
        [MarkerPiece.Lantern] = (12f, 6f),
    };

    /// <summary>Returns the ground a marker of a building or a route node takes, from the plan alone (no facade is painted), or null when it has no place in the city.</summary>
    public static MarkerGround? Of(CityMap city, int id)
    {
        if (city.NodeOf(id) is { } node)
        {
            ZoneInfo zone = city.Zones[node.Zone];
            float y = zone.Kind == ZoneKind.Tunnel ? zone.Floor.Position.Y + 34f : CityMap.BaseY + 34f;
            return new MarkerGround(zone.Id, node.X - 30f, node.X + 30f, node.X, 30, y, false, true);
        }

        BuildingInfo building = city.Buildings[id];
        if (building.IsManor)
        {
            ManorGrounds manor = city.Manor;
            return new MarkerGround(manor.StreetZone, manor.StreetGateX - 130f, manor.StreetGateX + 130f, manor.StreetGateX, 96, CityMap.BaseY + 4f, true, false);
        }

        return new MarkerGround(building.Street, building.CenterX - (building.WallWidth / 2f), building.CenterX + (building.WallWidth / 2f), building.DoorX, building.DoorWidth, CityMap.BaseY, false, false);
    }

    /// <summary>Gets where the keeper of an outpost stands: beside the flag, far enough from the door that talking to them and opening it do not share a spot.</summary>
    public Vector2 KeeperSpot
        => Node
            ? new Vector2(MathF.Round(((Left + Right) / 2f) + 36f), MathF.Round(GroundY + 4f))
            : new Vector2(MathF.Round(DoorX + (DoorWidth / 2f) + 52f), MathF.Round(GroundY + 26f));

    /// <summary>Returns whether a piece stands on the ground (the roof pieces and the cross of a lost outpost hang elsewhere).</summary>
    public bool OnGround(MarkerPiece piece)
        => piece switch
        {
            MarkerPiece.Banner => Manor,
            MarkerPiece.Palisade or MarkerPiece.Fence => !Manor,
            MarkerPiece.Sandbags or MarkerPiece.SandbagsPlanked or MarkerPiece.SandbagsWired or MarkerPiece.Planters or MarkerPiece.Lamp or MarkerPiece.CrossSign or MarkerPiece.Flag or MarkerPiece.FlagCut or MarkerPiece.FlagBlocked or MarkerPiece.Lantern => true,
            _ => false,
        };

    /// <summary>Returns the feet of a ground piece, rounded as the zone view puts them, and whether each is drawn mirrored. Empty for a piece that is not on the ground.</summary>
    public List<(Vector2 Foot, bool Flip)> Feet(MarkerPiece piece)
    {
        List<(Vector2, bool)> list = [];
        if (!OnGround(piece))
        {
            return list;
        }

        float centerX = (Left + Right) / 2f;
        float sideGap = (DoorWidth / 2f) + 6f;
        void Add(float x, float y, bool flip = false)
            => list.Add((new Vector2(MathF.Round(x), MathF.Round(y)), flip));

        switch (piece)
        {
            case MarkerPiece.Banner:
                Add(DoorX - 74f, GroundY + 8f);
                Add(DoorX + 74f, GroundY + 8f, true);
                break;
            case MarkerPiece.Sandbags or MarkerPiece.SandbagsPlanked or MarkerPiece.SandbagsWired:
                Add(DoorX - sideGap - 24f, GroundY + 26f);
                Add(DoorX + sideGap + 24f, GroundY + 26f, true);
                break;
            case MarkerPiece.Palisade:
                for (float x = Left + 24f; x < Right - 10f; x += 48f)
                {
                    if (Math.Abs(x - DoorX) > sideGap + 28f)
                    {
                        Add(x, GroundY + 36f);
                    }
                }

                break;
            case MarkerPiece.Fence:
                for (float x = Left + 24f; x < Right - 10f; x += 48f)
                {
                    if (Math.Abs(x - DoorX) > sideGap + 28f)
                    {
                        Add(x, GroundY + 41f);
                    }
                }

                break;
            case MarkerPiece.Planters:
                Add(DoorX - sideGap - 40f, GroundY + 46f);
                break;
            case MarkerPiece.Lamp:
                Add(DoorX + sideGap + 56f, GroundY + 28f);
                break;
            case MarkerPiece.CrossSign:
                Add(DoorX - sideGap - 14f, GroundY + 22f);
                break;
            case MarkerPiece.Flag or MarkerPiece.FlagCut or MarkerPiece.FlagBlocked when Node:
                Add(centerX + 16f, GroundY + 2f);
                break;
            case MarkerPiece.Flag or MarkerPiece.FlagCut or MarkerPiece.FlagBlocked:
                Add(DoorX + sideGap + 8f, GroundY + 24f);
                break;
            case MarkerPiece.Lantern:
                Add(centerX - 8f, GroundY + 2f);
                break;
        }

        return list;
    }

    /// <summary>Returns the blockers of the ground pieces of a marker.</summary>
    public List<Rect2> Blockers(IEnumerable<MarkerPiece> pieces)
    {
        List<Rect2> rects = [];
        foreach (MarkerPiece piece in pieces.Where(OnGround))
        {
            (float width, float depth) = feet[piece];
            rects.AddRange(Feet(piece).Select(f => Colliders.Foot(f.Foot.X, f.Foot.Y, width, depth)));
        }

        return rects;
    }
}
