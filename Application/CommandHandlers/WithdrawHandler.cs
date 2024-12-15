using Itmo.ObjectOrientedProgramming.Lab5.Application.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.CommandHandlers;

public class WithdrawHandler : CommandHandler
{
    public override ICommand? Handle(string[] parts)
    {
        if (parts[0] == "4")
        {
            return new WithdrawCommand(parts[1], parts[2], Convert.ToDecimal(parts[3]));
        }
        else
        {
            return base.Handle(parts);
        }
    }
}