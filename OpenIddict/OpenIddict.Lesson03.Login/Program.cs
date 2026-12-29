namespace OpenIddict.Lesson03.Login;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using OpenIddict.Abstractions;
using OpenIddict.Lesson03.Login.Contexts;
using OpenIddict.Lesson03.Login.Models;

public static class Program
{
    public static async Task Main(string[] args)
    {
        var app = Build(args);

        await Run(app);
    }

    private static WebApplication Build(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseInMemoryDatabase("AuthDb");
            options.UseOpenIddict();
        });

        builder.Services
            .AddOpenIddict()
            .AddCore(ConfigureOpenIddictCore)
            .AddServer(ConfigureOpenIddictServer)
            .AddValidation(ConfigureOpenIddictValidation);

        builder.Services
            .AddAuthentication(ConfigureAuthentication)
            .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, ConfigureCookie);

        builder.Services.AddAuthorization();
        builder.Services.AddHttpClient();
        builder.Services.AddControllersWithViews();
        builder.Services.AddEndpointsApiExplorer();

        return builder.Build();
    }

    private static void ConfigureAuthentication(AuthenticationOptions options)
    {
        options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    }

    private static void ConfigureCookie(CookieAuthenticationOptions options)
    {
        options.LoginPath = "/Login";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(20);
    }

    private static void ConfigureOpenIddictCore(OpenIddictCoreBuilder builder)
    {
        builder.UseEntityFrameworkCore().UseDbContext<ApplicationDbContext>();
    }

    private static void ConfigureOpenIddictServer(OpenIddictServerBuilder builder)
    {
        builder
            .SetTokenEndpointUris("/connect/token")
            .SetAuthorizationEndpointUris("/connect/authorize")
            .AllowPasswordFlow()
            .AllowRefreshTokenFlow()
            .AddDevelopmentEncryptionCertificate()
            .AddDevelopmentSigningCertificate()
            .UseAspNetCore()
            .EnableTokenEndpointPassthrough();
        
        builder.DisableAccessTokenEncryption();
    }

    private static void ConfigureOpenIddictValidation(OpenIddictValidationBuilder builder)
    {
        builder.UseLocalServer();
        builder.UseAspNetCore();
    }

    private static async Task RegisterApplicationInOpenIddict(IServiceScope scope)
    {
        var manager = scope.ServiceProvider.GetRequiredService<IOpenIddictApplicationManager>();

        if (await manager.FindByClientIdAsync("client-app") == null)
        {
            await manager.CreateAsync(new OpenIddictApplicationDescriptor
            {
                ClientId = "client-app",
                ClientSecret = "client-secret",
                DisplayName = "Client Application",
                Permissions =
                {
                    OpenIddictConstants.Permissions.Endpoints.Token,
                    OpenIddictConstants.Permissions.GrantTypes.Password,
                    OpenIddictConstants.Permissions.GrantTypes.RefreshToken,
                    OpenIddictConstants.Permissions.Scopes.Email,
                    OpenIddictConstants.Permissions.Scopes.Profile,
                    OpenIddictConstants.Permissions.Scopes.Roles
                }
            });
        }
    }

    private static async Task RegisterScopesInOpenIddict(IServiceScope scope)
    {
        var scopeManager = scope.ServiceProvider.GetRequiredService<IOpenIddictScopeManager>();
        
        if (await scopeManager.FindByNameAsync("profile") == null)
        {
            await scopeManager.CreateAsync(new OpenIddictScopeDescriptor
            {
                Name = "profile",
                DisplayName = "Profile",
                Resources = { "resource_server" }
            });
        }

        if (await scopeManager.FindByNameAsync("email") == null)
        {
            await scopeManager.CreateAsync(new OpenIddictScopeDescriptor
            {
                Name = "email",
                DisplayName = "Email",
                Resources = { "resource_server" }
            });
        }

        if (await scopeManager.FindByNameAsync("roles") == null)
        {
            await scopeManager.CreateAsync(new OpenIddictScopeDescriptor
            {
                Name = "roles",
                DisplayName = "Roles",
                Resources = { "resource_server" }
            });
        }
    }

    private static async Task RegisterTestUser(IServiceScope scope)
    {
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        await context.Database.EnsureCreatedAsync();

        if (!await context.Users.AnyAsync(u => u.Username == "test-user"))
        {
            context.Users.Add(new User
            {
                Username = "test-user",
                Password = "test-password" // Hash this in production!  
            });

            await context.SaveChangesAsync();
        }
    }

    private static async Task Run(WebApplication app)
    {
        using (var scope = app.Services.CreateScope())
        {
            await RegisterTestUser(scope);
            await RegisterApplicationInOpenIddict(scope);
            await RegisterScopesInOpenIddict(scope);
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseRouting();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllerRoute(name: "default", pattern: "{controller=Login}/{action=Index}");
        app.Run();
    }
}