using GorselOdev3.Models;

namespace GorselOdev3.Pages;

public partial class NewsDetailPage : ContentPage
{
    NewsItem news;

    public NewsDetailPage(NewsItem item)
    {
        InitializeComponent();
        news = item;

        titleLabel.Text = news.title;
        descLabel.Text = news.description;
        newsImage.Source = news.thumbnail;
    }

    async void ShareNews(object sender, EventArgs e)
    {
        await Share.Default.RequestAsync(new ShareTextRequest
        {
            Title = news.title,
            Uri = news.link
        });
    }
}
