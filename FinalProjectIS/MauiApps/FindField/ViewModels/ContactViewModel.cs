namespace FindField.ViewModels;

public sealed class ContactViewModel : BaseViewModel
{
    public ContactViewModel() : base("צור קשר")
    {
    }

    public string Heading => "צור קשר";

    private string _name = string.Empty;

    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    private string _email = string.Empty;

    public string Email
    {
        get => _email;
        set => SetProperty(ref _email, value);
    }

    private string _message = string.Empty;

    public string Message
    {
        get => _message;
        set => SetProperty(ref _message, value);
    }
}
