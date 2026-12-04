namespace UpdateChecker;

/// <summary>
/// The exception that is thrown when the current version or the released versions cannot be used for a check; failures of the request keep their own exceptions.
/// </summary>
public sealed class UpdateCheckException : Exception
{
	/// <summary>
	/// Initializes an exception with a default message.
	/// </summary>
	public UpdateCheckException()
	{
	}

	/// <summary>
	/// Initializes an exception with <paramref name="message" />.
	/// </summary>
	/// <param name="message">The message.</param>
	public UpdateCheckException(string message) : base(message)
	{
	}

	/// <summary>
	/// Initializes an exception with <paramref name="message" /> that <paramref name="innerException" /> caused.
	/// </summary>
	/// <param name="message">The message.</param>
	/// <param name="innerException">The exception that caused this one.</param>
	public UpdateCheckException(string message, Exception innerException) : base(message, innerException)
	{
	}
}
