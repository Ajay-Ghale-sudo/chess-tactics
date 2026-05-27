public sealed class MoveCommand : IUndoableCommand
{
	private readonly Unit _unit;
	private readonly int _targetX;
	private readonly int _targetY;

	private int _previousX;
	private int _previousY;
	private int _previousBudget;
	private bool _executed;

	public MoveCommand( Unit unit, int targetX, int targetY )
	{
		_unit = unit;
		_targetX = targetX;
		_targetY = targetY;
	}

	public bool CanExecute( GameState state )
	{
		if ( _unit == null ) { return false; }
		if ( _unit.MoveBudget <= 0 ) { return false; }
		if ( !state.Grid.InBounds( _targetX, _targetY ) ) { return false; }

		var reachable = state.Grid.GetReachableTiles( _unit.GridX, _unit.GridY, _unit.MoveBudget, (byte)_unit.UnitTeam, _unit.Archetype.Kind, _unit.Archetype.StepX, _unit.Archetype.StepY );
		int targetIdx = _targetY * state.Grid.Width + _targetX;
		return reachable.CostByTile[targetIdx] != -1;
	}

	public ActionResult Execute( GameState state )
	{
		if ( !CanExecute( state ) ) { return ActionResult.Fail( "Move is not legal." ); }

		var reachable = state.Grid.GetReachableTiles( _unit.GridX, _unit.GridY, _unit.MoveBudget, (byte)_unit.UnitTeam, _unit.Archetype.Kind, _unit.Archetype.StepX, _unit.Archetype.StepY );
		int targetIdx = _targetY * state.Grid.Width + _targetX;
		int cost = reachable.CostByTile[targetIdx];

		_previousX = _unit.GridX;
		_previousY = _unit.GridY;
		_previousBudget = _unit.MoveBudget;

		state.Grid.Vacate( _unit.GridX, _unit.GridY );
		_unit.GridX = _targetX;
		_unit.GridY = _targetY;
		_unit.MoveBudget -= cost;
		state.Grid.Occupy( _targetX, _targetY, _unit.UnitIndex, (byte)_unit.UnitTeam );

		_executed = true;
		return ActionResult.Ok();
	}

	public void Undo(GameState state)
	{
		if ( !_executed ) { return; }

		state.Grid.Vacate( _unit.GridX, _unit.GridY );
		_unit.GridX = _previousX;
		_unit.GridY = _previousY;
		_unit.MoveBudget = _previousBudget;
		state.Grid.Occupy( _previousX, _previousY, _unit.UnitIndex, (byte)_unit.UnitTeam );

		_executed = false;
	}
}
