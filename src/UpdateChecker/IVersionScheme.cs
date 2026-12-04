namespace UpdateChecker;

/// <summary>
/// Parses and compares the versions of release tags and of the running app.
/// </summary>
public interface IVersionScheme
{
	/// <summary>
	/// Parses a release tag or the current version.
	/// </summary>
	/// <param name="value">The tag or version to parse.</param>
	/// <param name="version">The version in the form that <see cref="Compare" /> takes and <see cref="IUpdateChecker.LatestVersion" /> reports, if <paramref name="value" /> is valid.</param>
	/// <returns><see langword="true" /> if <paramref name="value" /> is a valid version; otherwise, <see langword="false" />.</returns>
	bool TryParse(string value, out string version);

	/// <summary>
	/// Compares two versions that <see cref="TryParse" /> returned.
	/// </summary>
	/// <param name="x">The first version.</param>
	/// <param name="y">The second version.</param>
	/// <returns>A negative number if <paramref name="x" /> is older than <paramref name="y" />, zero if they are the same version, or a positive number if <paramref name="x" /> is newer.</returns>
	int Compare(string x, string y);
}
