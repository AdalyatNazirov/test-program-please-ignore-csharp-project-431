namespace App;

/// <summary>Greets the player by name.</summary>
public class Cli
{
    /// <summary>Asks for the player's name and prints a greeting.</summary>
    public static void Greet()
    {
        Console.WriteLine("Welcome to the Brain Games!");
        Console.Write("May I have your name? ");
        var name = Console.ReadLine();
        Console.WriteLine($"Hello, {name}!");
    }
}
