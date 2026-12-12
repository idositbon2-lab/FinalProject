using SQLite;

namespace FindField.Models;

public enum UserRole
{
    Guest = 0,
    Member = 1,
    Admin = 2
}

[Table("Users")]
public sealed class User
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull]
    public string DisplayName { get; set; } = string.Empty;

    // Normalize to lowercase before saving or looking up an email.
    [NotNull, Unique]
    public string Email { get; set; } = string.Empty;

    [NotNull]
    public string PasswordHash { get; set; } = string.Empty;

    public UserRole Role { get; set; } = UserRole.Member;
    public bool IsBlocked { get; set; }
}
