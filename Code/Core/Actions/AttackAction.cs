public sealed class AttackAction : Action
{
	private readonly int _targetX;
	private readonly int _targetY;

	public AttackAction( int actorIndex, int targetX, int targetY ) : base( actorIndex )
	{
		_targetX = targetX;
		_targetY = targetY;
	}

	protected override ActionResult OnProcess()
	{
		var unit = Actor;
		if ( unit.MoveBudget <= 0 ) return Fail( "No moves remaining." );
		if ( !Grid.InBounds( _targetX, _targetY ) ) return Fail( "Out of bounds." );

		int occupantIdx = Grid.GetOccupant( _targetX, _targetY );
		if ( occupantIdx == -1 ) return Fail( "No target to attack." );

		Unit target = State.Units[occupantIdx];
		if ( target.UnitTeam == unit.UnitTeam ) return Fail( "Can't attack friendly unit." );

		var reachable = Grid.GetReachableTiles( unit.GridX, unit.GridY, unit.MoveBudget, (byte)unit.UnitTeam );
		int targetIdx = _targetY * Grid.Width + _targetX;
		int cost = reachable.CostByTile[targetIdx];
		if ( cost == -1 ) return Fail( "Target not reachable." );

		target.IsCaptured = true;
		target.GameObject.Enabled = false;
		Grid.Vacate( _targetX, _targetY );

		Grid.Vacate( unit.GridX, unit.GridY );
		unit.GridX = _targetX;
		unit.GridY = _targetY;
		unit.MoveBudget -= cost;
		Grid.Occupy( _targetX, _targetY, unit.UnitIndex, (byte)unit.UnitTeam );

		return Succeed();
	}
}
