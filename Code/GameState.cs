public sealed class GameState
{
	public GridMap Grid { get; }
	public List<Unit> Units { get; } = new();
	public byte ActiveTeam { get; private set; } = (byte)Unit.Team.RedTeam;
	public int CurrentTurnPlayer { get; set; }


	private readonly List<int>[] _teamRosters;

	public GameState( GridMap grid )
	{
		Grid = grid;
		int teamCount = System.Enum.GetValues<Unit.Team>().Length;
		_teamRosters = new List<int>[teamCount];
		for (int i = 0; i < teamCount; i++)
		{
			_teamRosters[i] = new();
		}
	}

	public int AddUnit( Unit unit, int gridX, int gridY )
	{
		int index = Units.Count;
		unit.UnitIndex = index;
		unit.GridX = gridX;
		unit.GridY = gridY;
		Units.Add( unit );
		Grid.Occupy( gridX, gridY, index, (byte)unit.UnitTeam );
		_teamRosters[(byte)unit.UnitTeam].Add( index );
		return index;
	}

	public List<int> GetRoster( byte team ) => _teamRosters[team];

	public void EndTurn()
	{
		ActiveTeam = ActiveTeam == (byte)Unit.Team.RedTeam ? (byte)Unit.Team.BlueTeam : (byte)Unit.Team.RedTeam;

		var roster = _teamRosters[ActiveTeam];
		for (int i = 0; i < roster.Count; i++)
		{
			var unit = Units[roster[i]];
			if ( unit.IsCaptured ) continue;
			var archetype = Archetypes.All[unit.ArchetypeId];
			unit.MoveBudget = archetype.MoveBudget;
		}
	}

	public ActionResult ProcessAction( Action action )
	{
		for ( int safety = 0; safety < 20; safety++ )
		{
			var result = action.Process( this );

			if ( !result.HasAlternate )
				return result;

			action = result.Alternate;
		}

		return ActionResult.Fail( "Action alternated too many times." );
	}
}
