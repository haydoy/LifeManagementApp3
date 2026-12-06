using System.Globalization;
using System.Text.Json;
using LifeManagementApp.Models;

namespace LifeManagementApp.Services;

// Gets current weather from the free Open-Meteo API.
public class OpenMeteoWeatherService : IWeatherService
{
    private const string BaseUrl = "https://api.open-meteo.com/v1/forecast";
    private readonly HttpClient _httpClient;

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
        // Build the URL using invariant culture so decimals use '.' instead of ','.
        string url =
            $"{BaseUrl}?latitude={latitude.ToString(CultureInfo.InvariantCulture)}" +
            $"&longitude={longitude.ToString(CultureInfo.InvariantCulture)}" +
            "&current=temperature_2m,wind_speed_10m&wind_speed_unit=ms";

        using var response = await _httpClient.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var json = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);

        JsonElement root = json.RootElement;
        JsonElement current = root.GetProperty("current");

        double temperature = current.GetProperty("temperature_2m").GetDouble();
        double windSpeed = current.GetProperty("wind_speed_10m").GetDouble();

        // Safety net: convert km/h to m/s if needed.
        if (root.TryGetProperty("current_units", out JsonElement units) &&
            units.TryGetProperty("wind_speed_10m", out JsonElement unitElement) &&
            unitElement.GetString() == "km/h")
        {
            windSpeed /= 3.6;
        }

        return new WeatherInfo
        {
            LocationName = locationName,
            Temperature = temperature,
            WindSpeed = windSpeed,
            RetrievedAt = DateTime.Now
        };
    }
}
