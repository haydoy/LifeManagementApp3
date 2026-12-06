using System.ComponentModel.DataAnnotations;

namespace LifeManagementApp.Models;

// One todo item. EF Core turns this class into a table called "Todos" in SQLite.
public class TodoItem
{
    // Primary key. EF Core sees the name "Id" and auto-increments it (1, 2, 3...).
    public int Id { get; set; }

    // Required = cannot be null in the database.
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    // Optional extra field (the "?" means it can be null).
    [MaxLength(1000)]
    public string? Notes { get; set; }

    // 1 = lowest, 5 = highest. Default is 3.
    [Range(1, 5)]
    public int Priority { get; set; } = 3;

    // Default deadline: tomorrow.
    public DateTime DueDate { get; set; } = DateTime.Today.AddDays(1);

    // false = still open, true = done.
    public bool IsDone { get; set; }

    // When the item was created (useful extra info).
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
