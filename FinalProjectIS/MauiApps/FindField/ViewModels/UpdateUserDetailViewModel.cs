namespace FindField.ViewModels;

public sealed class UpdateUserDetailViewModel : BaseViewModel
{
    public UpdateUserDetailViewModel() : base("עדכון פרטים")
    {
    }

    public string Heading => "עדכון פרטים";

    private string _displayName = string.Empty;

    public string DisplayName
    {
        get => _displayName;
        set => SetProperty(ref _displayName, value);
    }

    private string _email = string.Empty;

    public string Email
    {
        get => _email;
        set => SetProperty(ref _email, value);
    }
}
