public readonly struct UnitArchetype
{
	public string Name { get; init; }
	public int[] StepX { get; init; }
	public int[] StepY { get; init; }
	public int MoveBudget { get; init; }
	public int Health { get; init; }
	public MovementKind Kind { get; init; }
}
