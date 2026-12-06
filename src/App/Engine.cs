namespace App;

/// <summary>Runs the shared console game flow.</summary>
public static class Engine
{
    /// <summary>Gets the number of rounds each game prepares.</summary>
    public static int RoundCount => 3;

    /// <summary>Plays the supplied rounds and reports the outcome.</summary>
    /// <param name="description">The rules shown to the player.</param>
    /// <param name="questionsAndAnswers">One row per round, with the question first and answer second.</param>
    public static void Run(string description, string[,] questionsAndAnswers)
    {
        Console.WriteLine("Welcome to the Brain Games!");

        Console.Write("May I have your name? ");
        var userName = Console.ReadLine() ?? string.Empty;
        Console.WriteLine($"Hello, {userName}!");

        Console.WriteLine(description);

        for (var i = 0; i < questionsAndAnswers.GetLength(0); i++)
        {
            var question = questionsAndAnswers[i, 0];
            var systemAnswer = questionsAndAnswers[i, 1];

            Console.WriteLine($"Question: {question}");
            Console.Write("Your answer: ");
            var userAnswer = Console.ReadLine() ?? string.Empty;

            if (!string.Equals(systemAnswer, userAnswer, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine(
                    $"'{userAnswer}' is the wrong answer ;(. The correct answer was '{systemAnswer}'."
                );
                Console.WriteLine($"Let's try again, {userName}!");
                return;
            }

            Console.WriteLine("Correct!");
        }

        Console.WriteLine($"Congratulations, {userName}!");
    }
}
