namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private Sprite2D? catchBoard;

    private (int Zone, float X, float Bottom)? catchSpot;

    private int catchStamp;

    /// <summary>Gets where the catch board hangs at the base: a room, the middle of the board on its back wall and the height of its bottom, or null with no base or no wall for it.</summary>
    public (int Zone, float X, float Bottom)? CatchBoardSpot
    {
        get
        {
            if (Campaign.Base < 0 || Campaign.Base >= City.Buildings.Count)
            {
                return null;
            }

            int stamp = HashCode.Combine(Campaign.Base, BaseSpots.Count, BaseBoardUnlocked);
            if (stamp != catchStamp)
            {
                catchStamp = stamp;
                // The barest wall of the building, the first such room when several are as bare.
                catchSpot = null;
                float least = float.MaxValue;
                foreach (ZoneInfo room in City.Buildings[Campaign.Base].Rooms.Select(id => City.Zones[id]))
                {
                    if (CatchWall.Find(room, BaseSpots, BoardX(room), ContactRadioX(room), out float covered) is { } at && covered < least)
                    {
                        (catchSpot, least) = ((room.Id, at.X, at.Y), covered);
                    }
                }
            }

            return catchSpot;
        }
    }

    /// <summary>Gets whether the catch board is hung in the shown room, which it is once there is a fish to mount on it.</summary>
    public bool CatchBoardShown => catchBoard != null && IsInstanceValid(catchBoard);

    private Interaction? CatchBoardInteraction(ZoneInfo zone, Vector2 position)
    {
        if (Forage.Records.Count == 0 || CatchBoardSpot is not { } spot || spot.Zone != zone.Id || Math.Abs(position.X - spot.X) > 46f || position.Y > zone.Floor.Position.Y + 40f)
        {
            return null;
        }

        return new Interaction { Prompt = "E  Read the catch board", Primary = Hud.OpenCatchBoard, Icon = ActionIcon.Search, Anchor = new ActionAnchor(new Vector2(spot.X, zone.Floor.Position.Y + 6f), 78f) };
    }

    // Hangs the board in the room the local player is in and repaints it as heavier fish are landed.
    private void SyncCatchBoard()
    {
        (int Zone, float X, float Bottom)? spot = Forage.Records.Count > 0 ? CatchBoardSpot : null;
        if (spot is not { } at || at.Zone != Local.Zone)
        {
            if (CatchBoardShown)
            {
                catchBoard!.GetParent()?.RemoveChild(catchBoard);
                catchBoard.QueueFree();
            }

            catchBoard = null;
            return;
        }

        if (!CatchBoardShown)
        {
            catchBoard = new Sprite2D { Name = "CatchBoard", Centered = false };
            EntityParent(Local.Zone).AddChild(catchBoard);
        }

        // It sorts at the foot of the wall: over the pictures hung there and behind everything that stands on the floor.
        float foot = ZoneInfo.FloorTop - 0.5f;
        catchBoard!.Position = new Vector2(MathF.Round(at.X - (ForageArt.BoardWidth / 2f)), foot);
        catchBoard.Offset = new Vector2(0f, at.Bottom - ForageArt.BoardHeight - foot);
        Texture2D texture = ForageArt.CatchBoard(Forage.Records);
        if (catchBoard.Texture != texture)
        {
            catchBoard.Texture = texture;
        }
    }
}
