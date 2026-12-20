namespace FindField.ViewModels;

public sealed class NewGameViewModel : BaseViewModel
{
    public NewGameViewModel() : base("פתיחת משחק")
    {
    }

    public string Heading => "פתיחת משחק חדש";
    public string Description => "כאן יהיה אפשר לבחור מגרש, שעה וקבוצת גיל למשחק חדש.";
}
