public sealed class WalkAction : Action
{
	private readonly int _targetX;
	private readonly int _targetY;

	public WalkAction( int actorIndex, int targetX, int targetY ) : base( actorIndex )
	{
		_targetX = targetX;
		_targetY = targetY;
	}

	protected override ActionResult OnProcess()
	{
		var unit = Actor;
		if ( unit.MoveBudget <= 0 ) return Fail( "No moves remaining." );
		if ( !Grid.InBounds( _targetX, _targetY ) ) return Fail( "Out of bounds." );

		var reachable = Grid.GetReachableTiles( unit.GridX, unit.GridY, unit.MoveBudget, (byte)unit.UnitTeam );
		int targetIdx = _targetY * Grid.Width + _targetX;
		int cost = reachable.CostByTile[targetIdx];
		if ( cost == -1 ) return Fail( "Tile not reachable." );

		int occupant = Grid.GetOccupant( _targetX, _targetY );
		if ( occupant != -1 ) return Fail( "Tile is occupied." );

		Grid.Vacate( unit.GridX, unit.GridY );
		unit.GridX = _targetX;
		unit.GridY = _targetY;
		unit.MoveBudget -= cost;
		Grid.Occupy( _targetX, _targetY, unit.UnitIndex, (byte)unit.UnitTeam );

		return Succeed();
	}
}
