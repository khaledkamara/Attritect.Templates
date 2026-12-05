using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using Attritect.Abstractions;
using AttritectApp.Domain.Tenancy;

namespace AttritectApp.Application.Tenancy;

/// <summary>
/// The Tenants page (/api/crud/tenants). Shared: only the host (role "admin") creates and changes tenants;
/// <see cref="OwnTenantOnly"/> lets each tenant see its own row only.
/// </summary>
[CrudPage("tenants", Entity = typeof(Tenant), Title = "Tenants", ItemTitle = "Tenant", Group = "Administration",
    DefaultSort = "Name", LookupText = "Name", Tenancy = TenantScope.Shared)]
public class TenantModel
{
    public int Id { get; set; }

    [Grid(Sortable = true), Search(Op.Contains), Field, Required, SafeText(100), Unique]
    public string Name { get; set; } = "";
}

/// <summary>A tenant user sees only their own tenant on the Tenants page (the host sees all: it has crud:tenants:all).</summary>
public class OwnTenantOnly(ITenantContext tenant) : ICrudRowRule<Tenant>
{
    public ValueTask<Expression<Func<Tenant, bool>>?> GetFilterAsync(string page, CancellationToken cancellationToken)
    {
        var id = tenant.TenantId is int current ? current : 0;     // no active tenant: no rows
        return ValueTask.FromResult<Expression<Func<Tenant, bool>>?>(t => t.Id == id);
    }
}
