public abstract class Action
{
	public int ActorIndex { get; }

	private GameState _state;

	protected GameState State => _state;
	protected GridMap Grid => _state.Grid;
	protected Unit Actor => ActorIndex >= 0 ? _state.Units[ActorIndex] : null;

	protected Action( int actorIndex )
	{
		ActorIndex = actorIndex;
	}

	protected Action() : this( -1 ) { }

	public ActionResult Process( GameState state )
	{
		_state = state;

		var result = OnProcess();

		_state = null;

		return result;
	}

	protected abstract ActionResult OnProcess();

	protected ActionResult Perform( Action action )
	{
		return action.Process( _state );
	}

	protected ActionResult Succeed()
	{
		return ActionResult.Ok();
	}

	protected ActionResult Fail( string reason )
	{
		return ActionResult.Fail( reason );
	}
}
