using FindField.ViewModels;

namespace FindField.Views;

public partial class UpdateUserDetailPage : ContentPage
{
    public UpdateUserDetailPage()
    {
        InitializeComponent();
        BindingContext = new UpdateUserDetailViewModel();
    }
}
