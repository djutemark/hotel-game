using Reqnroll;
using DomainSmoke = Domain.Smoke;

namespace Domain.AcceptanceTests.Smoke;

[Binding]
public class SmokeSteps
{
    private readonly DomainSmoke _smoke = new();

    [Given("the test harness is running")]
    public void GivenTheTestHarnessIsRunning() => _smoke.Start();

    [Then("it passes")]
    public void ThenItPasses() => Assert.True(_smoke.IsRunning);
}
