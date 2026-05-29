public readonly struct ActionResult
{
	public Action Alternate { get; init; }
	public string FailureReason { get; init; }
	public bool Success { get; init; }

	public bool HasAlternate => Alternate != null;

	public static ActionResult Ok() => new() { Success = true };
	public static ActionResult Fail( string reason ) => new() { Success = false, FailureReason = reason };

	public static implicit operator ActionResult( Action alternate ) => new() { Alternate = alternate };
}
