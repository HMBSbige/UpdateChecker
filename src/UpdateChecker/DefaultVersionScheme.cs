using NuGet.Versioning;

namespace UpdateChecker;

/// <summary>
/// Parses and compares versions as NuGet does: SemVer 2.0, with an optional leading <c>v</c> or <c>V</c> and up to four numeric components.
/// </summary>
/// <remarks>
/// Build metadata is ignored, and missing or zero trailing components are equal, so <c>1.2</c>, <c>1.2.0</c> and <c>1.2.0.0</c> are the same version.
/// <see cref="TryParse" /> returns the normalized version, such as <c>1.2.0</c> for <c>v1.2</c>.
/// </remarks>
public sealed class DefaultVersionScheme : IVersionScheme
{
	/// <inheritdoc />
	public bool TryParse(string value, out string version)
	{
		// NuGetVersion rejects a v prefix, which GitHub tags often have
		if (value is ['v' or 'V', .. { } rest])
		{
			value = rest;
		}

		if (NuGetVersion.TryParse(value, out NuGetVersion? parsed))
		{
			version = parsed.ToNormalizedString();
			return true;
		}

		version = string.Empty;
		return false;
	}

	/// <inheritdoc />
	public int Compare(string x, string y)
	{
		return NuGetVersion.Parse(x).CompareTo(NuGetVersion.Parse(y));
	}
}
