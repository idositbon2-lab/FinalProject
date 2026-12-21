using FindField.Models;
using SQLite;
using System.Security.Cryptography;

namespace FindField.Services;

public class SQLiteDatabaseService : IDatabaseService
{
    private readonly Lazy<Task<SQLiteAsyncConnection>> _database =
        new Lazy<Task<SQLiteAsyncConnection>>(OpenDatabaseAsync);

    public async Task InitializeAsync()
    {
        await _database.Value;
    }

    private static async Task<SQLiteAsyncConnection> OpenDatabaseAsync()
    {
        var connection = new SQLiteAsyncConnection(Constants.DatabasePath, Constants.Flags);

        await connection.CreateTableAsync<User>();
        await connection.CreateTableAsync<Field>();
        await connection.CreateTableAsync<Game>();
        await connection.CreateTableAsync<GameParticipation>();
        await connection.CreateTableAsync<FieldCheckIn>();

        await SeedInitialDataAsync(connection);

        return connection;
    }

    public async Task<User?> GetUserAsync(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return null;

        var connection = await _database.Value;
        var normalizedEmail = email.Trim().ToLowerInvariant();

        return await connection.Table<User>()
            .Where(user => user.Email == normalizedEmail)
            .FirstOrDefaultAsync();
    }

    public async Task<bool> DoesUserExistAsync(string email)
    {
        var user = await GetUserAsync(email);
        return user is not null;
    }

    public async Task<bool> RegisterUserAsync(string displayName, string email, string password)
    {
        if (string.IsNullOrWhiteSpace(displayName) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            return false;
        }

        string normalizedEmail = email.Trim().ToLowerInvariant();

        if (await DoesUserExistAsync(normalizedEmail))
        {
            return false;
        }

        var connection = await _database.Value;

        var user = new User
        {
            DisplayName = displayName.Trim(),
            Email = normalizedEmail,
            PasswordHash = HashPassword(password),
            Role = UserRole.Member
        };

        try
        {
            int rowsInserted = await connection.InsertAsync(user);
            return rowsInserted == 1;
        }
        catch (SQLiteException ex) when (ex.Result == SQLite3.Result.Constraint)
        {
            if (await DoesUserExistAsync(normalizedEmail))
            {
                return false;
            }

            throw;
        }
    }

    private static string HashPassword(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
            password, salt, 600_000, HashAlgorithmName.SHA256, 32);

        return $"{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
    }

    public async Task<User?> ValidateUserAsync(string email, string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            return null;

        var user = await GetUserAsync(email);

        if (user is null || user.IsBlocked ||
            user.Role is not (UserRole.Member or UserRole.Admin))
        {
            return null;
        }

        if (!VerifyPassword(password, user.PasswordHash))
        {
            return null;
        }

        return user;
    }

    private static bool VerifyPassword(string password, string storedPasswordHash)
    {
        string[] parts = storedPasswordHash.Split(':');
        if (parts.Length != 2)
            return false;

        try
        {
            byte[] salt = Convert.FromBase64String(parts[0]);
            byte[] expectedHash = Convert.FromBase64String(parts[1]);
            if (salt.Length != 16 || expectedHash.Length != 32)
                return false;

            byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(
                password, salt, 600_000, HashAlgorithmName.SHA256, 32);

            return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
        }
        catch (FormatException)
        {
            return false;
        }
    }

    private static async Task SeedInitialDataAsync(SQLiteAsyncConnection connection)
    {
        int userCount = await connection.Table<User>().CountAsync();

        if (userCount == 0)
        {
            var admin = new User
            {
                DisplayName = "Admin",
                Email = "admin@findfield.com",
                PasswordHash = HashPassword("Admin123!"),
                Role = UserRole.Admin
            };

            await connection.InsertAsync(admin);
        }
    }
}
