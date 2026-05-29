using System;

// this whole class is for testing purposes, non-final
public sealed class BoardRenderer : Component
{
	[Property] public int Width { get; set; } = 40;
	[Property] public int Height { get; set; } = 40;
	[Property] public GameObject TilePrefab { get; set; }

	public GridMap Grid { get; private set; }

	// One GameObject per tile, indexed y * Width + x. Kept around so we can re-tint individual tiles
	// later (reachable-tile highlight, hover, etc.) without rebuilding the world.
	private GameObject[] _tileVisuals;

	protected override void OnAwake()
	{
		Grid = new GridMap( Width, Height );
		PopulateTestTiles();
		SpawnVisuals();
	}

	protected override void OnStart()
	{
	}

	private void PopulateTestTiles()
	{
		// A handful of blocked/wall tiles so walkable vs non-walkable is visible at a glance.
		// Throwaway — replace with a real level loader / generator later.
		/*
		Grid.SetTile( 5, 5, new Tile { Type = Tile.TileType.Blocked } );
		Grid.SetTile( 6, 5, new Tile { Type = Tile.TileType.Blocked } );
		Grid.SetTile( 7, 5, new Tile { Type = Tile.TileType.Blocked } );
		Grid.SetTile( 8, 5, new Tile { Type = Tile.TileType.Blocked } );

		Grid.SetTile( 20, 20, new Tile { Type = Tile.TileType.Wall } );
		Grid.SetTile( 21, 20, new Tile { Type = Tile.TileType.Wall } );
		Grid.SetTile( 22, 20, new Tile { Type = Tile.TileType.Wall } );

		Grid.SetTile( 30, 10, new Tile { Type = Tile.TileType.Blocked } );
		Grid.SetTile( 30, 11, new Tile { Type = Tile.TileType.Blocked } );
		Grid.SetTile( 30, 12, new Tile { Type = Tile.TileType.Blocked } );
		*/
	}

	public void SetTileColor( int idx, Color color )
	{
		var mesh = _tileVisuals[idx].GetComponent<MeshComponent>();
		if ( mesh != null ) mesh.Color = color;
	}

	public void ClearTileColors()
	{
		for ( int i = 0; i < _tileVisuals.Length; i++ )
		{
			var mesh = _tileVisuals[i].GetComponent<MeshComponent>();
			if ( mesh != null ) mesh.Color = Color.White;
		}
	}

	private void SpawnVisuals()
	{
		int total = Width * Height;
		_tileVisuals = new GameObject[total];

		for ( int y = 0; y < Height; y++ )
		{
			for ( int x = 0; x < Width; x++ )
			{
				int idx = y * Width + x;
				GameObject tile = TilePrefab.Clone();
				tile.Name = $"Tile_{x}_{y}";
				tile.SetParent( GameObject );
				tile.WorldPosition = Grid.GridToWorld( x, y );
				tile.Enabled = Grid.GetTile( x, y ).IsWalkable;

				_tileVisuals[idx] = tile;
			}
		}
	}
}
