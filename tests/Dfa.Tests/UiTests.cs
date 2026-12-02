namespace Dfa.Tests;

using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.VisualTree;
using CommunityToolkit.Mvvm.Input;
using Dfa.App;
using Dfa.Core.Examples;
using Xunit;

public class UiTests
{
    private static MainWindow Open()
    {
        var window = new MainWindow();
        window.Show();
        return window;
    }

    [AvaloniaFact]
    public void Window_has_the_three_romanian_tabs()
    {
        var window = Open();
        var tabs = window.GetVisualDescendants().OfType<TabItem>().Select(t => t.Header?.ToString() ?? "").ToArray();
        Assert.Equal(["Editare", "Simulare", "Teste"], tabs);
    }

    [AvaloniaFact]
    public void Tabs_have_no_underline_bar()
    {
        var window = Open();
        var pipes = window.GetVisualDescendants().OfType<Border>().Where(b => b.Name == "PART_SelectedPipe").ToList();
        Assert.NotEmpty(pipes);
        Assert.All(pipes, pipe => Assert.Equal(0, pipe.Opacity));
    }

    [AvaloniaFact]
    public void Empty_document_shows_the_start_hint()
    {
        var window = Open();
        var texts = window.GetVisualDescendants().OfType<TextBlock>().Select(t => t.Text).ToList();
        Assert.Contains("Incepe cu o stare", texts);
    }

    [AvaloniaFact]
    public async Task Opening_an_example_hides_the_hint_and_fills_the_table()
    {
        var window = Open();
        var vm = Assert.IsType<MainViewModel>(window.DataContext);

        await ((IAsyncRelayCommand)vm.OpenExampleCommand).ExecuteAsync(ExampleCatalog.All[0]);

        Assert.False(vm.IsDocumentEmpty);
        Assert.NotEmpty(vm.Table.Rows);
    }

    [AvaloniaFact]
    public async Task Simulation_reports_accepted_and_rejected()
    {
        var window = Open();
        var vm = Assert.IsType<MainViewModel>(window.DataContext);
        await ((IAsyncRelayCommand)vm.OpenExampleCommand).ExecuteAsync(ExampleCatalog.All.First(e => e.Id == "even-a"));

        vm.Simulator.Start("aa");
        vm.Simulator.RunToEndCommand.Execute(null);
        Assert.True(vm.Simulator.IsAccepted);

        vm.Simulator.Start("a");
        vm.Simulator.RunToEndCommand.Execute(null);
        Assert.True(vm.Simulator.IsRejected);
    }

    [AvaloniaFact]
    public async Task Batch_tab_marks_each_row_and_follows_a_changed_expectation()
    {
        var window = Open();
        var vm = Assert.IsType<MainViewModel>(window.DataContext);
        await ((IAsyncRelayCommand)vm.OpenExampleCommand).ExecuteAsync(ExampleCatalog.All.First(e => e.Id == "even-a"));
        var tests = vm.BatchTests;

        tests.RunTestsCommand.Execute(null);
        Assert.Equal("6 din 6 corecte", tests.Summary);
        Assert.All(tests.Rows, row => Assert.True(row.IsPassed));

        // 'a' has an odd number of a, so expecting it to be accepted must fail.
        tests.Rows.First(r => r.Word == "a").Expected = true;
        Assert.All(tests.Rows, row => Assert.Null(row.Passed));
        tests.RunTestsCommand.Execute(null);
        Assert.Equal("5 din 6 corecte", tests.Summary);
        Assert.True(tests.Rows.First(r => r.Word == "a").IsFailed);
    }

    [AvaloniaFact]
    public void Light_and_dark_theme_brushes_resolve()
    {
        var window = Open();
        foreach (var variant in new[] { Avalonia.Styling.ThemeVariant.Light, Avalonia.Styling.ThemeVariant.Dark })
        {
            window.RequestedThemeVariant = variant;
            foreach (var key in new[] { "Brush.Accent", "Brush.Surface", "Brush.Text", "Brush.CanvasPaper" })
            {
                Assert.True(window.TryFindResource(key, variant, out var value) && value is not null, $"{key} in {variant}");
            }
        }
    }
}
