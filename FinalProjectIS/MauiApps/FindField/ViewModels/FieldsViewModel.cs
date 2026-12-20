namespace FindField.ViewModels;

public sealed class FieldsViewModel : BaseViewModel
{
    public FieldsViewModel() : base("מגרשים")
    {
    }

    public string Heading => "מפת מגרשי הכדורגל בעיר";
    public string Description => "כאן יוצגו מיקומי המגרשים וסטטוס התפוסה שלהם בזמן אמת.";
}
