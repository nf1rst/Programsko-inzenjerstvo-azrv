using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using prog_ing_azrv.Server.Data;
using prog_ing_azrv.Server.Extensions;
using prog_ing_azrv.Server.Mapper;
using prog_ing_azrv.Server.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AzrvContext>(opt => opt.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.RegisterRepositoryInterfaces();
builder.Services.RegisterServiceAbstractions();

builder.Services.AddAuthorization();

builder.Services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());

builder.Services.AddIdentityApiEndpoints<User>(o => o.Password.RequiredLength = 5)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AzrvContext>();

var app = builder.Build();

app.UseHttpsRedirection();

await app.SeedRolesAndAdminAsync();

app.UseAuthentication();
app.UseAuthorization();

app.MapPost("/api/auth/logout", async (SignInManager<User> signInmanager) =>
{
    await signInmanager.SignOutAsync().ConfigureAwait(false);
    return Results.Ok();
}).RequireAuthorization();

app.MapGroup("/api/auth").MapIdentityApi<User>()
   .AddEndpointFilter(async (ctx, next) =>
   {
       var result = await next(ctx);

       if (ctx.HttpContext.Request.Path.Value!.EndsWith("/register", StringComparison.OrdinalIgnoreCase))
       {
           var request = ctx.Arguments.OfType<RegisterRequest>().First();
           var userManager = ctx.HttpContext.RequestServices.GetRequiredService<UserManager<User>>();
           var user = await userManager.FindByEmailAsync(request.Email);

           if (user is not null && !await userManager.IsInRoleAsync(user, "User"))
               await userManager.AddToRoleAsync(user, "User");
       }

       return result;
   });

app.MapPost("/api/auth/register", async (RegisterRequest request, UserManager<User> userManager, IUserStore<User> userStore) =>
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

app.MapIdentityApi<User>();

app.MapControllers();


app.UseDefaultFiles();
app.MapStaticAssets();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapFallbackToFile("/index.html");

app.Run();
