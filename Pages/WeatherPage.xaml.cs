using GorselOdev3.Models;

namespace GorselOdev3.Pages;

public partial class WeatherPage : ContentPage
{
    public WeatherPage()
    {
        InitializeComponent();
        LoadCities();
    }

    void LoadCities()
    {
        cityList.ItemsSource = new List<SehirHavaDurumu>
        {
            new() { Name = "ÞEHÝR ADINI GÝR!" },
            new() { Name = "Istanbul" },
            new() { Name = "Trabzon" }
        };
    }
}
