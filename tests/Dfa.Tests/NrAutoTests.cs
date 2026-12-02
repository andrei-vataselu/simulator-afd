using Xunit;
using Dfa.App.RealApps.NrAuto;

namespace Dfa.Tests;

public class NrAutoTests
{
    private static NrAutoViewModel Screen(string text) => new(null!) { Text = text };

    [Theory]
    [InlineData("B 12 ABC")]
    [InlineData("CJ 45 XYZ")]
    [InlineData("AG 40 FCA")]
    public void Capital_letters_make_the_plate_valid(string plate)
    {
        var screen = Screen(plate);
        Assert.True(screen.IsValid);
        Assert.False(screen.IsBlocked);
    }

    [Theory]
    [InlineData("AG 40 Fca")]
    [InlineData("cj 12 abc")]
    public void Lowercase_letters_are_not_accepted(string plate)
    {
        var screen = Screen(plate);
        Assert.False(screen.IsValid);
        Assert.True(screen.IsBlocked);
        Assert.Contains("litere mari", screen.Message);
    }

    [Theory]
    [InlineData("XY 12 ABC")]
    [InlineData("AX 12 ABC")]
    [InlineData("BA 12 ABC")]
    public void Only_real_county_codes_are_accepted(string plate)
    {
        var screen = Screen(plate);
        Assert.False(screen.IsValid);
        Assert.True(screen.IsBlocked);
    }
}
