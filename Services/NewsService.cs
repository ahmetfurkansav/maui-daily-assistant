using System.Text.Json;
using GorselOdev3.Models;

namespace GorselOdev3.Services;

public class NewsService
{
    HttpClient client = new HttpClient();

    public async Task<List<NewsItem>> GetNews(string rssUrl)
    {
        string apiUrl =
            $"https://api.rss2json.com/v1/api.json?rss_url={rssUrl}";

        var json = await client.GetStringAsync(apiUrl);

        var data = JsonSerializer.Deserialize<RssResponse>(json);

        return data.items;
    }
}
