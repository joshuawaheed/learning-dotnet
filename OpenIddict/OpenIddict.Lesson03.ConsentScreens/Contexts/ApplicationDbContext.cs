namespace OpenIddict.Lesson03.ConsentScreens.Contexts;

using Microsoft.EntityFrameworkCore;
using OpenIddict.Lesson03.ConsentScreens.Models;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
    public DbSet<ConsentGrant> ConsentGrants { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.UseOpenIddict();
    }
}