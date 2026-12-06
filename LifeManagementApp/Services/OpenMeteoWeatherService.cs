using System.Text.Json;
using LifeManagementApp.Models;

namespace LifeManagementApp.Services;

// Gets current weather from the free Open-Meteo API.
public class OpenMeteoWeatherService : IWeatherService
{
    private const string BaseUrl = "https://api.open-meteo.com/v1/forecast";
    private readonly HttpClient _httpClient;

    // HttpClient comes from DI (registered once in MauiProgram.cs).
    public OpenMeteoWeatherService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<WeatherInfo> GetCurrentWeatherAsync(
        double latitude,
        double longitude,
        string locationName,
        CancellationToken cancellationToken = default)
    {
        // 1) Build the URL.
        //    - wind_speed_unit=ms  → PITFALL: default is km/h, which would trigger
        //                            the 5 m/s kitesurf alert far too early.
        //    - FormattableString.Invariant → PITFALL: on a Finnish PC 63.10 would
        //                            become "63,1" (comma) and break the URL.
        string url = FormattableString.Invariant(
            $"{BaseUrl}?latitude={latitude}&longitude={longitude}" +
            $"&current=temperature_2m,wind_speed_10m&wind_speed_unit=ms");

        // 2) Send the request. EnsureSuccessStatusCode throws if the server returns an error.
        using var response = await _httpClient.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();

        // 3) Read the JSON. Example response:
        //    { "current": { "temperature_2m": 4.3, "wind_speed_10m": 6.1 },
        //      "current_units": { "wind_speed_10m": "m/s" } }
        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var json = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);

        JsonElement root = json.RootElement;
        JsonElement current = root.GetProperty("current");

        double temperature = current.GetProperty("temperature_2m").GetDouble();
        double windSpeed = current.GetProperty("wind_speed_10m").GetDouble();

        // 4) Safety net: if the unit is still km/h for some reason, convert to m/s.
        if (root.TryGetProperty("current_units", out JsonElement units) &&
            units.TryGetProperty("wind_speed_10m", out JsonElement unit) &&
            unit.GetString() == "km/h")
        {
            windSpeed /= 3.6;
        }

        // 5) Return our own simple model.
        return new WeatherInfo
        {
            LocationName = locationName,
            Temperature = temperature,
            WindSpeed = windSpeed,
            RetrievedAt = DateTime.Now
        };
    }
}
