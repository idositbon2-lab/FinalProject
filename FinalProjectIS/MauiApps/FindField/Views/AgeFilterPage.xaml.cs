using FindField.ViewModels;

namespace FindField.Views;

public partial class AgeFilterPage : ContentPage
{
    public AgeFilterPage()
    {
        InitializeComponent();
        BindingContext = new AgeFilterViewModel();
    }
}
