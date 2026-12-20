namespace FindField.ViewModels;

public sealed class CheckInViewModel : BaseViewModel
{
    public CheckInViewModel() : base("צ׳ק־אין")
    {
    }

    public string Heading => "עדכון נוכחות במגרש";
    public string Description => "כאן יהיה אפשר לדווח על הגעה למגרש ולעדכן את סטטוס התפוסה שלו.";
}
