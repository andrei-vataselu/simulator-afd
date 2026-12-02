namespace Dfa.App.Views.Simulator;

// The "Guess" mode score: every answer is confirmed or corrected.
public sealed class GuessGame
{
    public int Correct { get; private set; }

    public int Total { get; private set; }

    public string Score => $"Scor: {Correct} din {Total}";

    public void Clear() => (Correct, Total) = (0, 0);

    public string Answer(string guess, string actual)
    {
        Total++;
        if (guess == actual)
        {
            Correct++;
            return "Corect!";
        }

        return $"Gresit: automatul ajunge in {actual}";
    }
}
