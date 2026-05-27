public sealed class GameState
{
	public GridMap Grid { get; }
	public List<Unit> Units { get; } = new();
	public int CurrentTurnPlayer { get; set; }

	public GameState( GridMap grid )
	{
		Grid = grid;
	}

	public int AddUnit( Unit unit, int gridX, int gridY )
	{
		int index = Units.Count;
		unit.UnitIndex = index;
		unit.GridX = gridX;
		unit.GridY = gridY;
		Units.Add( unit );
		Grid.Occupy( gridX, gridY, index, (byte)unit.UnitTeam );
		return index;
	}
}
