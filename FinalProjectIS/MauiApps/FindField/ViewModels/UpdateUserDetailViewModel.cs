namespace FindField.ViewModels;

public sealed class UpdateUserDetailViewModel
{
    public string Title => "עדכון פרטים";
    public string Heading => "עדכון פרטים";

    public string DisplayName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
