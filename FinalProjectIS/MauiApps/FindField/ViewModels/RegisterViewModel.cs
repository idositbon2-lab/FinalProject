namespace FindField.ViewModels;

public sealed class RegisterViewModel
{
    public string Title => "הרשמה";
    public string Heading => "הרשמה";

    public string DisplayName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;
}
