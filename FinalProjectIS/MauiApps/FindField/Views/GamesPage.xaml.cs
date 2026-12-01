using FindField.ViewModels;

namespace FindField.Views;

public partial class GamesPage : ContentPage
{
    public GamesPage()
    {
        InitializeComponent();
        BindingContext = new GamesViewModel();
    }
}
