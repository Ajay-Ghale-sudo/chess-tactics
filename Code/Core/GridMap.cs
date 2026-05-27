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
	private readonly int[] _occupancy;
	private readonly byte[] _teamByTile;
	private readonly PriorityQueue<int, int> _frontier;
	private readonly Tile[] _tiles;

    public GridMap(int width, int height)
    {
        Width = width;
        Height = height;
		int total = width * height;
		_tiles = new Tile[total];
		_costByTile = new int[total];
		_cameFrom = new int[total];
		_pathBuffer = new int[total];
		_occupancy = new int[total];
		_teamByTile = new byte[total];
		_frontier = new PriorityQueue<int, int>();
		Array.Fill( _occupancy, -1 );
    }

	public bool InBounds( int x, int y ) => x >= 0 && x < Width && y >= 0 && y < Height;
	public Tile GetTile( int x, int y ) => _tiles[y * Width + x];
	public int GetOccupant( int x, int y ) => _occupancy[y * Width + x];
	public int GetTeam( int x, int y ) => _teamByTile[y * Width + x];
    public void SetTile(int x, int y, Tile tile) => _tiles[y * Width + x] = tile;
    public Vector3 GridToWorld(int gx, int gy) { Tile tile = GetTile(gx, gy); return new Vector3(gx * TileSize, gy * TileSize, tile.Elevation * ElevationStep); }
	public (int x, int y) WorldToGrid( Vector3 world ) { return ((int)MathF.Round( world.x / TileSize ), (int)MathF.Round( world.y / TileSize )); }

	public void Occupy( int x, int y, int unitIndex, byte team )
	{
		int idx = y * Width + x;
		_occupancy[idx] = unitIndex;
		_teamByTile[idx] = team;
	}
	
	public void Vacate(int x, int y)
	{
		int idx = y * Width + x;
		_occupancy[idx] = -1;
		_teamByTile[idx] = 0;
	}

	public MoveResult GetReachableTiles( int startX, int startY, int budget, byte movingTeam, MovementKind kind, int[] stepX, int[] stepY )
	{
		Array.Fill( _costByTile, -1 );
		Array.Fill( _cameFrom, -1 );

		int startIdx = startY * Width + startX;
		_costByTile[startIdx] = 0;

		return kind switch
		{
			MovementKind.FloodFill => FloodFill( startIdx, budget, movingTeam, stepX, stepY ),
			MovementKind.Jump => JumpFill( startX, startY, startIdx, movingTeam, stepX, stepY ),
			_ => new MoveResult { CostByTile = _costByTile, CameFrom = _cameFrom }
		};
	}

	private MoveResult FloodFill( int startIdx, int budget, byte movingTeam, int[] stepX, int[] stepY )
	{
		_frontier.Clear();
		_frontier.Enqueue( startIdx, 0 );

		while ( _frontier.TryDequeue( out int currentIdx, out int currentCost ) )
		{
			if ( currentCost > _costByTile[currentIdx] ) continue;

			if ( currentIdx != startIdx && _teamByTile[currentIdx] != 0 && _teamByTile[currentIdx] != movingTeam )
				continue;

			int currentX = currentIdx % Width;
			int currentY = currentIdx / Width;
			Tile currentTile = _tiles[currentIdx];

			for ( int i = 0; i < stepX.Length; i++ )
			{
				int newX = currentX + stepX[i];
				int newY = currentY + stepY[i];
				if ( !InBounds( newX, newY ) ) continue;

				int nextIdx = newY * Width + newX;
				Tile nextTile = _tiles[nextIdx];
				if ( !nextTile.IsWalkable ) continue;

				byte nextTeam = _teamByTile[nextIdx];
				if ( nextTeam != 0 && nextTeam == movingTeam ) continue;

				int heightDiff = (int)MathF.Abs( nextTile.Elevation - currentTile.Elevation );
				if ( heightDiff > MaxClimb ) continue;

				int newCost = currentCost + 1 + heightDiff;
				if ( newCost > budget ) continue;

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

	private MoveResult JumpFill( int startX, int startY, int startIdx, byte movingTeam, int[] stepX, int[] stepY )
	{
		for ( int i = 0; i < stepX.Length; i++ )
		{
			int newX = startX + stepX[i];
			int newY = startY + stepY[i];
			if ( !InBounds( newX, newY ) ) continue;

			int nextIdx = newY * Width + newX;
			Tile nextTile = _tiles[nextIdx];
			if ( !nextTile.IsWalkable ) continue;

			byte nextTeam = _teamByTile[nextIdx];
			if ( nextTeam != 0 && nextTeam == movingTeam ) continue;

			_costByTile[nextIdx] = 1;
			_cameFrom[nextIdx] = startIdx;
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
