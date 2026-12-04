using Lombiq.Tests.UI.Tests.UI.TestCases;
using System.Threading.Tasks;
using Xunit;

namespace Lombiq.OSOCE.Tests.UI.Tests.UITestingToolboxTests;

public class InputTests : UITestBase
{
    public InputTests(ITestOutputHelper testOutputHelper)
        : base(testOutputHelper)
    {
    }

    [Fact]
    public Task FillingNumericFieldShouldWork() =>
        InputTestCases.FillingNumericFieldShouldWorkAsync(TestBuilder, "en-US", "hu-HU");
}
