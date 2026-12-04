using System.Net;
using System.Text;

namespace UpdateChecker.Tests;

public class GitHubReleasesUpdateCheckerTests
{
	[Test]
	[Arguments(false, "1.6.0", null)]
	[Arguments(true, "2.0.0", "v2.0.0")]
	public async Task CheckAsync_CountsPreReleasesOnlyWhenEnabled(bool isPreRelease, string expectedLatest, string? expectedTag, CancellationToken cancellationToken)
	{
		// The GitHub flag decides, not the tag: v2.0.0 has no pre-release label.
		using HttpClient client = CreateClient(new Release("v2.0.0", IsPreRelease: true), new Release("v1.6.0"));
		GitHubReleasesUpdateChecker checker = CreateChecker("1.6.0", isPreRelease);

		bool hasUpdate = await checker.CheckAsync(client, cancellationToken);

		await AssertResultAsync(checker, hasUpdate, expectedLatest, expectedTag);
	}

	[Test]
	[Arguments("1.5.9", "v1.6.0", "1.6.0", true)]
	[Arguments("1.0.0+abc", "2.0.0", "2.0.0", true)]
	[Arguments("1.0.0", "V2.0.0", "2.0.0", true)]
	[Arguments("1.0", "1.0.0", "1.0.0", false)]
	[Arguments("1.2.3", "1.2.3.0", "1.2.3", false)]
	public async Task CheckAsync_ComparesVersionsBySemVer(string currentVersion, string tag, string expectedLatest, bool expectedUpdate, CancellationToken cancellationToken)
	{
		using HttpClient client = CreateClient(new Release(tag));
		GitHubReleasesUpdateChecker checker = CreateChecker(currentVersion);

		bool hasUpdate = await checker.CheckAsync(client, cancellationToken);

		await AssertResultAsync(checker, hasUpdate, expectedLatest, expectedUpdate ? tag : null);
	}

	[Test]
	public async Task CheckAsync_OrdersPreReleaseLabelsNumerically(CancellationToken cancellationToken)
	{
		using HttpClient client = CreateClient(new Release("v2.0.0-beta.2", IsPreRelease: true), new Release("v2.0.0-beta.10", IsPreRelease: true), new Release("v1.0.0"));
		GitHubReleasesUpdateChecker checker = CreateChecker("1.0.0", isPreRelease: true);

		bool hasUpdate = await checker.CheckAsync(client, cancellationToken);

		await AssertResultAsync(checker, hasUpdate, "2.0.0-beta.10", "v2.0.0-beta.10");
	}

	[Test]
	public async Task CheckAsync_UsesCustomVersionScheme(CancellationToken cancellationToken)
	{
		using HttpClient client = CreateClient(new Release("release-20260401"), new Release("release-20260501"));
		GitHubReleasesUpdateChecker checker = CreateChecker("20260415", versionScheme: new DateVersionScheme());

		bool hasUpdate = await checker.CheckAsync(client, cancellationToken);

		await AssertResultAsync(checker, hasUpdate, "20260501", "release-20260501");
	}

	[Test]
	public async Task CheckAsync_ClearsLatestVersionUrl_WhenLatestReleaseIsNotNewer(CancellationToken cancellationToken)
	{
		using HttpClient client = CreateClient(new Release("v1.6.0"));
		GitHubReleasesUpdateChecker checker = CreateChecker("1.5.9");
		await checker.CheckAsync(client, cancellationToken);

		checker.CurrentVersion = "1.6.0";
		bool hasUpdate = await checker.CheckAsync(client, cancellationToken);

		await AssertResultAsync(checker, hasUpdate, "1.6.0", null);
	}

	[Test]
	[Arguments("[]")]
	[Arguments("""[{ "tag_name": "not-a-version", "prerelease": false }]""")]
	public async Task CheckAsync_Throws_WhenNoReleaseHasValidVersion(string json, CancellationToken cancellationToken)
	{
		using HttpClient client = new(new JsonHandler(json));
		GitHubReleasesUpdateChecker checker = CreateChecker("1.0.0");

		await Assert.That(async () => await checker.CheckAsync(client, cancellationToken))
			.Throws<UpdateCheckException>()
			.WithMessage("No release with a valid version was found.");
	}

	[Test]
	public async Task CheckAsync_Throws_WithoutRequest_WhenCurrentVersionIsInvalid(CancellationToken cancellationToken)
	{
		JsonHandler handler = new(ToJson(new Release("v1.6.0")));
		using HttpClient client = new(handler);
		GitHubReleasesUpdateChecker checker = CreateChecker("not-a-version");

		await Assert.That(async () => await checker.CheckAsync(client, cancellationToken))
			.Throws<UpdateCheckException>()
			.WithMessage("Current version is invalid.");
		await Assert.That(handler.RequestCount).IsEqualTo(0);
	}

	private static async Task AssertResultAsync(GitHubReleasesUpdateChecker checker, bool hasUpdate, string expectedLatest, string? expectedTag)
	{
		using (Assert.Multiple())
		{
			await Assert.That(hasUpdate).IsEqualTo(expectedTag is not null);
			await Assert.That(checker.LatestVersion).IsEqualTo(expectedLatest);
			await Assert.That(checker.LatestVersionUrl).IsEqualTo(expectedTag is null ? null : ReleaseUrl(expectedTag));
		}
	}

	private static GitHubReleasesUpdateChecker CreateChecker(string currentVersion, bool isPreRelease = false, IVersionScheme? versionScheme = null)
	{
		return new GitHubReleasesUpdateChecker(new GitHubReleasesUpdateCheckerOptions
		{
			Owner = "owner",
			Repo = "repo",
			IsPreRelease = isPreRelease,
			CurrentVersion = currentVersion,
			VersionScheme = versionScheme
		});
	}

	private static HttpClient CreateClient(params Release[] releases)
	{
		return new HttpClient(new JsonHandler(ToJson(releases)));
	}

	private static string ToJson(params Release[] releases)
	{
		return $"[{string.Join(',', releases.Select(static r => $$"""{ "html_url": "{{ReleaseUrl(r.Tag)}}", "tag_name": "{{r.Tag}}", "prerelease": {{(r.IsPreRelease ? "true" : "false")}} }"""))}]";
	}

	private static string ReleaseUrl(string tag)
	{
		return $"https://example.invalid/releases/{tag}";
	}

	private sealed record Release(string Tag, bool IsPreRelease = false);

	private sealed class DateVersionScheme : IVersionScheme
	{
		public bool TryParse(string value, out string version)
		{
			const string prefix = "release-";

			version = value.StartsWith(prefix, StringComparison.Ordinal) ? value[prefix.Length..] : value;
			return version.Length is 8 && version.All(char.IsAsciiDigit);
		}

		public int Compare(string x, string y)
		{
			return string.CompareOrdinal(x, y);
		}
	}

	private sealed class JsonHandler(string json) : HttpMessageHandler
	{
		public int RequestCount { get; private set; }

		protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			RequestCount++;
			return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(json, Encoding.UTF8, "application/json") });
		}
	}
}
