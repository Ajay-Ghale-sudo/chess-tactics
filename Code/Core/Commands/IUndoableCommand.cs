public interface IUndoableCommand : ICommand
{
	void Undo( GameState state );
}
