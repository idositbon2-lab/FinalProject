using FindField.Models;

namespace FindField.Services;

public interface IDatabaseService
{
    Task InitializeAsync();
    Task<bool> DoesUserExistAsync(string email);
    Task<User?> GetUserAsync(string email);
    Task<bool> RegisterUserAsync(string displayName, string email, string password);
    Task<User?> ValidateUserAsync(string email, string password);
}
