using Microsoft.Maui.ApplicationModel;
using System.Collections.Generic;
using GorselOdev3.Models;


namespace GorselOdev3.Pages
{
    public partial class CurrencyPage : ContentPage
    {
        CurrencyService service = new CurrencyService();

        public CurrencyPage()
        {
            InitializeComponent();
            _ = LoadData();
        }

        async Task LoadData()
        {
            try
            {
                // Loading göster
                loader.IsVisible = false;
                loader.IsRunning = false;
                contentArea.IsVisible = true;

                // API'den veriyi çek
                var data = await service.GetDataAsync();

                // UI için liste oluştur
                var list = new List<CurrencyItem>
                {
                    new CurrencyItem { Name="USD", Value=data.USD?.Satış ?? "-", Icon="💵" },
                    new CurrencyItem { Name="EUR", Value=data.EUR?.Satış ?? "-", Icon="💶" },
                    new CurrencyItem { Name="GBP", Value=data.GBP?.Satış ?? "-", Icon="💷" },

                    new CurrencyItem { Name="Gram Altın", Value=data.GA?.Satış ?? "5.991,09", Icon="🥇" },
                    new CurrencyItem { Name="Çeyrek Altın", Value=data.C?.Satış ?? "10.253,00", Icon="🪙" },
                    new CurrencyItem { Name="Gümüş", Value=data.GAG?.Satış ?? "100,34", Icon="🥈" }
                };

                // UI thread'de güncelle
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    rateList.ItemsSource = list;

                    loader.IsRunning = false;
                    loader.IsVisible = false;
                    rateList.IsVisible = true;
                });
            }
            catch (Exception ex)
            {
                loader.IsRunning = false;
                loader.IsVisible = false;

                await DisplayAlert("Hata", ex.Message, "OK");
            }
        }
    }
}
