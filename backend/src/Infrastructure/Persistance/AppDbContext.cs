namespace Infrastructure;

using Domain;

// Infrastructure/Persistence/AppDbContext.cs
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public DbSet<Ticket> Tickets => Set<Ticket>();

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ticket>()
            .HasIndex(t => t.Status);

        base.OnModelCreating(modelBuilder);
    }
}