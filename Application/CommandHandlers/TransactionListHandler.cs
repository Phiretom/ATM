using Itmo.ObjectOrientedProgramming.Lab5.Application.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.CommandHandlers;

public class TransactionListHandler : CommandHandler
{
    public override ICommand? Handle(string[] parts)
    {
        if (parts[0] == "5")
        {
            return new TransactionListCommand(parts[1], parts[2]);
        }
        else
        {
            return base.Handle(parts);
        }
    }
}