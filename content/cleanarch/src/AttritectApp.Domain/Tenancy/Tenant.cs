namespace AttritectApp.Domain.Tenancy;

/// <summary>
/// A customer of this SaaS app. Entities with a <c>TenantId</c> (Category, Product) belong to one tenant: the engine
/// filters, stamps and checks it on every read and write.
/// </summary>
public class Tenant
{
    public int Id { get; set; }

    public string Name { get; set; } = "";
}
