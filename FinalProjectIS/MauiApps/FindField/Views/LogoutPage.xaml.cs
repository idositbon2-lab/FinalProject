namespace FindField.Views;

public partial class LogoutPage : ContentPage
{
    public LogoutPage()
    {
        InitializeComponent();
    }

    private async void OnLogoutClicked(object? sender, EventArgs e)
    {
        Models.AppSession.SignOut();
        await Shell.Current.GoToAsync("//Welcome");
    }
}
