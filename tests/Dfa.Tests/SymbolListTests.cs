using Dfa.App.Controls;
using Xunit;

namespace Dfa.Tests;

public class SymbolListTests
{
    [Theory]
    [InlineData("A,B", "A, B")]
    [InlineData("A,B,C", "A–C")]
    [InlineData("A,C,D,E,H", "A, C–E, H")]
    [InlineData("ab,cd,ef", "ab, cd, ef")]
    public void Label_shortens_runs_of_three_or_more(string symbols, string expected) =>
        Assert.Equal(expected, SymbolList.Label(SymbolList.Parse(symbols)));
}
