namespace FindField.Models;

public static class AppSession
{
    public static User? CurrentUser { get; private set; }

    public static UserRole Role => CurrentUser is { IsBlocked: false } user
        ? user.Role
        : UserRole.Guest;

    public static bool IsAdmin => Role == UserRole.Admin;

    public static void SignIn(User user)
    {
        ArgumentNullException.ThrowIfNull(user);
        if (user.IsBlocked || user.Role is not (UserRole.Member or UserRole.Admin))
            throw new InvalidOperationException("This account cannot sign in.");

        CurrentUser = user;
    }

    public static void SignOut() => CurrentUser = null;
}
