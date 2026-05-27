public readonly struct Tile
{
	public enum TileType : byte { Normal, Blocked, Pit, Wall }
	public TileType Type { get; init; }
	public byte Elevation { get; init; }
	public bool IsWalkable => Type != TileType.Blocked && Type != TileType.Wall;
	public bool IsCrossable => Type == TileType.Pit;

	public Tile() { }
}
