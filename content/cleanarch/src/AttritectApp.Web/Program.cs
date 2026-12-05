using AttritectApp.Application;
using AttritectApp.Application.Localization;
using AttritectApp.Infrastructure;
using AttritectApp.Infrastructure.Persistence;
using AttritectApp.Web.Security;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(
    builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("Connection string 'Default' is missing."));

// Attritect: every [CrudPage] in the Application project becomes a full API at /api/crud/{page}.
builder.Services
    .AddCrudEngine(o =>
    {
        o.AddPagesFrom(AttritectApp.Application.DependencyInjection.Assembly)
#if (tenancy)
         .UseLocalization<SharedResource>()          // titles, labels and messages from SharedResource.*.resx
         .UseMultiTenancy<int>();                    // entities with TenantId are tenant data: filtered, stamped, checked
#else
         .UseLocalization<SharedResource>();         // titles, labels and messages from SharedResource.*.resx
#endif
        o.CaseInsensitiveText = true;                // "ham" finds "Hammer" on every database
    })
    .UseEntityFrameworkCore<AppDbContext>()
#if (tenancy)
    .AddHttpApi(o => o.HostRole = "admin");          // the host manages tenants and sees across them
#else
    .AddHttpApi();
#endif

builder.Services.AddLocalization();
builder.Services.AddOpenApi();

var app = builder.Build();

if (!app.Environment.IsProduction())
{
    await app.Services.PrepareDatabaseAsync();       // creates or migrates the database (production: in the deploy step)
    app.UseMiddleware<DevelopmentSignIn>();          // REPLACE with real authentication before going live
    app.MapOpenApi();                                // /openapi/v1.json
}

app.UseRequestLocalization(new RequestLocalizationOptions()
    .SetDefaultCulture("en")
    .AddSupportedCultures("en", "ar")
    .AddSupportedUICultures("en", "ar"));

app.MapCrudEngine();
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

await app.RunAsync();

/// <summary>Exposed for the integration tests (WebApplicationFactory).</summary>
public partial class Program;
