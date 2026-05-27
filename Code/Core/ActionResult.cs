public readonly struct ActionResult
{
	public string FailureReason { get; init; }
	public bool Success { get; init; }

	public static ActionResult Ok() => new() { Success = true };
	public static ActionResult Fail( string reason ) => new() { Success = false, FailureReason = reason };
}
