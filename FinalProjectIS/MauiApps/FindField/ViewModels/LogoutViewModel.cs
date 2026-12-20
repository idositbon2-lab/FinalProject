namespace FindField.ViewModels;

public sealed class LogoutViewModel
{
    public string Title => "התנתקות";
    public string Heading => "התנתקות";
    public string Description => "האם ברצונך להתנתק?";

    public void SignOut() => Models.AppSession.SignOut();
}
