namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Commands;

public class CreateAccountCommand(string num, string pin) : ICommand
{
    public void Execute(ATM atm)
    {
        atm.CreateAccountAsync(num, pin).Wait();
    }
}