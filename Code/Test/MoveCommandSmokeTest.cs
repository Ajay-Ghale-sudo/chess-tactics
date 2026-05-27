 public static class MoveCommandSmokeTest
  {
        public static void Run(GameObject host)
        {
			// Build a 5x5 grid in code.
			var grid = new GridMap( 5, 5 );
		var unit = host.Components.Create<Unit>();
		unit.GridX = 1;
		unit.GridY = 1;
		unit.MoveBudget = 3;
		unit.Health = 10;

			var state = new GameState(grid);
			state.Units.Add(unit);

			// Try moving to (3, 1) — distance 2, within budget.
			var cmd = new MoveCommand(unit, 3, 1);

			Log.Info($"CanExecute: {cmd.CanExecute(state)}");           // expect: True
			Log.Info($"Before: ({unit.GridX}, {unit.GridY}) budget={unit.MoveBudget}");

			var result = cmd.Execute(state);
			Log.Info($"Execute: {result.Success} reason={result.FailureReason}");
			Log.Info($"After:  ({unit.GridX}, {unit.GridY}) budget={unit.MoveBudget}");

			cmd.Undo(state);
			Log.Info($"Undone: ({unit.GridX}, {unit.GridY}) budget={unit.MoveBudget}");

			// Edge case: try moving out of bounds.
			var bad = new MoveCommand(unit, 99, 99);
			Log.Info($"Out-of-bounds CanExecute: {bad.CanExecute(state)}"); // expect: False
			Log.Info($"Out-of-bounds Execute:    {bad.Execute(state).FailureReason}");
        }
  }
