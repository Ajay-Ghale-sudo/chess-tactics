public sealed class Unit : Component
{
	public enum FacingDirection : byte { Right, Left, Up, Down }
	public int Health { get; set; } 
	public int MoveBudget { get; set; }
    public int GridX { get; set; }
	public int GridY { get; set; }
}
