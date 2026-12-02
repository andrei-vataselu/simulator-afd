namespace Dfa.Tests;

using Dfa.Core.Documents;
using Dfa.Core.Examples;
using Dfa.Core.Simulation;
using Xunit;

public class CoreTests
{
    [Fact]
    public void Only_the_capcana_state_is_a_trap()
    {
        var dfa = ExampleCatalog.Load("starts-a").Dfa;
        Assert.True(dfa.IsTrap("capcana"));
        Assert.False(dfa.IsTrap("q0"));
        Assert.False(dfa.IsTrap("q1"));
        Assert.All(ExampleCatalog.Load("even-a").Dfa.States, state => Assert.False(ExampleCatalog.Load("even-a").Dfa.IsTrap(state)));
    }

    [Fact]
    public void Saved_tests_of_every_example_pass()
    {
        foreach (var example in ExampleCatalog.All)
        {
            var document = ExampleCatalog.Load(example.Id);
            var result = BatchTester.Run(document.Dfa, document.Tests);
            var wrong = result.Results.Where(r => !r.Passed).Select(r => $"'{r.Case.Word}'");
            Assert.True(result.Passed == result.Total, $"{example.Id}: " + string.Join(", ", wrong));
        }
    }

    [Fact]
    public void A_wrong_expectation_is_reported_as_failed()
    {
        var dfa = ExampleCatalog.Load("even-a").Dfa;
        var result = BatchTester.Run(dfa, [new TestCase("a", true), new TestCase("", false), new TestCase("aa", true)]);
        Assert.Equal([false, false, true], result.Results.Select(r => r.Passed));
    }

    [Fact]
    public void Every_example_loads()
    {
        Assert.NotEmpty(ExampleCatalog.All);
        foreach (var example in ExampleCatalog.All)
        {
            Assert.NotNull(ExampleCatalog.Load(example.Id));
        }
    }

    [Theory]
    [InlineData("even-a", "", true)]
    [InlineData("even-a", "aa", true)]
    [InlineData("even-a", "a", false)]
    [InlineData("starts-a", "ab", true)]
    [InlineData("starts-a", "ba", false)]
    [InlineData("ends-ab", "bbab", true)]
    [InlineData("ends-ab", "aba", false)]
    [InlineData("contains-aba", "bbabab", true)]
    [InlineData("contains-aba", "abba", false)]
    [InlineData("div3", "110", true)]
    [InlineData("div3", "111", false)]
    [InlineData("length-3", "aaa", true)]
    [InlineData("length-3", "aa", false)]
    public void Example_accepts_the_expected_words(string id, string word, bool expected)
    {
        var dfa = ExampleCatalog.Load(id).Dfa;
        Assert.Equal(expected, dfa.Accepts(word));
    }

    [Theory]
    [InlineData("B 123 ABC", true)]
    [InlineData("CJ 45 XYZ", true)]
    [InlineData("B 123 AB", false)]
    [InlineData("123 B ABC", false)]
    [InlineData("A 12 ABC", false)]
    [InlineData("X 123 ABC", false)]
    [InlineData("B 12 ABC", true)]
    public void License_plate_example(string plate, bool expected)
    {
        var dfa = ExampleCatalog.Load("license-plate").Dfa;
        Assert.Equal(expected, dfa.Accepts(plate));
    }

    [Theory]
    [InlineData("CJ 12 ABC", true)]
    [InlineData("B 123 ABC", true)]
    [InlineData("XY 12 ABC", false)]
    [InlineData("BA 12 ABC", false)]
    [InlineData("X 12 ABC", false)]
    public void License_plate_example_with_county_codes(string plate, bool expected)
    {
        var dfa = ExampleCatalog.Load("license-plate-counties").Dfa;
        Assert.Equal(expected, dfa.Accepts(plate));
    }
}
