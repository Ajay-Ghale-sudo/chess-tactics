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

		var reachable = state.Grid.GetReachableTiles( _unit.GridX, _unit.GridY, _unit.MoveBudget );
		int targetIdx = _targetY * state.Grid.Width + _targetX;
		return reachable.CostByTile[targetIdx] != -1;
	}

	public ActionResult Execute( GameState state )
	{
		if ( !CanExecute( state ) ) { return ActionResult.Fail( "Move is not legal." ); }

		var reachable = state.Grid.GetReachableTiles( _unit.GridX, _unit.GridY, _unit.MoveBudget );
		int targetIdx = _targetY * state.Grid.Width + _targetX;
		int cost = reachable.CostByTile[targetIdx];

		_previousX = _unit.GridX;
		_previousY = _unit.GridY;
		_previousBudget -= _unit.MoveBudget;

		_unit.GridX = _targetX;
		_unit.GridY = _targetY;
		_unit.MoveBudget -= cost;

		_executed = true;
		// add things like scoped undo in here
		return ActionResult.Ok();
	}

	public void Undo(GameState state)
	{
		if ( !_executed ) { return; }

		_unit.GridX = _previousX;
		_unit.GridY = _previousY;
		_unit.MoveBudget = _previousBudget;

		_executed = false;
		// eventually, when setup scoped undo, create a struct of all changes each turn with static undomanager, walk back through struct when undo.
	}
}
