# LifeManagementApp

A .NET MAUI 10 app that combines a personal todo list with current weather in Vaasa.
The home page shows the three most important open todos and a kitesurf alert when wind > 5 m/s.

---

## Features

### Home page
- Shows the **top 3 open todos**, ordered by:
  - **Priority** (highest first), then
  - **Due date** (earliest first)
- Shows **current weather for Vaasa** from Open-Meteo:
  - Temperature (°C)
  - Wind speed (m/s)
- Shows the **time of the last weather update**
- Shows a **kitesurf alert** banner when **wind speed > 5 m/s**
- Displays a friendly error message instead of crashing if weather loading fails
- Refresh button to reload todos and weather
- Button to open the todo list
- Automatically reloads data when the Home page becomes visible

### Todo list page
- Lists all todos in a **CollectionView**
- **Sorts** todos by:
  - Priority (highest first, then earliest due), or
  - Due date (earliest first, then highest priority)
- Can mark a todo as done/not done (⬜ / ✅)
  - Done items are shown with strikethrough and lower opacity
- Can delete a todo, with a confirmation dialog
- Shows an empty state message when there are no todos

### Add todo page
- Form for creating a new todo:
  - **Title** (required)
  - **Notes** (optional)
  - **Priority** (1–5)
  - **Due date** (no past dates)
  - **Due time**
- **Validation:** empty or whitespace-only title is rejected with a clear message
- On successful save:
  - The todo is added to the SQLite database
  - Navigation returns to the todo list, which reloads

---

## Tech stack

- **.NET**: 10 (LTS)
- **UI framework**: .NET MAUI 10
- **Architecture**: MVVM (using CommunityToolkit.Mvvm)
- **Data storage**: SQLite via Entity Framework Core 10
- **Weather API**: Open-Meteo (no key required)
- **JSON**: System.Text.Json

---

## Project structure

```text
LifeManagementApp/
├── Models/
│   ├── TodoItem.cs                 // Todo entity persisted in SQLite
│   └── WeatherInfo.cs              // Current weather and kitesurf rule
├── ViewModels/
│   ├── HomeViewModel.cs            // Top 3 todos + weather logic
│   ├── TodoListViewModel.cs        // List, sorting, done toggle, delete
│   └── AddTodoViewModel.cs         // Add form + validation
├── Views/
│   ├── HomePage.xaml(.cs)          // Home screen UI
│   ├── TodoListPage.xaml(.cs)      // Todo list UI
│   └── AddTodoPage.xaml(.cs)       // Add todo UI
├── Services/
│   ├── ITodoRepository.cs          // Interface for todo data access
│   ├── TodoRepository.cs           // EF Core-based todo storage
│   ├── IWeatherService.cs          // Interface for weather access
│   └── OpenMeteoWeatherService.cs  // Open-Meteo implementation
├── Data/
│   └── AppDbContext.cs             // EF Core DbContext
├── AppShell.xaml(.cs)              // Shell navigation (tabs & routes)
├── MauiProgram.cs                  // Dependency injection & startup
└── README.md
