using FindField.ViewModels;

namespace FindField.Views;

public partial class ContactPage : ContentPage
{
    public ContactPage()
    {
        InitializeComponent();
        BindingContext = new ContactViewModel();
    }
}
