namespace Dfa.Core.Simulation;

using Dfa.Core.Model;

public static class DfaExtensions
{
    public static bool Accepts(this Dfa dfa, string input) =>
        new DfaRun(dfa, input).FinalVerdict == Verdict.Accepted;

    // A trap state: not initial, not final, and every symbol leads back to itself.
    public static bool IsTrap(this Dfa dfa, string state) =>
        dfa.StartState != state
        && !dfa.IsFinal(state)
        && dfa.Alphabet.Any()
        && dfa.Alphabet.All(symbol => dfa.Next(state, symbol) == state);
}
