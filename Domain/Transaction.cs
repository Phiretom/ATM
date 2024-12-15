namespace Itmo.ObjectOrientedProgramming.Lab5.Domain;

public enum TransactionType
{
    Deposit,
    Withdraw,
}

public class Transaction(int accountId, TransactionType type, decimal amount)
{
    public int AccountNumber { get; set; } = accountId;

    public decimal Amount { get; set; } = amount;

    public TransactionType Type { get; set; } = type;

    public DateTime Date { get; set; } = DateTime.Now;

    public int Id { get; set; }
}