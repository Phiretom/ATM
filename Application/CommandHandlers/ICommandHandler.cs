using Itmo.ObjectOrientedProgramming.Lab5.Application.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.CommandHandlers;

public interface ICommandHandler
{
    public void SetNext(ICommandHandler nextHandler);

    public ICommand? Handle(string[] parts);
}