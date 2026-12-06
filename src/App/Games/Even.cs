namespace App.Games;

/// <summary>The even-number game.</summary>
public static class Even
{
    private const int Min = 1;
    private const int Max = 100;

    private static string[] GenerateQnA()
    {
        var question = Random.Shared.Next(Min, Max);
        var answer = IsEven(question) ? "yes" : "no";

        return [question.ToString(), answer];
    }

    private static bool IsEven(int number) => number % 2 == 0;

    /// <summary>Starts a game of identifying even numbers.</summary>
    public static void Play()
    {
        const string description = "Answer 'yes' if the number is even, otherwise answer 'no'.";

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
