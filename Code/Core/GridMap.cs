using System;

public class GridMap
{
    public int Width { get; }
    public int Height { get; }

    public const float TileSize = 64f;
    public const float ElevationStep = 24f;
    public const int MaxClimb = 1;

    private readonly int[] _costByTile;
	private readonly int[] _cameFrom;
	private readonly int[] _pathBuffer;
	private readonly PriorityQueue<int, int> _frontier;
	private readonly Tile[] _tiles;
	// refactor later. each unit should input their own direction field
    private static readonly (int dx, int dy)[] Directions = { (1, 0), (-1, 0), (0, 1), (0, -1) };

    public GridMap(int width, int height)
    {
        Width = width;
        Height = height;
		_tiles = new Tile[width * height];
		_costByTile = new int[width * height];
		_cameFrom = new int[width * height];
		_pathBuffer = new int[width * height];
		_frontier = new PriorityQueue<int, int>();
    }

    public bool InBounds(int x, int y) => x >= 0 && x < Width && y >= 0 && y < Height;
    public Tile GetTile(int x, int y) => _tiles[y * Width + x];
    public Vector3 GridToWorld(int gx, int gy) { Tile tile = GetTile(gx, gy); return new Vector3(gx * TileSize, gy * TileSize, tile.Elevation * ElevationStep); }
    public (int x, int y) WorldToGrid(Vector3 world) { return ((int)MathF.Round(world.x / TileSize), (int)MathF.Round(world.y / TileSize)); }

	public MoveResult GetReachableTiles( int startX, int startY, int budget )
	{
		Array.Fill( _costByTile, -1 );
		Array.Fill( _cameFrom, -1 ); // sentinels
		_frontier.Clear();

		int startIdx = startY * Width + startX;
		_costByTile[startIdx] = 0;
		_frontier.Enqueue( startIdx, 0 );

		while ( _frontier.TryDequeue( out int currentIdx, out int currentCost ) )
		{
			if ( currentCost > _costByTile[currentIdx] ) continue; // if there's a cheaper way to this tile, ignore it

			int currentX = currentIdx % Width;
			int currentY = currentIdx / Width;
			Tile currentTile = _tiles[currentIdx];

			foreach ( var (directionX, directionY) in Directions )
			{
				int newX = currentX + directionX;
				int newY = currentY + directionY;
				if ( !InBounds( newX, newY ) ) continue;
				
				// convert neighbor into index tile
				int nextIdx = newY * Width + newX;
				Tile nextTile = _tiles[nextIdx];
				if ( !nextTile.IsWalkable ) continue;

				int heightDiff = (int)MathF.Abs( nextTile.Elevation - currentTile.Elevation );
				if ( heightDiff > MaxClimb ) continue;

				int newCost = currentCost + 1 + heightDiff;
				if ( newCost > budget ) continue;

				// equivalent to trygetvalue, or cheaper. -1 is unreached
				int existing = _costByTile[nextIdx];
				if ( existing == -1 || newCost < existing )
				{
					_costByTile[nextIdx] = newCost;
					_cameFrom[nextIdx] = currentIdx;
					_frontier.Enqueue( nextIdx, newCost );
				}
			}
		}
		return new MoveResult { CostByTile = _costByTile, CameFrom = _cameFrom };
	}
    public ReadOnlySpan<int> BuildPath(MoveResult result, (int x, int y) start, (int x, int y) goal)
    {
		int startIdx = start.y * Width + start.x;
		int goalIdx = goal.y * Width + goal.x;

		// the goal is the start, or the flood never reached it.
		if ( goalIdx != startIdx && result.CameFrom[goalIdx] == -1 ) { return ReadOnlySpan<int>.Empty; }

		var length = 0;
		int currentIdx = goalIdx;

		// walk backward from goal to start
		while ( currentIdx != -1 && currentIdx != startIdx )
		{
			_pathBuffer[length++] = currentIdx;
			currentIdx = result.CameFrom[currentIdx];
		}

		Array.Reverse( _pathBuffer, 0, length );
		return _pathBuffer.AsSpan( 0, length );
    }
}
