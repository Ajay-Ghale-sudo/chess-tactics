public sealed class Unit : Component
{
	public enum FacingDirection : byte { None, Right, Left, Up, Down }
	public enum Team : byte { None, RedTeam, BlueTeam }
	public Team UnitTeam { get; set; }
	public byte ArchetypeId { get; set; }
	public int UnitIndex { get; set; }
	public int Health { get; set; }
	public int MoveBudget { get; set; }
	public int AttackBudget { get; set; }
	public int GridX { get; set; }
	public int GridY { get; set; }
	public bool IsCaptured { get; set; }

	public UnitArchetype Archetype => Archetypes.All[ArchetypeId];
}
