using FindField.ViewModels;

namespace FindField.Views;

public partial class NewGamePage : ContentPage
{
    public NewGamePage()
    {
        InitializeComponent();
        BindingContext = new NewGameViewModel();
    }
}
