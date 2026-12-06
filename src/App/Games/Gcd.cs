namespace App.Games;

/// <summary>The greatest common divisor game.</summary>
public class Gcd
{
    private const int Min = 1;
    private const int Max = 100;

    private static string[] GenerateQnA()
    {
        var number1 = Random.Shared.Next(Min, Max);
        var number2 = Random.Shared.Next(Min, Max);

        return [$"{number1} {number2}", Calc(number1, number2).ToString()];
    }

    private static int Calc(int op1, int op2)
    {
        return op1 % op2 == 0 ? op2 : Calc(op2, op1 % op2);
    }

    /// <summary>Starts a game of finding the greatest common divisor of two numbers.</summary>
    public static void Play()
    {
        const string description = "Find the greatest common divisor of given numbers.";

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
