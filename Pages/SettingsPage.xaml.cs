namespace GorselOdev3.Pages;

public partial class SettingsPage : ContentPage
{
    public SettingsPage()
    {
        InitializeComponent();
    }

    void SetLight(object sender, EventArgs e)
    {
        Application.Current.UserAppTheme = AppTheme.Light;
    }

    void SetDark(object sender, EventArgs e)
    {
        Application.Current.UserAppTheme = AppTheme.Dark;
    }

    void SetSystem(object sender, EventArgs e)
    {
        Application.Current.UserAppTheme = AppTheme.Unspecified;
    }
}
