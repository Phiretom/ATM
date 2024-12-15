using Itmo.ObjectOrientedProgramming.Lab5.Application;
using Itmo.ObjectOrientedProgramming.Lab5.Infrastructure;

namespace Itmo.ObjectOrientedProgramming.Lab5.UserInterfaces;

public class Program
{
    public static void Main(string[] args)
    {
        string connectionString = "Host=localhost;Port=6432;Database=postgres;Username=postgres;Password=postgres";
        var dbContext = new DbContext(connectionString);
        var atmService = new ATM(dbContext);

        var console = new ConsoleInterface(atmService);
        console.Run();
    }
}