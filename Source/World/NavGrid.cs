namespace Markwardt.ZombieSurvival;

/// <summary>A coarse walkability grid over one zone that finds routes around furniture, props and walls.</summary>
public sealed class NavGrid
{
    private static readonly float cell = 8f;

    private static readonly float margin = 3f;

    private static readonly (int X, int Y, float Cost)[] steps =
    [
        (1, 0, 1f), (-1, 0, 1f), (0, 1, 1f), (0, -1, 1f),
        (1, 1, 1.414f), (1, -1, 1.414f), (-1, 1, 1.414f), (-1, -1, 1.414f),
    ];

    private readonly ZoneInfo zone;
    private readonly int columns;
    private readonly int rows;
    private readonly bool[] walkable;
    private readonly Vector2 origin;
    private int[]? regions;

    /// <summary>Builds the grid for a zone from its floor and blockers.</summary>
    public NavGrid(ZoneInfo zone)
    {
        this.zone = zone;
        origin = zone.Floor.Position;
        columns = Math.Max(1, (int)Math.Ceiling(zone.Floor.Size.X / cell));
        rows = Math.Max(1, (int)Math.Ceiling(zone.Floor.Size.Y / cell));
        walkable = new bool[columns * rows];

        // Rasterise the floor and the blockers instead of probing every cell against every blocker: a cell is open when its centre is on the floor, a margin from its edge.
        Rect2 inner = new(zone.Floor.Position + new Vector2(margin, margin), zone.Floor.Size - new Vector2(2f * margin, 2f * margin));
        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < columns; x++)
            {
                walkable[(y * columns) + x] = zone.Floor.HasPoint(Center(x, y)) && inner.HasPoint(Center(x, y));
            }
        }

        // A cell is closed where a body standing on its centre would overlap a prop, so a route never leads into a pinch the body cannot pass.
        foreach (Rect2 blocker in zone.Blockers)
        {
            Close(zone.BodyReach(blocker));
        }
    }

    private NavGrid(NavGrid source)
    {
        zone = source.zone;
        origin = source.origin;
        columns = source.columns;
        rows = source.rows;
        walkable = (bool[])source.walkable.Clone();
    }

    /// <summary>Returns a copy of the grid with more blockers closed, to ask whether they would cut the zone in two without changing the zone.</summary>
    public NavGrid WithBlockers(IEnumerable<Rect2> extra)
    {
        NavGrid copy = new(this);
        foreach (Rect2 blocker in extra)
        {
            copy.Close(zone.BodyReach(blocker));
        }

        return copy;
    }

    private void Close(Rect2 rect)
    {
        int x0 = Math.Max(0, (int)Math.Ceiling(((rect.Position.X - origin.X) / cell) - 0.5f));
        int x1 = Math.Min(columns, (int)Math.Ceiling(((rect.End.X - origin.X) / cell) - 0.5f));
        int y0 = Math.Max(0, (int)Math.Ceiling(((rect.Position.Y - origin.Y) / cell) - 0.5f));
        int y1 = Math.Min(rows, (int)Math.Ceiling(((rect.End.Y - origin.Y) / cell) - 0.5f));
        for (int y = y0; y < y1; y++)
        {
            for (int x = x0; x < x1; x++)
            {
                walkable[(y * columns) + x] = false;
            }
        }
    }

    /// <summary>Returns the id of the connected walkable area the grid cell nearest to a point belongs to, or minus one when no walkable cell is near. Two points with the same id can be walked between; the ids are numbered from the top left of the grid.</summary>
    public int Region(Vector2 point)
    {
        int index = Nearest(point);
        if (index < 0)
        {
            return -1;
        }

        regions ??= LabelRegions();
        return regions[index];
    }

    private int[] LabelRegions()
    {
        int[] label = new int[walkable.Length];
        int[] open = new int[walkable.Length];
        int next = 0;
        for (int start = 0; start < walkable.Length; start++)
        {
            if (!walkable[start] || label[start] != 0)
            {
                continue;
            }

            label[start] = ++next;
            int top = 0;
            open[top++] = start;
            while (top > 0)
            {
                int current = open[--top];
                int cx = current % columns;
                int cy = current / columns;
                bool west = cx > 0;
                bool east = cx < columns - 1;
                bool north = cy > 0;
                bool south = cy < rows - 1;

                // The same eight steps as the search uses, a diagonal only past two open sides; the labels do not depend on the order they are visited in.
                if (east && walkable[current + 1] && label[current + 1] == 0)
                {
                    label[current + 1] = next;
                    open[top++] = current + 1;
                }

                if (west && walkable[current - 1] && label[current - 1] == 0)
                {
                    label[current - 1] = next;
                    open[top++] = current - 1;
                }

                if (south && walkable[current + columns] && label[current + columns] == 0)
                {
                    label[current + columns] = next;
                    open[top++] = current + columns;
                }

                if (north && walkable[current - columns] && label[current - columns] == 0)
                {
                    label[current - columns] = next;
                    open[top++] = current - columns;
                }

                if (east && south && walkable[current + columns + 1] && label[current + columns + 1] == 0 && walkable[current + 1] && walkable[current + columns])
                {
                    label[current + columns + 1] = next;
                    open[top++] = current + columns + 1;
                }

                if (east && north && walkable[current - columns + 1] && label[current - columns + 1] == 0 && walkable[current + 1] && walkable[current - columns])
                {
                    label[current - columns + 1] = next;
                    open[top++] = current - columns + 1;
                }

                if (west && south && walkable[current + columns - 1] && label[current + columns - 1] == 0 && walkable[current - 1] && walkable[current + columns])
                {
                    label[current + columns - 1] = next;
                    open[top++] = current + columns - 1;
                }

                if (west && north && walkable[current - columns - 1] && label[current - columns - 1] == 0 && walkable[current - 1] && walkable[current - columns])
                {
                    label[current - columns - 1] = next;
                    open[top++] = current - columns - 1;
                }
            }
        }

        return label;
    }

    /// <summary>
    /// Finds a route between two points, as waypoints that exclude the start and end with the goal.
    /// Returns null when no route exists or the search grows too large.
    /// </summary>
    public List<Vector2>? FindPath(Vector2 from, Vector2 to, int maxNodes = 6000)
    {
        if (zone.BodyLineClear(from, to, true))
        {
            return [to];
        }

        int start = Nearest(from);
        int goal = Nearest(to);
        if (start < 0 || goal < 0)
        {
            return null;
        }

        if (start == goal)
        {
            return [to];
        }

        Search search = scratch ??= new Search();
        search.Begin(walkable.Length);
        PriorityQueue<int, float> open = search.Open;
        search.Reach(start, 0f, start);
        open.Enqueue(start, 0f);
        int expanded = 0;
        while (open.TryDequeue(out int current, out _))
        {
            if (current == goal)
            {
                return Smooth(from, to, Build(search.Parent, start, goal));
            }

            if (!search.Close(current) || ++expanded > maxNodes)
            {
                if (expanded > maxNodes)
                {
                    return null;
                }

                continue;
            }

            int cx = current % columns;
            int cy = current / columns;
            foreach ((int dx, int dy, float stepCost) in steps)
            {
                int nx = cx + dx;
                int ny = cy + dy;
                if (nx < 0 || ny < 0 || nx >= columns || ny >= rows || !walkable[(ny * columns) + nx])
                {
                    continue;
                }

                if (dx != 0 && dy != 0 && (!walkable[(cy * columns) + nx] || !walkable[(ny * columns) + cx]))
                {
                    continue;
                }

                int next = (ny * columns) + nx;
                float total = search.Cost[current] + stepCost;
                if (search.Reached(next) && search.Cost[next] <= total)
                {
                    continue;
                }

                search.Reach(next, total, current);
                open.Enqueue(next, total + Heuristic(nx, ny, goal));
            }
        }

        return null;
    }

    /// <summary>Returns whether a route exists between two points, the same answer as <see cref="FindPath"/> with a search limit larger than the grid but from the connected areas of the grid instead of a search for every pair.</summary>
    public bool CanReach(Vector2 from, Vector2 to)
    {
        if (zone.BodyLineClear(from, to, true))
        {
            return true;
        }

        int start = Nearest(from);
        int goal = Nearest(to);
        if (start < 0 || goal < 0)
        {
            return false;
        }

        regions ??= LabelRegions();
        return start == goal || regions[start] == regions[goal];
    }

    private float Heuristic(int x, int y, int goal)
    {
        float dx = Math.Abs(x - (goal % columns));
        float dy = Math.Abs(y - (goal / columns));
        return (Math.Max(dx, dy) + (0.414f * Math.Min(dx, dy)));
    }

    private Vector2 Center(int x, int y)
        => origin + new Vector2((x + 0.5f) * cell, (y + 0.5f) * cell);

    private bool LineOpen(Vector2 from, Vector2 to)
    {
        int steps = Math.Max(1, (int)(from.DistanceTo(to) / (cell / 2f)));
        for (int i = 1; i <= steps; i++)
        {
            Vector2 point = from.Lerp(to, i / (float)steps);
            int x = (int)((point.X - origin.X) / cell);
            int y = (int)((point.Y - origin.Y) / cell);
            if (x < 0 || y < 0 || x >= columns || y >= rows || !walkable[(y * columns) + x])
            {
                return false;
            }
        }

        return true;
    }

    private int Nearest(Vector2 point)
    {
        int cx = Math.Clamp((int)((point.X - origin.X) / cell), 0, columns - 1);
        int cy = Math.Clamp((int)((point.Y - origin.Y) / cell), 0, rows - 1);
        for (int radius = 0; radius <= 4; radius++)
        {
            int best = -1;
            float bestDistance = float.MaxValue;
            for (int y = cy - radius; y <= cy + radius; y++)
            {
                for (int x = cx - radius; x <= cx + radius; x++)
                {
                    if (x < 0 || y < 0 || x >= columns || y >= rows || !walkable[(y * columns) + x])
                    {
                        continue;
                    }

                    float distance = Center(x, y).DistanceSquaredTo(point);
                    if (distance < bestDistance)
                    {
                        bestDistance = distance;
                        best = (y * columns) + x;
                    }
                }
            }

            if (best >= 0)
            {
                return best;
            }
        }

        return -1;
    }

    private List<Vector2> Build(int[] parent, int start, int goal)
    {
        List<Vector2> cells = [];
        int node = goal;
        while (node != start)
        {
            cells.Add(Center(node % columns, node / columns));
            node = parent[node];
        }

        cells.Reverse();
        return cells;
    }

    private List<Vector2> Smooth(Vector2 from, Vector2 to, List<Vector2> cells)
    {
        List<Vector2> result = [];
        Vector2 anchor = from;
        int index = 0;
        while (index < cells.Count)
        {
            int far = index;
            for (int i = cells.Count - 1; i > index; i--)
            {
                if (LineOpen(anchor, cells[i]) && zone.BodyLineClear(anchor, cells[i], true))
                {
                    far = i;
                    break;
                }
            }

            anchor = cells[far];
            result.Add(anchor);
            index = far + 1;
        }

        if (result.Count == 0 || !zone.BodyLineClear(result[^1], to, true) || result[^1].DistanceTo(to) > 1f)
        {
            result.Add(to);
        }

        return result;
    }

    [ThreadStatic]
    private static Search? scratch;

    // The working arrays of a route search, kept per thread so a crowd looking for ways round does not allocate. A stamp per search tells which entries are of this one.
    private sealed class Search
    {
        private int[] reached = [];

        private int[] closed = [];

        private int stamp;

        public float[] Cost { get; private set; } = [];

        public int[] Parent { get; private set; } = [];

        public PriorityQueue<int, float> Open { get; } = new();

        public void Begin(int size)
        {
            if (reached.Length < size)
            {
                reached = new int[size];
                closed = new int[size];
                Cost = new float[size];
                Parent = new int[size];
                stamp = 0;
            }

            stamp++;
            Open.Clear();
        }

        public bool Reached(int node)
            => reached[node] == stamp;

        public void Reach(int node, float cost, int parent)
        {
            reached[node] = stamp;
            Cost[node] = cost;
            Parent[node] = parent;
        }

        public bool Close(int node)
        {
            if (closed[node] == stamp)
            {
                return false;
            }

            closed[node] = stamp;
            return true;
        }
    }
}
