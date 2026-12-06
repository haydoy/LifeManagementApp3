using System.Collections.ObjectModel;
using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LifeManagementApp.Models;
using LifeManagementApp.Services;
using LifeManagementApp.Views;

namespace LifeManagementApp.ViewModels;

public partial class TodoListViewModel : ObservableObject
{
    // Texts shown in the "Sort by" picker.
    public const string SortByPriority = "Priority";
    public const string SortByDueDate = "Due date";

    private readonly ITodoRepository _repository;

    // Unsorted copy from the database. Sorting doesn't need a new database query.
    private List<TodoItem> _allTodos = new();

    public TodoListViewModel(ITodoRepository repository)
    {
        _repository = repository;
    }

    // The list shown in the CollectionView.
    public ObservableCollection<TodoItem> Todos { get; } = new();

    // Options for the Picker.
    public List<string> SortOptions { get; } = new() { SortByPriority, SortByDueDate };

    [ObservableProperty]
    private string selectedSortOption = SortByPriority;

    [ObservableProperty]
    private bool isBusy;

    // Auto-called by the toolkit whenever SelectedSortOption changes → re-sort the list.
    partial void OnSelectedSortOptionChanged(string value) => ApplySort();

    // Reads all todos from the database. Called when the page appears.
    [RelayCommand]
    public async Task LoadAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        try
        {
            _allTodos = await _repository.GetAllAsync();
            ApplySort();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Loading todos failed: {ex}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    // Opens AddTodoPage (route registered in AppShell.xaml.cs).
    [RelayCommand]
    private Task AddTodoAsync() => Shell.Current.GoToAsync(nameof(AddTodoPage));

    // Done/not-done toggle. "item" comes from CommandParameter in the XAML.
    [RelayCommand]
    private async Task ToggleDoneAsync(TodoItem? item)
    {
        if (item is null) return;

        item.IsDone = !item.IsDone;
        await _repository.UpdateAsync(item);
        await LoadAsync(); // reload so the UI shows the change
    }

    [RelayCommand]
    private async Task DeleteTodoAsync(TodoItem? item)
    {
        if (item is null) return;

        // .NET 10: DisplayAlertAsync (the old DisplayAlert is obsolete).
        bool confirm = await Shell.Current.DisplayAlertAsync(
            "Delete todo", $"Delete \"{item.Title}\"?", "Delete", "Cancel");
        if (!confirm) return;

        await _repository.DeleteAsync(item.Id);
        await LoadAsync();
    }

    // Sorts _allTodos according to the picker and fills the visible list.
    private void ApplySort()
    {
        IEnumerable<TodoItem> sorted = SelectedSortOption == SortByDueDate
            ? _allTodos.OrderBy(t => t.DueDate).ThenByDescending(t => t.Priority)   // earliest first
            : _allTodos.OrderByDescending(t => t.Priority).ThenBy(t => t.DueDate);  // highest first

        Todos.Clear();
        foreach (var item in sorted)
            Todos.Add(item);
    }
}
