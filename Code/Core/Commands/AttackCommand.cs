public sealed class AttackCommand : IUndoableCommand
{
	private readonly Unit _attacker;
	private readonly int _targetX;
	private readonly int _targetY;

	private int _previousX;
	private int _previousY;
	private int _previousBudget;
	private int _capturedUnitIndex;
	private bool _executed;

	public AttackCommand( Unit attacker, int targetX, int targetY )
	{
		_attacker = attacker;
		_targetX = targetX;
		_targetY = targetY;
	}

	public bool CanExecute( GameState state )
	{
		if ( _attacker == null ) return false;
		if ( _attacker.MoveBudget <= 0 ) return false;
		if ( !state.Grid.InBounds( _targetX, _targetY ) ) return false;

		int occupant = state.Grid.GetOccupant( _targetX, _targetY );
		if ( occupant == -1 ) return false;

		Unit target = state.Units[occupant];
		if ( target.UnitTeam == _attacker.UnitTeam ) return false;

		var reachable = state.Grid.GetReachableTiles( _attacker.GridX, _attacker.GridY, _attacker.MoveBudget, (byte)_attacker.UnitTeam, _attacker.Archetype.Kind, _attacker.Archetype.StepX, _attacker.Archetype.StepY );
		int targetIdx = _targetY * state.Grid.Width + _targetX;
		return reachable.CostByTile[targetIdx] != -1;
	}

	public ActionResult Execute( GameState state )
	{
		if ( !CanExecute( state ) ) return ActionResult.Fail( "Attack is not legal." );

		var reachable = state.Grid.GetReachableTiles( _attacker.GridX, _attacker.GridY, _attacker.MoveBudget, (byte)_attacker.UnitTeam, _attacker.Archetype.Kind, _attacker.Archetype.StepX, _attacker.Archetype.StepY );
		int targetIdx = _targetY * state.Grid.Width + _targetX;
		int cost = reachable.CostByTile[targetIdx];

		_capturedUnitIndex = state.Grid.GetOccupant( _targetX, _targetY );
		Unit captured = state.Units[_capturedUnitIndex];

		_previousX = _attacker.GridX;
		_previousY = _attacker.GridY;
		_previousBudget = _attacker.MoveBudget;

		captured.IsCaptured = true;
		captured.GameObject.Enabled = false;
		state.Grid.Vacate( _targetX, _targetY );

		state.Grid.Vacate( _attacker.GridX, _attacker.GridY );
		_attacker.GridX = _targetX;
		_attacker.GridY = _targetY;
		_attacker.MoveBudget -= cost;
		state.Grid.Occupy( _targetX, _targetY, _attacker.UnitIndex, (byte)_attacker.UnitTeam );

		_executed = true;
		return ActionResult.Ok();
	}

	public void Undo( GameState state )
	{
		if ( !_executed ) return;

		state.Grid.Vacate( _targetX, _targetY );
		_attacker.GridX = _previousX;
		_attacker.GridY = _previousY;
		_attacker.MoveBudget = _previousBudget;
		state.Grid.Occupy( _previousX, _previousY, _attacker.UnitIndex, (byte)_attacker.UnitTeam );

		Unit captured = state.Units[_capturedUnitIndex];
		captured.IsCaptured = false;
		captured.GameObject.Enabled = true;
		state.Grid.Occupy( _targetX, _targetY, _capturedUnitIndex, (byte)captured.UnitTeam );

		_executed = false;
	}
}
