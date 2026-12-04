using GorselOdev3.Services;

namespace GorselOdev3.Pages;

public partial class LoginPage : ContentPage
{
    FirebaseAuthService authService;

    public LoginPage()
    {
        InitializeComponent();
        authService = new FirebaseAuthService();
    }

    async void LoginClicked(object sender, EventArgs e)
    {
        bool success = await authService.Login(
            emailEntry.Text,
            passwordEntry.Text);

        if (success)
        {
            Application.Current.MainPage =
                new NavigationPage(new HomePage());
        }
        else
        {
            await DisplayAlert("Hata", "Giriş başarısız", "Tamam");
        }
    }


    async void GoRegister(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new RegisterPage());
    }
}
