namespace FindField.ViewModels;

public sealed class GamesViewModel : BaseViewModel
{
    public GamesViewModel() : base("משחקים פעילים")
    {
    }

    public string Heading => "משחקים שמחפשים שחקנים";
    public string Description => "כאן יהיה אפשר למצוא משחקים שחסרים בהם שחקנים ולבחור משחק להצטרפות.";
}
