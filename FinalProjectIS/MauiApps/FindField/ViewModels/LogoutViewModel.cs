namespace FindField.ViewModels;

public sealed class LogoutViewModel : BaseViewModel
{
    public LogoutViewModel() : base("התנתקות")
    {
    }

    public string Heading => "התנתקות";
    public string Description => "האם ברצונך להתנתק?";

    public void SignOut() => Models.AppSession.SignOut();
}
