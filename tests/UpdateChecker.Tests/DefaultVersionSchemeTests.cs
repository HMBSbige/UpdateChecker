namespace UpdateChecker.Tests;

public class DefaultVersionSchemeTests
{
	private readonly DefaultVersionScheme _scheme = new();

	[Test]
	[Arguments("1.2.3", "1.2.3")]
	[Arguments("v1.2.3", "1.2.3")]
	[Arguments("V1.2.3", "1.2.3")]
	[Arguments("1.2", "1.2.0")]
	[Arguments("1.2.3.0", "1.2.3")]
	[Arguments("1.2.3.4", "1.2.3.4")]
	[Arguments("2.0.0-beta.1", "2.0.0-beta.1")]
	[Arguments("1.0.0+abc", "1.0.0")]
	[Arguments("v2.0.0-rc.1+abc", "2.0.0-rc.1")]
	public async Task TryParse_NormalizesVersion(string value, string expected)
	{
		bool result = _scheme.TryParse(value, out string version);

		using (Assert.Multiple())
		{
			await Assert.That(result).IsTrue();
			await Assert.That(version).IsEqualTo(expected);
		}
	}

	[Test]
	[Arguments("")]
	[Arguments("v")]
	[Arguments("not-a-version")]
	[Arguments("release-1.2.3")]
	[Arguments("vv1.2.3")]
	public async Task TryParse_RejectsInvalidVersion(string value)
	{
		bool result = _scheme.TryParse(value, out string version);

		using (Assert.Multiple())
		{
			await Assert.That(result).IsFalse();
			await Assert.That(version).IsEmpty();
		}
	}

	[Test]
	[Arguments("1.3", "1.2", 1)]
	[Arguments("1.2.1", "1.2", 1)]
	[Arguments("2.3.1", "2.4", -1)]
	[Arguments("1.2.3.4", "1.2.3", 1)]
	[Arguments("1.0.0", "1.0.0-beta.1", 1)]
	[Arguments("1.0.0-beta.2", "1.0.0-beta.1", 1)]
	[Arguments("1.0.0-beta.10", "1.0.0-beta.2", 1)]
	[Arguments("1.0.0-rc.1", "1.0.0-beta.1", 1)]
	[Arguments("1.2", "1.2.0", 0)]
	[Arguments("1.2.3.0", "1.2.3", 0)]
	public async Task Compare_OrdersVersions(string x, string y, int expectedSign)
	{
		using (Assert.Multiple())
		{
			await Assert.That(Math.Sign(_scheme.Compare(x, y))).IsEqualTo(expectedSign);
			await Assert.That(Math.Sign(_scheme.Compare(y, x))).IsEqualTo(-expectedSign);
		}
	}
}
