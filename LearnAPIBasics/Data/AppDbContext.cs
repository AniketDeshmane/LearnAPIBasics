using LearnAPIBasics.Models;
using Microsoft.EntityFrameworkCore;

namespace LearnAPIBasics.Data;

/// <summary>
/// Entity Framework Core DbContext for the application.
/// Manages database connections and entity configurations.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Book> Books { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Book entity
        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(200);
            entity.Property(e => e.Author)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.ISBN)
                .HasMaxLength(20);
            entity.Property(e => e.Price)
                .HasPrecision(18, 2);
            entity.Property(e => e.Description)
                .HasMaxLength(1000);
            entity.Property(e => e.CreatedAt)
                .IsRequired();
        });
    }
}

