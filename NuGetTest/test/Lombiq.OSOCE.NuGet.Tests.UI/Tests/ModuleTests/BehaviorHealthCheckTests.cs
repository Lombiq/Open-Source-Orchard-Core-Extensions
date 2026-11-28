using Lombiq.Hosting.Tenants.HealthChecks.Tests.UI.Extensions;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using Xunit;

namespace Lombiq.OSOCE.NuGet.Tests.UI.Tests.ModuleTests;

public class BehaviorHealthCheckTests : UITestBase
{
    public BehaviorHealthCheckTests(ITestOutputHelper testOutputHelper)
        : base(testOutputHelper)
    {
    }

    [Fact]
    public Task UnhealthyTenantsShouldBeListed() => TestBuilder
        .AddConfiguration(configuration =>
        {
            configuration.ConfigureTenantHealthCheckTests();
            configuration.MinimumLogLevel = LogLevel.Error;
            configuration.AppLogFilters[nameof(ApplicationLogEntryExtensions.IsNotHealthCheckError)] =
                logEntry => logEntry.IsNotHealthCheckError();
        })
        .RunAsync(context => context.TestHealthChecksAsync("Lombiq.OSOCE.NuGet.BasicOrchardFeaturesTests"));
}
