namespace FindField.ViewModels;

public sealed class UpdatePasswordViewModel : BaseViewModel
{
    public UpdatePasswordViewModel() : base("שינוי סיסמה")
    {
    }

    public string Heading => "שינוי סיסמה";

    private string _currentPassword = string.Empty;

    public string CurrentPassword
    {
        get => _currentPassword;
        set => SetProperty(ref _currentPassword, value);
    }

    private string _newPassword = string.Empty;

    public string NewPassword
    {
        get => _newPassword;
        set => SetProperty(ref _newPassword, value);
    }

    private string _confirmPassword = string.Empty;

    public string ConfirmPassword
    {
        get => _confirmPassword;
        set => SetProperty(ref _confirmPassword, value);
    }
}
