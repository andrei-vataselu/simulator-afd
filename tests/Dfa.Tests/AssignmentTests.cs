namespace Dfa.Tests;

using Avalonia.Headless.XUnit;
using CommunityToolkit.Mvvm.Input;
using Dfa.App;
using Dfa.App.Views.Simulator;
using Dfa.Core.Examples;
using Dfa.Core.Simulation;
using Xunit;

// Checks taken straight from the assignment: the table in section 9, the A1 app and requirement SI-07.
public class AssignmentTests
{
    // Section 9, the six predefined examples: (id, states, accepted words, rejected words).
    [Theory]
    [InlineData("even-a", 2, "|bb|abba", "a|bab")]
    [InlineData("starts-a", 3, "a|abb", "|ba")]
    [InlineData("ends-ab", 3, "ab|bab|aab", "|ba|abb")]
    [InlineData("contains-aba", 4, "aba|babab", "abba|bbb")]
    [InlineData("div3", 3, "0|11|110|1001", "1|10|100")]
    [InlineData("length-3", 3, "|aba|bbbaaa", "a|ab|abab")]
    public void Section_9_example(string id, int states, string accepted, string rejected)
    {
        var dfa = ExampleCatalog.Load(id).Dfa;
        Assert.Equal(states, dfa.States.Count);
        Assert.All(accepted.Split('|'), word => Assert.True(dfa.Accepts(word), $"'{word}' should be accepted"));
        Assert.All(rejected.Split('|'), word => Assert.False(dfa.Accepts(word), $"'{word}' should be rejected"));
    }

    [Theory]
    [InlineData("B 123 ABC", true)]
    [InlineData("B 12 ABC", true)]
    [InlineData("CJ 12 ABC", true)]
    [InlineData("IS 07 XYZ", true)]
    [InlineData("CJ 123 ABC", false)]
    [InlineData("B 1 ABC", false)]
    [InlineData("B123ABC", false)]
    [InlineData("CJ 12 AB", false)]
    public void License_plate_words_from_the_assignment(string plate, bool expected) =>
        Assert.Equal(expected, ExampleCatalog.Load("license-plate").Dfa.Accepts(plate));

    [Fact]
    public void License_plate_has_at_least_15_saved_test_words_of_both_kinds()
    {
        var document = ExampleCatalog.Load("license-plate");
        Assert.True(document.Tests.Count >= 15);
        Assert.Contains(document.Tests, t => t.Expected);
        Assert.Contains(document.Tests, t => !t.Expected);
        Assert.Equal(["B", "L", "C", "_"], document.Dfa.Alphabet);
        Assert.Equal(["L", "C", "_"], document.Dfa.SymbolClasses.Select(c => c.Name));
    }

    // SI-07: editing the automaton during a simulation resets it, with a message.
    [AvaloniaFact]
    public async Task Editing_during_a_simulation_resets_it_with_a_message()
    {
        var window = new MainWindow();
        window.Show();
        var vm = Assert.IsType<MainViewModel>(window.DataContext);
        await ((IAsyncRelayCommand)vm.OpenExampleCommand).ExecuteAsync(ExampleCatalog.All.First(e => e.Id == "even-a"));
        vm.Simulator.Start("abba");
        vm.Simulator.StepForwardCommand.Execute(null);
        Assert.True(vm.Simulator.IsRunning);

        vm.Session.Document.AddState("extra", new Dfa.Core.Documents.Point2(50, 50));

        Assert.False(vm.Simulator.IsRunning);
        Assert.Equal(SimulatorViewModel.ModifiedMessage, vm.Simulator.Message);
    }
}
