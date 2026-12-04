using Xunit;

namespace Host.Tests.DependencyTests;

// No Shared project may know about any module, Shared.Domain stays free of frameworks, and
// Shared capabilities keep a module's layering.
public class SharedKernelTests : BaseArchitectureTests
{
    [Theory]
    [MemberData(nameof(SharedProjectNames))]
    public void Shared_project_does_not_depend_on_any_module(string sharedProject)
    {
        var moduleAssemblies = Modules
            .SelectMany(module => Layers.Select(layer => $"{module}.{layer}"))
            .Append("Identity.Contracts")
            .Append("Identity")
            .ToArray();
        AssertNoDependency(sharedProject, moduleAssemblies);
    }

    [Fact]
    public void Shared_domain_is_framework_free()
    {
        AssertNoNamespaceDependency("Shared.Domain", "Microsoft.EntityFrameworkCore", "Microsoft.AspNetCore");
    }

    [Fact]
    public void Shared_contracts_depends_on_nothing()
    {
        AssertNoDependency("Shared.Contracts", "Shared.Domain", "Shared.Application", "Shared.Api", "Shared.Infrastructure");
    }

    // Shared capabilities are layered like a module: the same rules as ModuleLayerTests.
    [Fact]
    public void Shared_application_depends_only_on_shared_domain_and_contracts()
    {
        AssertNoDependency("Shared.Application", "Shared.Infrastructure", "Shared.Api");
        AssertNoNamespaceDependency("Shared.Application", "Microsoft.EntityFrameworkCore", "Microsoft.AspNetCore");
    }

    [Fact]
    public void Shared_api_does_not_depend_on_shared_infrastructure_ef_or_image_domain()
    {
        AssertNoDependency("Shared.Api", "Shared.Infrastructure");
        AssertNoNamespaceDependency("Shared.Api", "Microsoft.EntityFrameworkCore", "Shared.Domain.Images");
    }

    [Fact]
    public void Shared_infrastructure_does_not_depend_on_shared_api()
    {
        AssertNoDependency("Shared.Infrastructure", "Shared.Api");
    }
}
