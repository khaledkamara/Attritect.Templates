using System.Security.Claims;

namespace AttritectApp.Web.Security;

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
