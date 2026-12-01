using FindField.ViewModels;

namespace FindField.Views;

public partial class FieldsPage : ContentPage
{
    public FieldsPage()
    {
        InitializeComponent();
        BindingContext = new FieldsViewModel();
    }
}
