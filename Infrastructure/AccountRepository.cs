using Itmo.ObjectOrientedProgramming.Lab5.Domain;
using Npgsql;

namespace Itmo.ObjectOrientedProgramming.Lab5.Infrastructure;

public class AccountRepository(string connectionString) : IAccountRepository
{
    public async Task<Account?> GetAccountByNumberAsync(string accountNumber)
    {
        using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync().ConfigureAwait(false);

        var command = new NpgsqlCommand("SELECT * FROM accounts WHERE account_number = @accountNumber", connection);
        command.Parameters.AddWithValue("accountNumber", accountNumber);

        using NpgsqlDataReader reader = await command.ExecuteReaderAsync().ConfigureAwait(false);
        if (await reader.ReadAsync().ConfigureAwait(false))
        {
            return new Account(
                reader.GetString(reader.GetOrdinal("account_number")),
                reader.GetDecimal(reader.GetOrdinal("balance")),
                reader.GetString(reader.GetOrdinal("pin_code")))
                { Id = reader.GetInt32(reader.GetOrdinal("id")) };
        }

        return null;
    }

    public async Task<IEnumerable<Account>> GetAllAccountsAsync()
    {
        var accounts = new List<Account>();

        using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync().ConfigureAwait(false);

        var command = new NpgsqlCommand("SELECT * FROM accounts", connection);
        using NpgsqlDataReader reader = await command.ExecuteReaderAsync().ConfigureAwait(false);
        while (await reader.ReadAsync().ConfigureAwait(false))
        {
            accounts.Add(new Account(
                reader.GetString(reader.GetOrdinal("account_number")),
                reader.GetDecimal(reader.GetOrdinal("balance")),
                reader.GetString(reader.GetOrdinal("pin_code")))
                { Id = reader.GetInt32(reader.GetOrdinal("id")) });
        }

        return accounts;
    }

    public async Task AddAccountAsync(Account account)
    {
        using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync().ConfigureAwait(false);

        var command = new NpgsqlCommand("INSERT INTO accounts (account_number, balance, pin_code) VALUES (@accountNumber, @balance, @pinCode)", connection);
        command.Parameters.AddWithValue("accountNumber", account.Number);
        command.Parameters.AddWithValue("balance", account.Balance);
        command.Parameters.AddWithValue("pinCode", account.PinCode);

        await command.ExecuteNonQueryAsync().ConfigureAwait(false);
    }

    public async Task UpdateAccountAsync(Account account)
    {
        using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync().ConfigureAwait(false);

        var command = new NpgsqlCommand("UPDATE accounts SET balance = @balance WHERE id = @id", connection);
        command.Parameters.AddWithValue("balance", account.Balance);
        command.Parameters.AddWithValue("id", account.Id);

        await command.ExecuteNonQueryAsync().ConfigureAwait(false);
    }

    public async Task<string> GetAdminPasswordAsync()
    {
        using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync().ConfigureAwait(false);

        var command = new NpgsqlCommand("SELECT pin_code FROM accounts WHERE account_number = @accountNumber", connection);
        command.Parameters.AddWithValue("accountNumber", "admin");

        using NpgsqlDataReader reader = await command.ExecuteReaderAsync().ConfigureAwait(false);
        await reader.ReadAsync().ConfigureAwait(false);
        return reader.GetString(reader.GetOrdinal("pin_code"));
    }
}