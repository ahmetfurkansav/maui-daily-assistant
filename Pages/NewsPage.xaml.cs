using GorselOdev3.Models;
using GorselOdev3.Services;

namespace GorselOdev3.Pages;

public partial class NewsPage : ContentPage
{
    NewsService service = new NewsService();
    string rssUrl;

    public NewsPage(string url)
    {
        InitializeComponent();
        rssUrl = url;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        newsList.ItemsSource = await service.GetNews(rssUrl);
    }

    async void SelectNews(object sender, SelectionChangedEventArgs e)
    {
        var item = e.CurrentSelection.FirstOrDefault() as NewsItem;
        if (item == null) return;

        await Navigation.PushAsync(new NewsDetailPage(item));
        newsList.SelectedItem = null;
    }
}
