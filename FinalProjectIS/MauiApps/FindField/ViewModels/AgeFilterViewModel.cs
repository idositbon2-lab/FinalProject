namespace FindField.ViewModels;

public sealed class AgeFilterViewModel : BaseViewModel
{
    public AgeFilterViewModel() : base("סינון גיל")
    {
    }

    public string Heading => "סינון משחקים לפי גיל";
    public string Description => "כאן יהיה אפשר לבחור קבוצת גיל ולמצוא משחקים שמתאימים לה.";
}
