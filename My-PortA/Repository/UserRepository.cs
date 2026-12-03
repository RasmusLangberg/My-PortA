using Microsoft.Data.SqlClient;
using System.Data;
using My_PortA.Model;

namespace My_PortA.Repository;

public class UserRepository : IUserRepository
{
    private readonly string _connectionString;

    public UserRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    // Modtager et User-objekt og gemmer dets oplysninger i databasen.
    public async Task CreateUser(User user)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        string sql = """
            INSERT INTO dbo.[User]
                (Username, FirstName, LastName, Role, PasswordHash)
            OUTPUT INSERTED.UserId
            VALUES
                (@Username, @FirstName, @LastName, @Role, @PasswordHash);
            """;

        using var command = new SqlCommand(sql, connection);

        command.Parameters.Add("@Username", SqlDbType.NVarChar, 100)
            .Value = user.Username;

        command.Parameters.Add("@FirstName", SqlDbType.NVarChar, 100)
            .Value = user.FirstName;

        command.Parameters.Add("@LastName", SqlDbType.NVarChar, 100)
            .Value = user.LastName;

        command.Parameters.Add("@Role", SqlDbType.Int)
            .Value = (int)user.Role;

        command.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 500)
            .Value = user.PasswordHash;

        user.UserId = (int)(await command.ExecuteScalarAsync())!;
    }

    // Henter alle brugere fra databasen med SELECT.
    public async Task<List<User>> ReadAll()
    {
        List<User> users = new List<User>();

        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        string sql = """
            SELECT UserId, Username, FirstName, LastName, Role, PasswordHash
            FROM dbo.[User]
            ORDER BY Username;
            """;

        using var command = new SqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            User user = new User(
                reader.GetString(1),
                reader.GetString(2),
                reader.GetString(3),
                (UserRole)reader.GetInt32(4),
                reader.GetString(5));

            user.UserId = reader.GetInt32(0);

            users.Add(user);
        }

        return users;
    }

    // Finder en bruger ud fra brugernavnet via where
    public async Task<User?> GetByUsername(string username)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        string sql = """
            SELECT UserId, Username, FirstName, LastName, Role, PasswordHash
            FROM dbo.[User]
            WHERE Username = @Username;
            """;

        using var command = new SqlCommand(sql, connection);

        command.Parameters.Add("@Username", SqlDbType.NVarChar, 100)
            .Value = username;

        using var reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            User user = new User(
                reader.GetString(1),
                reader.GetString(2),
                reader.GetString(3),
                (UserRole)reader.GetInt32(4),
                reader.GetString(5));

            user.UserId = reader.GetInt32(0);

            return user;
        }

        return null;
    }

    // Opdaterer brugerens oplysninger i databasen.
    public async Task UpdateUser(User user)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        string sql = """
            UPDATE dbo.[User]
            SET Username = @Username,
                FirstName = @FirstName,
                LastName = @LastName,
                Role = @Role
            WHERE UserId = @UserId;
            """;

        using var command = new SqlCommand(sql, connection);

        command.Parameters.Add("@Username", SqlDbType.NVarChar, 100)
            .Value = user.Username;

        command.Parameters.Add("@FirstName", SqlDbType.NVarChar, 100)
            .Value = user.FirstName;

        command.Parameters.Add("@LastName", SqlDbType.NVarChar, 100)
            .Value = user.LastName;

        command.Parameters.Add("@Role", SqlDbType.Int)
            .Value = (int)user.Role;

        command.Parameters.Add("@UserId", SqlDbType.Int)
            .Value = user.UserId;

        await command.ExecuteNonQueryAsync();
    }

    // Sletter brugeren i databasen med det modtagne UserId.
    public async Task DeleteUser(int userId)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        string sql = """
            DELETE FROM dbo.[User]
            WHERE UserId = @UserId;
            """;

        using var command = new SqlCommand(sql, connection);

        command.Parameters.Add("@UserId", SqlDbType.Int)
            .Value = userId;

        await command.ExecuteNonQueryAsync();
    }
}