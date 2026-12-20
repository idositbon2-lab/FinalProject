using FindField.ViewModels;

namespace FindField.Views;

public partial class UpdatePasswordPage : ContentPage
{
    public UpdatePasswordPage()
    {
        InitializeComponent();
        BindingContext = new UpdatePasswordViewModel();
    }
}
