using LifeManagementApp.Data;
using LifeManagementApp.Services;
using LifeManagementApp.ViewModels;
using LifeManagementApp.Views;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LifeManagementApp;

// App startup. Here we tell the DI container which class to create for what.
public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // ---------- DATABASE ----------
        // The SQLite file lives in the app's private data folder.
        string dbPath = Path.Combine(FileSystem.AppDataDirectory, "lifemanagement.db3");
        builder.Services.AddDbContextFactory<AppDbContext>(options =>
            options.UseSqlite($"Data Source={dbPath}"));

        // ---------- SERVICES ----------
        // Singleton = one shared instance for the whole app.
        // "When someone asks for IWeatherService, give them OpenMeteoWeatherService."
        builder.Services.AddSingleton(new HttpClient { Timeout = TimeSpan.FromSeconds(10) });
        builder.Services.AddSingleton<IWeatherService, OpenMeteoWeatherService>();
        builder.Services.AddSingleton<ITodoRepository, TodoRepository>();

        // ---------- VIEWMODELS ----------
        // Transient = a new instance every time one is requested.
        builder.Services.AddTransient<HomeViewModel>();
        builder.Services.AddTransient<TodoListViewModel>();
        builder.Services.AddTransient<AddTodoViewModel>();

        // ---------- VIEWS ----------
        // Shell asks DI for these pages, which is how ViewModels get into the constructors.
        builder.Services.AddTransient<HomePage>();
        builder.Services.AddTransient<TodoListPage>();
        builder.Services.AddTransient<AddTodoPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        var app = builder.Build();

        // Create the database file and tables on first launch (does nothing later).
        var factory = app.Services.GetRequiredService<IDbContextFactory<AppDbContext>>();
        using (var db = factory.CreateDbContext())
        {
            db.Database.EnsureCreated();
        }

        return app;
    }
}
