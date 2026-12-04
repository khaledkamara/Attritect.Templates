using System.Reflection;
using AttritectApp.Domain.Catalog;

namespace AttritectApp.ArchitectureTests;

/// <summary>
/// The Clean Architecture dependency rules. A layer "depends on" an assembly when its compiled code uses it (the
/// compiler drops unused references), so these tests catch real violations.
/// </summary>
public class LayerRulesTests
{
    private static readonly Assembly Domain = typeof(Product).Assembly;
    private static readonly Assembly Application = typeof(Application.DependencyInjection).Assembly;
    private static readonly Assembly Infrastructure = typeof(Infrastructure.DependencyInjection).Assembly;
    private static readonly Assembly Web = typeof(Program).Assembly;

    [Fact]
    public void Domain_depends_only_on_the_base_library_and_the_engine_contracts()
    {
        var offenders = References(Domain).Where(n => !IsBaseLibrary(n) && n != "Attritect.Contracts").ToArray();
        Assert.True(offenders.Length == 0, $"Domain references: {string.Join(", ", offenders)}");
    }

    [Fact]
    public void Application_depends_on_no_framework_and_no_outer_layer()
    {
        var refs = References(Application);
        Assert.DoesNotContain(refs, n => n.StartsWith("Microsoft.EntityFrameworkCore", StringComparison.Ordinal));
        Assert.DoesNotContain(refs, n => n.StartsWith("Microsoft.AspNetCore", StringComparison.Ordinal));
        Assert.DoesNotContain(Infrastructure.GetName().Name, refs);
        Assert.DoesNotContain(Web.GetName().Name, refs);
        Assert.All(refs.Where(n => n.StartsWith("Attritect.", StringComparison.Ordinal)),
            n => Assert.Contains(n, new[] { "Attritect.Abstractions", "Attritect.Core", "Attritect.Contracts" }));
    }

    [Fact]
    public void Infrastructure_depends_on_neither_the_web_layer_nor_ASP_NET_Core()
    {
        var refs = References(Infrastructure);
        Assert.DoesNotContain(Web.GetName().Name, refs);
        Assert.DoesNotContain(refs, n => n.StartsWith("Microsoft.AspNetCore", StringComparison.Ordinal));
    }

    private static string[] References(Assembly assembly) =>
        [.. assembly.GetReferencedAssemblies().Select(a => a.Name!)];

    private static bool IsBaseLibrary(string name) =>
        name is "System" or "mscorlib" or "netstandard" || name.StartsWith("System.", StringComparison.Ordinal);
}
