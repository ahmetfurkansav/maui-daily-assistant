namespace GorselOdev3.Pages;

public partial class HomePage : ContentPage
{
    public HomePage()
    {
        InitializeComponent();
    }

    async void GoTodo(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new TodoPage());
    }

    async void GoNews(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new NewsCategoryPage());
    }

    async void GoSettings(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new SettingsPage());
    }

    async void GoCurrency(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new CurrencyPage());
    }
    async void Logout(object sender, EventArgs e)
    {
        Application.Current.MainPage =
            new NavigationPage(new LoginPage());
    }
    async void GoWeather(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new WeatherPage());
    }


}
