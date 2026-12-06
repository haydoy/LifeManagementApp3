using LifeManagementApp.Models;

namespace LifeManagementApp.Services;

// Contract for getting weather. Another provider could implement this too.
public interface IWeatherService
{
    Task<WeatherInfo> GetCurrentWeatherAsync(
        double latitude,
        double longitude,
        string locationName,
        CancellationToken cancellationToken = default);
}
