# UpdateChecker

[![CI](https://github.com/HMBSbige/UpdateChecker/workflows/CI/badge.svg)](https://github.com/HMBSbige/UpdateChecker/actions)
[![NuGet](https://img.shields.io/nuget/v/HMBSbige.UpdateChecker.svg?logo=nuget)](https://www.nuget.org/packages/HMBSbige.UpdateChecker)

Checks whether a newer version of a .NET app has been released.

## Usage

```csharp
GitHubReleasesUpdateChecker checker = new(new GitHubReleasesUpdateCheckerOptions
{
	Owner = "microsoft",
	Repo = "PowerToys",
	CurrentVersion = "0.80.0"
});

if (await checker.CheckAsync(cancellationToken))
{
	Console.WriteLine($"{checker.LatestVersion}: {checker.LatestVersionUrl}");
}
```

Versions are compared as SemVer 2.0 by default.

## Customization

Pass your own `HttpClient`, for a proxy or timeout, and include pre-releases:

```csharp
GitHubReleasesUpdateChecker checker = new(new GitHubReleasesUpdateCheckerOptions
{
	Owner = "microsoft",
	Repo = "PowerToys",
	CurrentVersion = "0.80.0",
	IsPreRelease = true
});

bool hasUpdate = await checker.CheckAsync(httpClient, cancellationToken);
```

Implement `IVersionScheme` for tags in another format, such as `release-20260501`:

```csharp
sealed class DateVersionScheme : IVersionScheme
{
	public bool TryParse(string value, out string version)
	{
		version = value.StartsWith("release-", StringComparison.Ordinal) ? value["release-".Length..] : string.Empty;
		return version.Length is 8 && version.All(char.IsAsciiDigit);
	}

	public int Compare(string x, string y)
	{
		return string.CompareOrdinal(x, y);
	}
}

GitHubReleasesUpdateChecker checker = new(new GitHubReleasesUpdateCheckerOptions
{
	Owner = "owner",
	Repo = "repo",
	CurrentVersion = "release-20260415",
	VersionScheme = new DateVersionScheme()
});
```

Implement `IUpdateChecker` to check another source.
