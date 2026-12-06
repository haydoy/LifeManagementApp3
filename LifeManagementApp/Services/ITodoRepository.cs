using LifeManagementApp.Models;

namespace LifeManagementApp.Services;

// A "contract": lists WHAT can be done with todos, not HOW.
// Must be public, because public ViewModel constructors use it.
public interface ITodoRepository
{
    // All todos (sorting is done in the ViewModel).
    Task<List<TodoItem>> GetAllAsync();

    // Open todos: highest priority first, then earliest due date. Takes "count" items.
    Task<List<TodoItem>> GetTopPendingAsync(int count);

    Task AddAsync(TodoItem item);

    Task UpdateAsync(TodoItem item);

    Task DeleteAsync(int id);
}
