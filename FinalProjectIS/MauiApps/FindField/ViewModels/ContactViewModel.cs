namespace FindField.ViewModels;

public sealed class ContactViewModel
{
    public string Title => "צור קשר";
    public string Heading => "צור קשר";

    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}
