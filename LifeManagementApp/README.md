# LifeManagementApp – Project Plan

## 1. Description
A .NET MAUI 10 app combining a personal todo list with current weather for Vaasa.
The home page shows the 3 most important open todos and a kitesurf alert when wind > 5 m/s.

## 2. Requirements and implementation
| # | Requirement | Implementation |
|---|-------------|----------------|
| R1 | Top 3 open todos (priority desc, due date asc) | `TodoRepository.GetTopPendingAsync(3)` |
| R2 | Current temperature + wind (m/s) | `OpenMeteoWeatherService`, `wind_speed_unit=ms` |
| R3 | Kitesurf alert when wind > 5 m/s | `WeatherInfo.IsKitesurfWeather` + banner on `HomePage` |
| R4 | All todos in a CollectionView | `TodoListPage` |
| R5 | Sort by priority or due date | Picker + `TodoListViewModel.ApplySort()` |
| R6 | Add todo, empty title rejected | `AddTodoPage` + `AddTodoViewModel.SaveAsync()` |
| R7 | TodoItem: Id, Title, Priority 1–5, DueDate, IsDone (+ Notes, CreatedAt) | `Models/TodoItem.cs` |

## 3. Architecture
MVVM (CommunityToolkit.Mvvm). Views → ViewModels → Services (interfaces) → EF Core / HTTP.
Dependency injection in `MauiProgram.cs`. Shell navigation: TabBar (Home, Todos) + route `AddTodoPage`.

## 4. Technologies
.NET 10 (LTS), .NET MAUI 10, EF Core 10 + SQLite, CommunityToolkit.Mvvm, Open-Meteo API, System.Text.Json.
Note: .NET 10 used instead of .NET 9 because Visual Studio 2026 ships with .NET 10.

## 5. Data model
TodoItem(Id, Title, Notes?, Priority, DueDate, IsDone, CreatedAt)
WeatherInfo(LocationName, Temperature, WindSpeed, RetrievedAt, IsKitesurfWeather)

## 6. Pitfalls handled
- Open-Meteo defaults to km/h → `wind_speed_unit=ms` (+ km/h fallback conversion).
- Finnish decimal comma → URL built with `FormattableString.Invariant`.
- DbContext lifetime in MAUI → `IDbContextFactory`, one context per operation.

## 7. Testing (manual)
1. Empty / whitespace title → error shown, nothing saved.
2. Several todos → both sort modes work.
3. Mark done → disappears from Home top 3.
4. Compare wind with the Open-Meteo URL in a browser.
5. No network → error message, no crash.


## 9. Possible extensions
Edit todo, categories, GPS location, unit tests, notifications.
