namespace App.Games;

/// <summary>The arithmetic game.</summary>
public static class Calc
{
    private static readonly Dictionary<string, Func<int, int, int>> Operations = new()
    {
        { "+", (op1, op2) => op1 + op2 },
        { "-", (op1, op2) => op1 - op2 },
        { "*", (op1, op2) => op1 * op2 },
    };

    private const int Min = 1;
    private const int Max = 10;

    private static string[] GenerateQnA()
    {
        var operand1 = Random.Shared.Next(Min, Max);
        var operand2 = Random.Shared.Next(Min, Max);
        var operatorIndex = Random.Shared.Next(Operations.Count);

        var entry = Operations.ElementAt(operatorIndex);
        return [$"{operand1} {entry.Key} {operand2}", entry.Value(operand1, operand2).ToString()];
    }

    /// <summary>Starts a game of solving arithmetic expressions.</summary>
    public static void Play()
    {
        const string description = "What is the result of the expression?";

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
