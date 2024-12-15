using Itmo.ObjectOrientedProgramming.Lab5.Domain;
using Npgsql;

namespace Itmo.ObjectOrientedProgramming.Lab5.Infrastructure;

public class TransactionRepository(string connectionString) : ITransactionRepository
{
    public async Task<IEnumerable<Transaction>> GetTransactionsByAccountIdAsync(int accountId)
    {
        var transactions = new List<Transaction>();

        using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync().ConfigureAwait(false);

        var command = new NpgsqlCommand("SELECT * FROM transactions WHERE account_id = @accountId", connection);
        command.Parameters.AddWithValue("accountId", accountId);

        using NpgsqlDataReader reader = await command.ExecuteReaderAsync().ConfigureAwait(false);
        while (await reader.ReadAsync().ConfigureAwait(false))
        {
            string typeString = reader.GetString(reader.GetOrdinal("type"));
            if (Enum.TryParse(typeof(TransactionType), typeString, out object? type))
            {
                transactions.Add(new Transaction(
                    reader.GetInt32(reader.GetOrdinal("account_id")),
                    (TransactionType)type,
                    reader.GetDecimal(reader.GetOrdinal("amount")))
                {
                    Id = reader.GetInt32(reader.GetOrdinal("id")),
                    Date = reader.GetDateTime(reader.GetOrdinal("date")),
                });
            }
            else
            {
                throw new Exception($"Invalid transaction type: {typeString}");
            }
        }

        return transactions;
    }

    public async Task AddTransactionAsync(Transaction transaction)
    {
        using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync().ConfigureAwait(false);

        var command = new NpgsqlCommand("INSERT INTO transactions (account_id, type, amount, date) VALUES (@accountId, @type, @amount, @date)", connection);
        command.Parameters.AddWithValue("accountId", transaction.AccountNumber);
        command.Parameters.AddWithValue("type", transaction.Type.ToString());
        command.Parameters.AddWithValue("amount", transaction.Amount);
        command.Parameters.AddWithValue("date", transaction.Date);

        await command.ExecuteNonQueryAsync().ConfigureAwait(false);
    }
}