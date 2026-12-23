namespace OpenIddict.Lesson01;

using Microsoft.EntityFrameworkCore;

using OpenIddict.Lesson01.Contexts;

public static class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        if (builder != null)
        {
            SetUpBuilder(builder);

            RunApp(builder);
        }
    }

    private static void RunApp(WebApplicationBuilder builder)
    {
        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }

    private static void SetUpBuilder(WebApplicationBuilder builder)
    {
        builder.Services.AddControllers();
        
        builder.Services.AddEndpointsApiExplorer();
        
        builder.Services.AddSwaggerGen();

        builder.Services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseInMemoryDatabase("AuthDb");
            options.UseOpenIddict();
        });

        builder.Services.AddOpenIddict()
            .AddCore(options => options
                .UseEntityFrameworkCore()
                .UseDbContext<ApplicationDbContext>())
            .AddServer(options => options
                .SetTokenEndpointUris("/connect/token")
                .AllowClientCredentialsFlow()
                .AddDevelopmentEncryptionCertificate()
                .AddDevelopmentSigningCertificate()
                .RegisterScopes("api", "sql")
                .UseAspNetCore()
                .EnableTokenEndpointPassthrough()
                .DisableTransportSecurityRequirement())
            .AddValidation(options =>
            {
                options.UseLocalServer();
                options.UseAspNetCore();
            });
    }
}
