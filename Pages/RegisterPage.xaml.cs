using GorselOdev3.Services;

namespace GorselOdev3.Pages;

public partial class RegisterPage : ContentPage
{
    FirebaseAuthService authService;

    public RegisterPage()
    {
        InitializeComponent();
        authService = new FirebaseAuthService();
    }

    async void RegisterClicked(object sender, EventArgs e)
    {
        bool success = await authService.Register(
            emailEntry.Text,
            passwordEntry.Text);

        if (success)
        {
            await DisplayAlert("Başarılı", "Kayıt oluşturuldu", "Tamam");
            await Navigation.PopAsync();
        }
        else
            await DisplayAlert("Hata", "Kayıt başarısız", "Tamam");
    }
}
