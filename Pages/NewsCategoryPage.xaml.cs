namespace GorselOdev3.Pages;

public partial class NewsCategoryPage : ContentPage
{
    public NewsCategoryPage()
    {
        InitializeComponent();
    }

    async void GoManset(object sender, EventArgs e)
    {
        await OpenCategory(
            "https://www.trthaber.com/manset_articles.rss");
    }

    async void GoSonDakika(object sender, EventArgs e)
    {
        await OpenCategory(
            "https://www.trthaber.com/sondakika_articles.rss");
    }

    async void GoGundem(object sender, EventArgs e)
    {
        await OpenCategory(
            "https://www.trthaber.com/gundem_articles.rss");
    }

    async void GoEkonomi(object sender, EventArgs e)
    {
        await OpenCategory(
            "https://www.trthaber.com/ekonomi_articles.rss");
    }

    async void GoSpor(object sender, EventArgs e)
    {
        await OpenCategory(
            "https://www.trthaber.com/spor_articles.rss");
    }

    async Task OpenCategory(string rssUrl)
    {
        await Navigation.PushAsync(new NewsPage(rssUrl));
    }
}
