namespace Itmo.ObjectOrientedProgramming.Lab5.Domain;

public class Account(string accountNumber, decimal balance, string pin)
{
    public string Number { get; set; } = accountNumber;

    public decimal Balance { get; private set; } = balance;

    public string PinCode { get; set; } = pin;

    public int Id { get; set; }

    public bool Withdraw(decimal amount)
    {
        if (Balance < amount || amount <= 0)
            return false;
        Balance -= amount;
        return true;
    }

    public bool Deposit(decimal amount)
    {
        if (amount <= 0)
            return false;
        Balance += amount;
        return true;
    }
}