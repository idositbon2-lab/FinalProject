namespace FindField.ViewModels;

public sealed class AboutViewModel : BaseViewModel
{
    public AboutViewModel() : base("אודות")
    {
    }

    public string Heading => "אודות FindField";
    public string Description => "FindField היא אפליקציה למציאת מגרשי כדורגל, פתיחת משחקים והצטרפות למשחקים לפי קבוצת גיל.";
}
