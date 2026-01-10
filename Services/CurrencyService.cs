using Newtonsoft.Json;

public class CurrencyService
{
    private const string Url = "https://finans.truncgil.com/today.json";
    HttpClient client = new HttpClient();

    public async Task<CurrencyResponse> GetDataAsync()
    {
        var json = await client.GetStringAsync(Url);
        return JsonConvert.DeserializeObject<CurrencyResponse>(json);
    }
}
