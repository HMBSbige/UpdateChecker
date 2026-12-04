namespace UpdateChecker;

/// <summary>
/// Checks whether a newer version of the app has been released.
/// </summary>
public interface IUpdateChecker
{
	/// <summary>
	/// Gets or sets the version of the running app.
	/// </summary>
	string CurrentVersion { get; set; }

	/// <summary>
	/// Gets the latest version that the last check found, whether or not it is newer than <see cref="CurrentVersion" />; <see langword="null" /> before a check succeeds.
	/// </summary>
	string? LatestVersion { get; }

	/// <summary>
	/// Gets the address of the release page of <see cref="LatestVersion" /> if the last check found an update; otherwise, <see langword="null" />.
	/// </summary>
	string? LatestVersionUrl { get; }

	/// <summary>
	/// Checks for an update with a client of the checker's own.
	/// </summary>
	/// <param name="cancellationToken">The token to cancel the check with.</param>
	/// <returns><see langword="true" /> if a version newer than <see cref="CurrentVersion" /> has been released; otherwise, <see langword="false" />.</returns>
	/// <exception cref="UpdateCheckException"><see cref="CurrentVersion" /> is not a valid version, or no release has a valid version.</exception>
	ValueTask<bool> CheckAsync(CancellationToken cancellationToken = default);

	/// <summary>
	/// Checks for an update with <paramref name="client" />.
	/// </summary>
	/// <param name="client">The client to send the requests with.</param>
	/// <param name="cancellationToken">The token to cancel the check with.</param>
	/// <returns><see langword="true" /> if a version newer than <see cref="CurrentVersion" /> has been released; otherwise, <see langword="false" />.</returns>
	/// <exception cref="UpdateCheckException"><see cref="CurrentVersion" /> is not a valid version, or no release has a valid version.</exception>
	ValueTask<bool> CheckAsync(HttpClient client, CancellationToken cancellationToken = default);
}
