using System.Numerics;

public class GridMap
{
    public int Width { get; }
    public int Height { get; }

    public const float TileSize = 64f;
    public const float ElevationStep = 24f;
    public const int MaxClimb = 1;

    private int[] _costByTile;
    private int[] _cameFrom;
    private readonly Tile[] _tiles;
    private static readonly (int dx, int dy)[] Directions = { (1, 0), (-1, 0), (0, 1), (0, -1) };

    public GridMap(int width, int height)
    {
        Width = width;
        Height = height;
        _tiles = new Tile[width * height];
    }

    public bool InBounds(int x, int y) => x >= 0 && x < Width && y >= 0 && y < Height;
    public Tile GetTile(int x, int y) => _tiles[y * Width + x];
    public Vector3 GridToWorld(int gx, int gy) { Tile tile = GetTile(gx, gy); return new Vector3(gx * TileSize, gy * TileSize, tile.Elevation * ElevationStep); }
    public (int x, int y) WorldToGrid(Vector3 world) { return ((int)MathF.Round(world.X / TileSize), (int)MathF.Round(world.Y / TileSize)); }

    public MoveResult GetReachableTiles(int startX, int startY, int budget)
    {
        var frontier = new PriorityQueue<(int x, int y), int>();

        var start = (startX, startY);

        costByTile[start] = 0;
        frontier.Enqueue(start, 0);

        while (frontier.Count > 0)
        {
            foreach (var (dx, dy) in Directions)
            {
                var next = (x: current.x + dx, y: current.y + dy);

                if (!InBounds(next.x, next.y)) continue; // edge check first

                Tile tile = GetTile(next.x, next.y);
                if (!tile.IsWalkable) continue; // walls are skipped

                int heightDiff = Math.Abs(tile.Elevation - currentTile.Elevation);
                if (heightDiff > MaxClimb) continue; // too steep to climb

                int newCost = currentCost + 1 + heightDiff; // climbing costs extra
                if (newCost > budget) continue; // out of movement

                // only record this tile if we haven't reached it, or found a cheaper way
                if (!costByTile.TryGetValue(next, out int existing) || newCost < existing)
                {
                    costByTile[next] = newCost;
                    cameFrom[next] = current;
                    frontier.Enqueue(next, newCost);
                }
            }
        }

        return new MoveResult { CostByTile = costByTile, CameFrom = cameFrom };
    }

    public List<(int x, int y)> BuildPath(MoveResult result, (int x, int y) start, (int x, int y) goal)
    {
        
    }
}