using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using prog_ing_azrv.Server.Data;
using prog_ing_azrv.Server.Extensions;
using prog_ing_azrv.Server.Mapper;
using prog_ing_azrv.Server.Middleware;
using prog_ing_azrv.Server.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


builder.Services.RegisterRepositoryInterfaces();
builder.Services.RegisterServiceAbstractions();

builder.Services.AddAuthorization();

builder.Services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());

builder.Services.AddIdentityApiEndpoints<User>(o => o.Password.RequiredLength = 5)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AzrvContext>();


var dataDir = builder.Configuration["AZRV_DATA_DIR"]
    ?? Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, "Data"));

Directory.CreateDirectory(dataDir);
var dbPath = Path.Combine(dataDir, "azrv.db");
var keysPath = Path.Combine(dataDir, "keys");
Directory.CreateDirectory(keysPath);

builder.Services.AddDbContext<AzrvContext>(opt => opt.UseSqlite($"Data Source={dbPath}"));

builder.Services.AddCascadingAuthenticationState();

builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(keysPath))
    .SetApplicationName("Azrv");


var app = builder.Build();

app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/api/auth/register"))
    {
        context.Response.StatusCode = StatusCodes.Status404NotFound;
        return;
    }
    await next();
});

using(var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AzrvContext>();
    db.Database.Migrate();
}

await app.SeedRolesAndAdminAsync();

app.UseAuthentication();
app.UseAuthorization();

app.MapGroup("/api/auth/").MapIdentityApi<User>();

app.MapPost("/api/auth/logout", async (SignInManager<User> signInmanager) =>
{
    await signInmanager.SignOutAsync().ConfigureAwait(false);
    return Results.Ok();
}).RequireAuthorization();

app.MapPost("/api/auth/signup", async (RegisterRequest request, UserManager<User> userManager, IUserStore<User> userStore) =>
{
    var emailStore = (IUserEmailStore<User>)userStore;
    var user = new User();

    await userStore.SetUserNameAsync(user, request.Email, CancellationToken.None);
    await emailStore.SetEmailAsync(user, request.Email, CancellationToken.None);

    var createResult = await userManager.CreateAsync(user, request.Password);
    if (!createResult.Succeeded)
    {
        return Results.ValidationProblem(createResult.Errors.ToDictionary(e => e.Code, e => new[] { e.Description }));
    }
    var roleResult = await userManager.AddToRoleAsync(user, "User");
    if (!roleResult.Succeeded)
    {
        return Results.Problem("User created, but assigning the role 'User' failed");
    }
    return Results.Ok();
});

app.UseMiddleware<ExceptionHandlingMiddlware>();

app.MapControllers();

app.UseDefaultFiles();
app.MapStaticAssets();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.MapFallbackToFile("/index.html");

app.Run();