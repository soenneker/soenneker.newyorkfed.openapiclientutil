using Soenneker.NewYorkFed.OpenApiClientUtil.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.NewYorkFed.OpenApiClientUtil.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class NewYorkFedOpenApiClientUtilTests : HostedUnitTest
{
    private readonly INewYorkFedOpenApiClientUtil _openapiclientutil;

    public NewYorkFedOpenApiClientUtilTests(Host host) : base(host)
    {
        _openapiclientutil = Resolve<INewYorkFedOpenApiClientUtil>(true);
    }

    [Test]
    public async System.Threading.Tasks.Task ReusesConfiguredClient()
    {
        var client = await _openapiclientutil.Get();
        await Assert.That(ReferenceEquals(client, await _openapiclientutil.Get())).IsTrue();
    }
}


