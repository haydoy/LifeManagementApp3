using System.Collections.ObjectModel;
using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LifeManagementApp.Models;
using LifeManagementApp.Services;

namespace LifeManagementApp.ViewModels;

public partial class HomeViewModel : ObservableObject
{
    // Location settings. Change these to show weather for another place.
    private const double Latitude = 63.10;
    private const double Longitude = 21.62;
    private const string LocationName = "Vaasa";

    // How many todos to show on the home page.
    private const int TopTodoCount = 3;

    private readonly ITodoRepository _todoRepository;
    private readonly IWeatherService _weatherService;

    // DI gives us the services (see MauiProgram.cs).
    public HomeViewModel(ITodoRepository todoRepository, IWeatherService weatherService)
    {
        _todoRepository = todoRepository;
        _weatherService = weatherService;
    }

    // ObservableCollection tells the UI when items are added or removed.
    public ObservableCollection<TodoItem> TopTodos { get; } = new();

    // When "Weather" changes, also refresh the UI for these calculated properties.
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemperatureText))]
    [NotifyPropertyChangedFor(nameof(WindText))]
    [NotifyPropertyChangedFor(nameof(UpdatedText))]
    [NotifyPropertyChangedFor(nameof(IsKitesurfWeather))]
    private WeatherInfo? weather;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasWeatherError))]
    private string? weatherError;

    [ObservableProperty]
    private bool isBusy;       // shows the loading spinner

    [ObservableProperty]
    private bool hasNoTodos;   // shows "No open todos" text

    // ---- Texts shown in the UI (calculated from Weather) ----
    public string WeatherTitle => $"Weather in {LocationName}";

    public string TemperatureText =>
        Weather is null ? "🌡️ –" : $"🌡️ {Weather.Temperature:0.0} °C";

    public string WindText =>
        Weather is null ? "💨 –" : $"💨 {Weather.WindSpeed:0.0} m/s";

    public string UpdatedText =>
        Weather is null ? string.Empty : $"Updated {Weather.RetrievedAt:HH:mm}";

    // Controls the visibility of the "🪁 Kitesurf weather!" banner.
    public bool IsKitesurfWeather => Weather?.IsKitesurfWeather == true;

    public bool HasWeatherError => !string.IsNullOrEmpty(WeatherError);

    // Loads todos and weather at the same time. Generates "LoadCommand" for the Refresh button.
    [RelayCommand]
    public async Task LoadAsync()
    {
        if (IsBusy) return; // prevent double loading
        IsBusy = true;
        try
        {
            await Task.WhenAll(LoadTopTodosAsync(), LoadWeatherAsync());
        }
        finally
        {
            IsBusy = false;
        }
    }

    // "//todos" switches to the Todos tab (route defined in AppShell.xaml).
    [RelayCommand]
    private Task GoToTodosAsync() => Shell.Current.GoToAsync("//todos");

    private async Task LoadTopTodosAsync()
    {
        try
        {
            var items = await _todoRepository.GetTopPendingAsync(TopTodoCount);
            TopTodos.Clear();
            foreach (var item in items)
                TopTodos.Add(item);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Loading todos failed: {ex}");
        }
        finally
        {
            HasNoTodos = TopTodos.Count == 0;
        }
    }

    private async Task LoadWeatherAsync()
    {
        try
        {
            WeatherError = null;
            Weather = await _weatherService.GetCurrentWeatherAsync(Latitude, Longitude, LocationName);
        }
        catch (Exception ex)
        {
            // No internet etc. → show a friendly message instead of crashing.
            Debug.WriteLine($"Loading weather failed: {ex}");
            Weather = null;
            WeatherError = "Could not load weather. Check your internet connection.";
        }
    }
}
