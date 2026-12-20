using FindField.ViewModels;

namespace FindField.Views;

public partial class LogoutPage : ContentPage
{
    public LogoutPage()
    {
        InitializeComponent();
        BindingContext = new LogoutViewModel();
    }

    private async void OnLogoutClicked(object? sender, EventArgs e)
    {
        ((LogoutViewModel)BindingContext).SignOut();
        await Shell.Current.GoToAsync("//Welcome");
    }
}
