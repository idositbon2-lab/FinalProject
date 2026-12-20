namespace FindField.ViewModels;

public sealed class UpdatePasswordViewModel
{
    public string Title => "שינוי סיסמה";
    public string Heading => "שינוי סיסמה";

    public string CurrentPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;
}
