namespace FindField.ViewModels;

public sealed class LoginViewModel
{
    public string Title => "התחברות";
    public string Heading => "התחברות";

    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
