namespace FindField.ViewModels;

public sealed class AdminViewModel : BaseViewModel
{
    public AdminViewModel() : base("ניהול משתמשים")
    {
    }

    public string Heading => "ניהול משתמשים";
    public string Description => "רשימת משתמשים";
}
