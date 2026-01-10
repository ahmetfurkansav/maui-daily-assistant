using System.Net.Http.Json;
using System.Text.Json;

namespace GorselOdev3.Services;

public class GoldService
{
    HttpClient client = new();

    public async Task<JsonElement> GetGoldData()
    {
        var json = await client.GetStringAsync(
            "https://api.genelpara.com/embed/altin.json");

        return JsonSerializer.Deserialize<JsonElement>(json);
    }
}
