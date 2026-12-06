using LifeManagementApp.Data;
using LifeManagementApp.Models;
using Microsoft.EntityFrameworkCore;

namespace LifeManagementApp.Services;

// The real implementation of ITodoRepository using EF Core + SQLite.
public class TodoRepository : ITodoRepository
{
    // The factory creates a new, short-lived DbContext for each operation.
    // This is the recommended pattern for MAUI apps (avoids stale/locked contexts).
    private readonly IDbContextFactory<AppDbContext> _contextFactory;

    // Dependency injection gives us the factory (registered in MauiProgram.cs).
    public TodoRepository(IDbContextFactory<AppDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<List<TodoItem>> GetAllAsync()
    {
        // "await using" disposes the context automatically when the method ends.
        await using var db = await _contextFactory.CreateDbContextAsync();

        // AsNoTracking = read-only query, faster.
        return await db.Todos.AsNoTracking().ToListAsync();
    }

    public async Task<List<TodoItem>> GetTopPendingAsync(int count)
    {
        await using var db = await _contextFactory.CreateDbContextAsync();
        return await db.Todos
            .AsNoTracking()
            .Where(t => !t.IsDone)               // only unfinished
            .OrderByDescending(t => t.Priority)  // biggest priority first
            .ThenBy(t => t.DueDate)              // then earliest due date
            .Take(count)                         // e.g. 3
            .ToListAsync();
    }

    public async Task AddAsync(TodoItem item)
    {
        // Second safety check (the ViewModel already checks this).
        if (string.IsNullOrWhiteSpace(item.Title))
            throw new ArgumentException("Title cannot be empty.", nameof(item));

        await using var db = await _contextFactory.CreateDbContextAsync();
        db.Todos.Add(item);          // mark as "to be inserted"
        await db.SaveChangesAsync(); // actually write to the database (Id gets filled in)
    }

    public async Task UpdateAsync(TodoItem item)
    {
        await using var db = await _contextFactory.CreateDbContextAsync();
        db.Todos.Update(item);       // mark the whole row as changed
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await using var db = await _contextFactory.CreateDbContextAsync();

        // Deletes directly in the database without loading the item first.
        await db.Todos.Where(t => t.Id == id).ExecuteDeleteAsync();
    }
}
