namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Commands;

public class WithdrawCommand(string num, string pin, decimal amount) : ICommand
{
    public void Execute(ATM atm)
    {
        atm.WithdrawAsync(num, pin, amount).Wait();
    }
}