using TournamentLab.Core.Domain;

namespace TournamentLab.Tests.Architecture;

public sealed class CoreDependencyTests
{
    [Fact]
    public void Core_DoesNotReferenceConsoleOrApp()
    {
        var references = typeof(Tournament).Assembly.GetReferencedAssemblies();

        Assert.DoesNotContain(references, assembly =>
            assembly.Name is "System.Console" or "TournamentLab.App");
    }
}
