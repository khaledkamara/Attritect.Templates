using System.Reflection;
using AttritectApp.Data.Entities;

namespace AttritectApp.LayerTests;

/// <summary>
/// The N-tier rules: each tier uses only the tier below it. A tier "depends on" an assembly when its compiled code
/// uses it (the compiler drops unused references), so these tests catch real violations.
/// </summary>
public class TierRulesTests
{
    private static readonly Assembly Data = typeof(Product).Assembly;
    private static readonly Assembly Business = typeof(Business.DependencyInjection).Assembly;
    private static readonly Assembly Web = typeof(Program).Assembly;

    [Fact]
    public void The_data_tier_knows_nothing_about_the_tiers_above_it()
    {
        var refs = References(Data);
        Assert.DoesNotContain(Business.GetName().Name, refs);
        Assert.DoesNotContain(Web.GetName().Name, refs);
        Assert.DoesNotContain(refs, n => n.StartsWith("Microsoft.AspNetCore", StringComparison.Ordinal));
    }

    [Fact]
    public void The_business_tier_knows_nothing_about_the_web()
    {
        var refs = References(Business);
        Assert.DoesNotContain(Web.GetName().Name, refs);
        Assert.DoesNotContain(refs, n => n.StartsWith("Microsoft.AspNetCore", StringComparison.Ordinal));
        Assert.DoesNotContain("Attritect.AspNetCore", refs);
    }

    private static string[] References(Assembly assembly) =>
        [.. assembly.GetReferencedAssemblies().Select(a => a.Name!)];
}
