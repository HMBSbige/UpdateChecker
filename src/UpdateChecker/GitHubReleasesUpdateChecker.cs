using System.Net;
using System.Net.Http.Json;

namespace UpdateChecker;

/// <summary>
/// Checks for updates against the releases of a GitHub repository.
/// </summary>
/// <remarks>
/// A check reads the first page of the releases that the GitHub API lists, that is the 30 most recent, and takes the newest version among them; drafts are not listed without a token.
/// Releases whose tags <see cref="GitHubReleasesUpdateCheckerOptions.VersionScheme" /> cannot parse are skipped.
/// Failures of the request keep their own exceptions, such as <see cref="HttpRequestException" /> when GitHub rate-limits the request.
/// </remarks>
/// <param name="options">The options.</param>
public class GitHubReleasesUpdateChecker(GitHubReleasesUpdateCheckerOptions options) : IUpdateChecker
{
	// api.github.com has a DNS TTL of about a minute
	private static readonly SocketsHttpHandler SharedHandler = new()
	{
		AutomaticDecompression = DecompressionMethods.All,
		PooledConnectionLifetime = TimeSpan.FromMinutes(1)
	};

	private readonly IVersionScheme _versionScheme = options.VersionScheme ?? new DefaultVersionScheme();

	/// <summary>
	/// Gets the owner of the GitHub repository.
	/// </summary>
	public string Owner { get; } = options.Owner;

	/// <summary>
	/// Gets the name of the GitHub repository.
	/// </summary>
	public string Repo { get; } = options.Repo;

	/// <summary>
	/// Gets or sets whether releases marked as pre-releases on GitHub count as updates.
	/// </summary>
	public bool IsPreRelease { get; set; } = options.IsPreRelease;

	private string AllReleaseUrl => $@"https://api.github.com/repos/{Owner}/{Repo}/releases";

	/// <inheritdoc />
	public string CurrentVersion { get; set; } = options.CurrentVersion;

	/// <inheritdoc />
	public string? LatestVersion { get; private set; }

	/// <inheritdoc />
	public string? LatestVersionUrl { get; private set; }

	/// <summary>
	/// Gets or sets the User-Agent that <see cref="CheckAsync(CancellationToken)" /> sends; GitHub rejects requests without one.
	/// </summary>
	public string UserAgent { get; set; } = @"Mozilla/5.0";

	/// <inheritdoc />
	/// <remarks>
	/// The client sends <see cref="UserAgent" /> and accepts compressed responses.
	/// </remarks>
	public async ValueTask<bool> CheckAsync(CancellationToken cancellationToken = default)
	{
		using HttpClient client = new(SharedHandler, disposeHandler: false);
		client.DefaultRequestHeaders.UserAgent.ParseAdd(UserAgent);

		return await CheckAsync(client, cancellationToken);
	}

	/// <inheritdoc />
	/// <remarks>
	/// <paramref name="client" /> must send a User-Agent, which GitHub requires; <see cref="UserAgent" /> is not used.
	/// Enable <see cref="SocketsHttpHandler.AutomaticDecompression" /> on its handler, since the response is several times smaller compressed.
	/// </remarks>
	public async ValueTask<bool> CheckAsync(HttpClient client, CancellationToken cancellationToken = default)
	{
		LatestVersion = null;
		LatestVersionUrl = null;

		if (!_versionScheme.TryParse(CurrentVersion, out string currentVersion))
		{
			throw new UpdateCheckException(@"Current version is invalid.");
		}

		GitHubRelease[]? releases = await client.GetFromJsonAsync(AllReleaseUrl, GitHubReleaseJsonContext.Default.GitHubReleaseArray, cancellationToken);
		GitHubRelease? latestRelease = null;
		string? latestVersion = null;

		if (releases is not null)
		{
			foreach (GitHubRelease release in releases)
			{
				if (!IsPreRelease && release.IsPreRelease || release.TagName is null)
				{
					continue;
				}

				if (!_versionScheme.TryParse(release.TagName, out string version))
				{
					continue;
				}

				if (latestVersion is null || _versionScheme.Compare(version, latestVersion) > 0)
				{
					latestRelease = release;
					latestVersion = version;
				}
			}
		}

		if (latestRelease is null || latestVersion is null)
		{
			throw new UpdateCheckException(@"No release with a valid version was found.");
		}

		LatestVersion = latestVersion;

		if (_versionScheme.Compare(LatestVersion, currentVersion) <= 0)
		{
			return false;
		}

		LatestVersionUrl = latestRelease.HtmlUrl;
		return true;
	}
}
