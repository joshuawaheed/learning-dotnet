namespace OpenIddict.Lesson03.AuthorizationCodeFlow.Contexts;

using Microsoft.EntityFrameworkCore;
using OpenIddict.Lesson03.AuthorizationCodeFlow.Models;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.UseOpenIddict();
    }
}