public interface ICommand
{
	bool CanExecute( GameState state );
	ActionResult Execute( GameState state );
}
