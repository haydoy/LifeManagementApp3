namespace LifeManagementApp.Models;

// Current weather. Not stored in the database, only shown on screen.
public class WeatherInfo
{
    // Kitesurf limit in m/s. Change this number to change when the alert shows.
    public const double KitesurfWindThreshold = 5.0;

    public string LocationName { get; init; } = string.Empty;

    // Temperature in °C.
    public double Temperature { get; init; }

    // Wind speed in m/s (we ask Open-Meteo for m/s, see OpenMeteoWeatherService).
    public double WindSpeed { get; init; }

    public DateTime RetrievedAt { get; init; } = DateTime.Now;

    // Calculated property: true when wind is OVER 5 m/s.
    public bool IsKitesurfWeather => WindSpeed > KitesurfWindThreshold;
}
