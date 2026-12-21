using FindField.Views;

namespace FindField;

public partial class AppShell : Shell
{
    public AppShell(LoginPage loginPage, RegisterPage registerPage)
    {
        InitializeComponent();
        LoginScreen.Content = loginPage;
        RegisterScreen.Content = registerPage;
    }
}
