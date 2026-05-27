public sealed class GameState
{
	public GridMap Grid { get; }
	public List<Unit> Units { get; } = new();
	public int CurrentTurnPlayer { get; set; }

	public GameState(GridMap grid)
	{
		Grid = grid;
	}
}
