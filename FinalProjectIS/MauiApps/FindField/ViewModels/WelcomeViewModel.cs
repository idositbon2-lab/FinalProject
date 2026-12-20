namespace FindField.ViewModels;

public sealed class WelcomeViewModel : BaseViewModel
{
    public WelcomeViewModel() : base("ברוכים הבאים")
    {
    }

    public string Heading => "ברוכים הבאים ל־FindField";
    public string Description => "מצאו מגרשים ומשחקי כדורגל באזור שלכם.";
}
