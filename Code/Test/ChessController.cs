public sealed class ChessController : Component
{
	[Property] public BoardRenderer Board { get; set; }
	[Property] public Unit.Team PlayerTeam { get; set; } = Unit.Team.RedTeam;
	[Property] public GameObject UnitPrefab { get; set; } = null;

	public GameState State { get; private set; }

	private Unit _selectedUnit;
	private MoveResult _cachedReachable;

	protected override void OnStart()
	{
		if ( Board.Grid == null )
		{
			Log.Warning( "ChessController ran before BoardRenderer — Board.Grid is null" );
			return;
		}
		Mouse.Visibility = MouseVisibility.Visible;

		State = new GameState( Board.Grid );
		SpawnUnit( Unit.Team.RedTeam, Archetypes.Knight, 3, 4 );
		SpawnUnit( Unit.Team.BlueTeam, Archetypes.Knight, 5, 4 );
	}

	private Unit SpawnUnit( Unit.Team team, byte archetypeId, int gridX, int gridY )
	{
		var archetype = Archetypes.All[archetypeId];
		var go = UnitPrefab.Clone();
		var unit = go.GetComponent<Unit>();
		go.SetParent( GameObject );
		go.WorldPosition = Board.Grid.GridToWorld( gridX, gridY );

		unit.ArchetypeId = archetypeId;
		unit.UnitTeam = team;
		unit.Health = archetype.Health;
		unit.MoveBudget = archetype.MoveBudget;

		var tint = team switch
		{
			Unit.Team.RedTeam => Color.Red,
			Unit.Team.BlueTeam => Color.Blue,
			_ => Color.White
		};
		go.GetComponent<MeshComponent>()?.Color = tint;

		State.AddUnit( unit, gridX, gridY );
		return unit;
	}

	protected override void OnUpdate()
	{
		if ( !Input.Pressed( "Attack1" ) ) return;

		var camera = Scene.Camera;
		if ( camera == null ) return;

		var ray = camera.ScreenPixelToRay( Mouse.Position );
		var tr = Scene.Trace.Ray( ray, 10000f ).Run();
		if ( !tr.Hit ) return;

		var (gx, gy) = Board.Grid.WorldToGrid( tr.HitPosition );
		if ( !Board.Grid.InBounds( gx, gy ) ) return;

		if ( _selectedUnit == null )
			TrySelect( gx, gy );
		else
			TryAct( gx, gy );
	}

	private void TrySelect( int gx, int gy )
	{
		int occupant = State.Grid.GetOccupant( gx, gy );
		if ( occupant == -1 ) return;

		var unit = State.Units[occupant];
		if ( unit.IsCaptured ) return;
		if ( unit.UnitTeam != PlayerTeam ) return;
		if ( unit.MoveBudget <= 0 ) return;

		_selectedUnit = unit;
		var arch = unit.Archetype;
		Log.Info( $"ArchetypeId={unit.ArchetypeId} Name={arch.Name} Kind={arch.Kind} StepX={arch.StepX} StepY={arch.StepY}" );
		_cachedReachable = State.Grid.GetReachableTiles( gx, gy, unit.MoveBudget, (byte)PlayerTeam, arch.Kind, arch.StepX, arch.StepY );
		HighlightReachable();
		Log.Info( $"Selected unit {occupant} at ({gx}, {gy})" );
	}

	private void TryAct( int gx, int gy )
	{
		int tileIdx = gy * State.Grid.Width + gx;

		if ( _cachedReachable.CostByTile[tileIdx] == -1 )
		{
			Deselect();
			return;
		}

		int occupant = State.Grid.GetOccupant( gx, gy );

		ActionResult result;

		if ( occupant != -1 )
		{
			var cmd = new AttackCommand( _selectedUnit, gx, gy );
			result = cmd.Execute( State );
		}
		else
		{
			var cmd = new MoveCommand( _selectedUnit, gx, gy );
			result = cmd.Execute( State );
		}

		if ( result.Success )
			SyncUnitPosition( _selectedUnit );

		Deselect();
	}

	private void SyncUnitPosition( Unit unit )
	{
		unit.GameObject.WorldPosition = Board.Grid.GridToWorld( unit.GridX, unit.GridY );
		Log.Info( $"Unit has {unit.MoveBudget} left" );
	}

	private void HighlightReachable()
	{
		int total = State.Grid.Width * State.Grid.Height;
		for ( int i = 0; i < total; i++ )
		{
			if ( _cachedReachable.CostByTile[i] == -1 )
			{
				Board.SetTileColor( i, Color.Red );
			}
			else
			{
				Board.SetTileColor( i, Color.Green );
			}
		}
	}

	private void Deselect()
	{
		_selectedUnit = null;
		Board.ClearTileColors();
	}
}
