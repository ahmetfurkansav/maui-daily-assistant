using System.Net.Http.Json;
using GorselOdev3.Models;

namespace GorselOdev3.Services;

public class WeatherService
{
    HttpClient client = new();

    public async Task<WeatherResponse> GetWeather(string city)
    {
        string url = $"https://wttr.in/{city}?format=j1";
        return await client.GetFromJsonAsync<WeatherResponse>(url);
    }
}
