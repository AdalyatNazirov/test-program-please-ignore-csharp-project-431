namespace App.Games;

/// <summary>The arithmetic progression game.</summary>
public class Progression
{
    private const int Min = 1;
    private const int Max = 30;
    private const int ProgressionRateMax = 10;
    private const int ProgressionLengthMin = 5;
    private const int ProgressionLengthMax = 10;

    private static string[] GenerateQnA()
    {
        var start = Random.Shared.Next(Min, Max);
        var rate = Random.Shared.Next(1, ProgressionRateMax + 1);
        var progressionLength = Random.Shared.Next(ProgressionLengthMin, ProgressionLengthMax + 1);

        var progression = Enumerable
            .Range(0, progressionLength)
            .Select(index => start + index * rate)
            .Select(item => item.ToString())
            .ToArray();

        var replacementIndex = Random.Shared.Next(progressionLength);
        var replacementItem = progression[replacementIndex];
        progression[replacementIndex] = "..";

        return [String.Join(" ", progression).Trim(), replacementItem];
    }

    /// <summary>Starts a game of finding missing terms in arithmetic progressions.</summary>
    public static void Play()
    {
        const string description = "What number is missing in the progression?";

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
