using LifeManagementApp.Models;
using Microsoft.EntityFrameworkCore;

namespace LifeManagementApp.Data;

// The DbContext is EF Core's "connection" to the database.
// Each DbSet<T> becomes one table.
public class AppDbContext : DbContext
{
    // Options (e.g. "use SQLite at this file path") come from MauiProgram.cs.
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // The "Todos" table. Use it like a list: db.Todos.Where(...), db.Todos.Add(...)
    public DbSet<TodoItem> Todos => Set<TodoItem>();

    // Extra table configuration (rules, indexes).
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TodoItem>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Title).IsRequired().HasMaxLength(200);
            entity.Property(t => t.Notes).HasMaxLength(1000);

            // Index makes the "top 3" query fast even with many todos.
            entity.HasIndex(t => new { t.IsDone, t.Priority, t.DueDate });
        });
    }
}
