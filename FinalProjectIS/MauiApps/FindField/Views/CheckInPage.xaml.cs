using FindField.ViewModels;

namespace FindField.Views;

public partial class CheckInPage : ContentPage
{
    public CheckInPage()
    {
        InitializeComponent();
        BindingContext = new CheckInViewModel();
    }
}
