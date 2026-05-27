public static class Archetypes
{
	public const byte Pawn = 0;
	public const byte Knight = 1;

	public static readonly UnitArchetype[] All = new UnitArchetype[]
	{
		new()
		{
			Name = "Pawn",
			StepX = new int[] { 1, -1, 0, 0 },
			StepY = new int[] { 0, 0, 1, -1 },
			Kind = MovementKind.FloodFill,
			MoveBudget = 1,
			Health = 5
		},
		new()
		{
			Name = "Knight",
			StepX = new int[] {
				1, 2, -1, -2, 1, 2, -1, -2,    // L-jumps
				1, -1, 1, -1,                    // diagonals (1 + 1 perpendicular)
				2, -2, 0, 0                      // straight 2
			},
			StepY = new int[] {
				2, 1, 2, 1, -2, -1, -2, -1,     // L-jumps
				1, 1, -1, -1,                    // diagonals
				0, 0, 2, -2                      // straight 2
			},
			Kind = MovementKind.Jump,
			MoveBudget = 1,
			Health = 5
		}
	};
}
