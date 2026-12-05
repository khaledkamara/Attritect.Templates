using System.Security.Claims;

namespace AttritectApp.Web.Security;

#if (tenancy)
/// <summary>
/// DEVELOPMENT ONLY: signs every request in so the API works before you add authentication. Program.cs uses it only
/// outside Production. Replace it with real sign-in (ASP.NET Core Identity, OpenID Connect, ...) that issues
/// "permission" claims such as crud:products:view and "tenant_id" claims for the user's tenants.
/// <list type="bullet">
/// <item>Header <c>X-Tenant: 1</c>: a user of tenant 1 only, with every page permission (crud:*).</item>
/// <item>No header: the host (role "admin"), who manages tenants and sees every tenant's rows.</item>
/// </list>
/// </summary>
public sealed class DevelopmentSignIn(RequestDelegate next)
{
    public Task InvokeAsync(HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        var tenant = context.Request.Headers["X-Tenant"].ToString();
        List<Claim> claims = string.IsNullOrWhiteSpace(tenant)
            ?
            [
                new Claim(ClaimTypes.NameIdentifier, "host"),
                new Claim(ClaimTypes.Name, "host"),
                new Claim(ClaimTypes.Role, "admin"),
            ]
            :
            [
                new Claim(ClaimTypes.NameIdentifier, $"user-of-tenant-{tenant}"),
                new Claim(ClaimTypes.Name, $"user-of-tenant-{tenant}"),
                new Claim("tenant_id", tenant),          // the only tenant this user belongs to
                new Claim("permission", "crud:*"),
            ];
        context.User = new ClaimsPrincipal(new ClaimsIdentity(claims, "Development"));
        return next(context);
    }
}
#else
/// <summary>
/// DEVELOPMENT ONLY: signs every request in as a developer with every page permission (crud:*), so the API works
/// before you add authentication. Program.cs uses it only outside Production. Replace it with real sign-in
/// (ASP.NET Core Identity, OpenID Connect, ...) that issues "permission" claims such as crud:products:view.
/// </summary>
public sealed class DevelopmentSignIn(RequestDelegate next)
{
    public Task InvokeAsync(HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        context.User = new ClaimsPrincipal(new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, "developer"),
            new Claim(ClaimTypes.Name, "developer"),
            new Claim("permission", "crud:*"),
        ], "Development"));
        return next(context);
    }
}
#endif
