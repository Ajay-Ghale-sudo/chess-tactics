public readonly struct MoveResult
{
	private readonly int[] _costByTile;
	private readonly int[] _cameFrom;
	private readonly int[] _visitedGen;
	private readonly int _generation;

	internal MoveResult( int[] costByTile, int[] cameFrom, int[] visitedGen, int generation )
	{
		_costByTile = costByTile;
		_cameFrom = cameFrom;
		_visitedGen = visitedGen;
		_generation = generation;
	}

	public int GetCost( int tileIdx )
	{
		if ( _visitedGen[tileIdx] != _generation ) return -1;
		return _costByTile[tileIdx];
	}

	public int GetCameFrom( int tileIdx )
	{
		if ( _visitedGen[tileIdx] != _generation ) return -1;
		return _cameFrom[tileIdx];
	}
}
