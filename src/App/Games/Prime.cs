namespace App.Games;

/// <summary>The prime-number game.</summary>
public class Prime
{
    private const int Min = 1;
    private const int Max = 1000;

    private static string[] GenerateQnA()
    {
        var number = Random.Shared.Next(Min, Max);
        var answer = IsPrime(number) ? "yes" : "no";
        return [number.ToString(), answer];
    }

    private static bool IsPrime(int number)
    {
        if (number <= 1)
            return false;
        if (number == 2)
            return true;
        if (number % 2 == 0)
            return false;

        var boundary = (int)Math.Floor(Math.Sqrt(number));

        for (int i = 3; i <= boundary; i += 2)
            if (number % i == 0)
                return false;

        return true;
    }

    /// <summary>Starts a game of identifying prime numbers.</summary>
    public static void Play()
    {
        const string description = "Answer 'yes' if given number is prime. Otherwise answer 'no'.";

        var questionsAndAnswers = new string[Engine.RoundCount, 2];
        for (var i = 0; i < Engine.RoundCount; i++)
        {
            var nextQnA = GenerateQnA();
            questionsAndAnswers[i, 0] = nextQnA[0];
            questionsAndAnswers[i, 1] = nextQnA[1];
        }

        Engine.Run(description, questionsAndAnswers);
    }
}
