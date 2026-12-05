namespace App;

public class Cli
{
    public static void Greet()
    {
        Console.Write("May I have your name? ");
        var name = Console.ReadLine();
        Console.WriteLine($"Hello, {name}!");
    }
}
