namespace UpdateChecker;

/// <summary>
/// The options of a <see cref="GitHubReleasesUpdateChecker" />.
/// </summary>
public sealed class GitHubReleasesUpdateCheckerOptions
{
	/// <summary>
	/// Gets the owner of the GitHub repository.
	/// </summary>
	public required string Owner { get; init; }

	/// <summary>
	/// Gets the name of the GitHub repository.
	/// </summary>
	public required string Repo { get; init; }

	/// <summary>
	/// Gets whether releases marked as pre-releases on GitHub count as updates.
	/// </summary>
	public bool IsPreRelease { get; init; }

	/// <summary>
	/// Gets the version of the running app.
	/// </summary>
	public required string CurrentVersion { get; init; }

	/// <summary>
	/// Gets the scheme that parses and compares the versions, or <see langword="null" /> for <see cref="DefaultVersionScheme" />.
	/// </summary>
	public IVersionScheme? VersionScheme { get; init; }
}
