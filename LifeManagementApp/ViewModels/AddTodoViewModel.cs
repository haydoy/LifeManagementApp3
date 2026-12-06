using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LifeManagementApp.Models;
using LifeManagementApp.Services;
using Microsoft.VisualBasic;
using ObjCRuntime;

namespace LifeManagementApp.ViewModels;

public partial class AddTodoViewModel : ObservableObject
{
    private readonly ITodoRepository _repository;

    public AddTodoViewModel(ITodoRepository repository)
    {
        _repository = repository;
    }

    // Choices for the priority Picker.
    public List<int> Priorities { get; } = new() { 1, 2, 3, 4, 5 };

    // DatePicker can't pick dates in the past.
    public DateTime MinimumDate => DateTime.Today;

    // ---- Form fields (bound to the inputs in AddTodoPage.xaml) ----
    [ObservableProperty]
    private string title = string.Empty;

    [ObservableProperty]
    private string? notes;

    [ObservableProperty]
    private int priority = 3;

    // Nullable because in MAUI 10 DatePicker.Date and TimePicker.Time are nullable.
    [ObservableProperty]
    private DateTime? dueDate = DateTime.Today.AddDays(1);

    [ObservableProperty]
    private TimeSpan? dueTime = new TimeSpan(12, 0, 0);

    // Red error text under the form.
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    private string? errorMessage;

    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

    // Auto-called when Title changes: hide the error once the user types something.
    partial void OnTitleChanged(string value)
    {
        if (!string.IsNullOrWhiteSpace(value))
            ErrorMessage = null;
    }

    // "Save" button → SaveCommand.
    [RelayCommand]
    private async Task SaveAsync()
    {
        string trimmedTitle = Title?.Trim() ?? string.Empty;

        // REQUIREMENT: empty (or only spaces) title is not accepted.
        if (string.IsNullOrWhiteSpace(trimmedTitle))
        {
            ErrorMessage = "Title cannot be empty.";
            return;
        }

        if (Priority is < 1 or > 5)
        {
            ErrorMessage = "Priority must be between 1 and 5.";
            return;
        }

        // Combine the date and time pickers into one DateTime.
        DateTime date = (DueDate ?? DateTime.Today).Date;
        TimeSpan time = DueTime ?? new TimeSpan(12, 0, 0);

        var item = new TodoItem
        {
            Title = trimmedTitle,
            Notes = string.IsNullOrWhiteSpace(Notes) ? null : Notes.Trim(),
            Priority = Priority,
            DueDate = date + time,
            IsDone = false,
            CreatedAt = DateTime.Now
        };

        try
        {
            await _repository.AddAsync(item);
            await Shell.Current.GoToAsync(".."); // ".." = go back one page
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Saving failed: {ex.Message}";
        }
    }

    [RelayCommand]
    private Task CancelAsync() => Shell.Current.GoToAsync("..");
}
