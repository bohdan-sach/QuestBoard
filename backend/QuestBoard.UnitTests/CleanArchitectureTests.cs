using System.Reflection;

namespace QuestBoard.UnitTests;

public class CleanArchitectureTests
{
    [Fact]
    public void Domain_ShouldNotReference_OuterLayersOrFrameworks()
    {
        var domainAssembly = Assembly.Load("QuestBoard.Domain");
        var referencedNames = domainAssembly
            .GetReferencedAssemblies()
            .Select(a => a.Name)
            .Where(name => name is not null)
            .ToList();

        Assert.DoesNotContain(referencedNames, name =>
            name!.StartsWith("QuestBoard.", StringComparison.Ordinal) ||
            name.StartsWith("Microsoft.EntityFrameworkCore", StringComparison.Ordinal) ||
            name.StartsWith("Microsoft.AspNetCore", StringComparison.Ordinal));
    }

    [Fact]
    public void Application_ShouldNotReference_InfrastructureApiOrEfCore()
    {
        var applicationAssembly = typeof(QuestBoard.Application.DependencyInjection).Assembly;
        var referencedNames = applicationAssembly
            .GetReferencedAssemblies()
            .Select(a => a.Name)
            .Where(name => name is not null)
            .ToList();

        Assert.DoesNotContain(referencedNames, name =>
            name!.Equals("QuestBoard.Infrastructure", StringComparison.Ordinal) ||
            name.Equals("QuestBoard.Api", StringComparison.Ordinal) ||
            name.StartsWith("Microsoft.EntityFrameworkCore", StringComparison.Ordinal) ||
            name.StartsWith("Microsoft.AspNetCore", StringComparison.Ordinal));
    }
}
