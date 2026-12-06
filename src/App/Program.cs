using App;
using App.Games;

// Show the menu and run the selected option.
Console.WriteLine("Please enter the game number and press Enter.");
Console.WriteLine("1 - Greet");
Console.WriteLine("2 - Even");
Console.WriteLine("3 - Calc");
Console.WriteLine("4 - Gcd");
Console.WriteLine("5 - Progression");
Console.WriteLine("6 - Prime");
Console.WriteLine("0 - Exit");

Console.Write("Your choice: ");
var userChoice = Console.ReadLine() ?? string.Empty;
Console.WriteLine();

switch (userChoice)
{
    case "1":
        Cli.Greet();
        break;

    case "2":
        Even.Play();
        break;

    case "3":
        Calc.Play();
        break;

    case "4":
        Gcd.Play();
        break;

    case "5":
        Progression.Play();
        break;

    case "6":
        Prime.Play();
        break;

    case "0":
        Console.WriteLine("Goodbye!");
        break;

    default:
        Console.WriteLine("Invalid number entered. Restart the game.");
        break;
}
