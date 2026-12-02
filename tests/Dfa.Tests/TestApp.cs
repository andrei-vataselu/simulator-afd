using Avalonia;
using Avalonia.Headless;
using Dfa.App;
using Dfa.Tests;

[assembly: AvaloniaTestApplication(typeof(TestApp))]

namespace Dfa.Tests;

public static class TestApp
{
    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<Dfa.App.App>().UseHeadless(new AvaloniaHeadlessPlatformOptions());
}
