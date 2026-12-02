namespace Dfa.App;

using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Dfa.App.Controls;
using Dfa.App.Services;
using Dfa.App.Views.Editor;
using Dfa.App.Views.Settings;
using Dfa.App.Views.Simulator;
using Dfa.App.Views.TransitionTable;
using Dfa.Core.Documents;
using Dfa.Core.Examples;
using Dfa.Core.Serialization;

public sealed partial class MainViewModel : ObservableObject
{
    private const double TrapGap = 150;

    private readonly IDialogService _dialogs;

    [ObservableProperty]
    private int _selectedTabIndex;

    [ObservableProperty]
    private string _statusMessage = "Gata";

    public MainViewModel(IDialogService dialogs, IThemeService theme)
    {
        _dialogs = dialogs;
        Settings = new SettingsViewModel(theme);
        Navigation = new NavigationService(this, Session);
        Editor = new EditorViewModel(Session, dialogs);
        Table = new TransitionTableViewModel(Session);
        Simulator = new SimulatorViewModel(Session, dialogs);
        BatchTests = new BatchTestViewModel(Session);
        BatchTests.OpenInSimulatorRequested += (_, word) =>
        {
            Navigation.ShowTab(MainTab.Simulator);
            Simulator.Start(word);
        };

        Simulator.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(SimulatorViewModel.RequestedCanvasMode))
            {
                OnPropertyChanged(nameof(CurrentCanvasMode));
            }
        };

        Session.PropertyChanged += OnSessionPropertyChanged;
        Session.DocumentReplaced += (_, _) =>
        {
            OnPropertyChanged(nameof(Title));
            OnPropertyChanged(nameof(IsDocumentEmpty));
        };
        Session.DocumentEdited += (_, _) => OnPropertyChanged(nameof(IsDocumentEmpty));
        Session.History.Changed += (_, _) =>
        {
            UndoCommand.NotifyCanExecuteChanged();
            RedoCommand.NotifyCanExecuteChanged();
        };
    }

    public DocumentSession Session { get; } = new();

    // the canvas follows the simulator only on the Simulate tab.
    public CanvasMode CurrentCanvasMode =>
        SelectedTabIndex == (int)MainTab.Simulator ? Simulator.RequestedCanvasMode : CanvasMode.Edit;

    public INavigationService Navigation { get; }

    public EditorViewModel Editor { get; }

    public TransitionTableViewModel Table { get; }

    public SimulatorViewModel Simulator { get; }

    public BatchTestViewModel BatchTests { get; }

    // Settings ▸ Theme (light / dark / follow the OS), remembered between runs.
    public SettingsViewModel Settings { get; }

    public IReadOnlyList<ExampleInfo> Examples => ExampleCatalog.All;

    // No states yet: the canvas shows its empty state (how to add a state and a transition).
    public bool IsDocumentEmpty => Session.Document.Dfa.States.Count == 0;

    public string Title => $"{Session.Document.Name}{(Session.IsDirty ? "*" : "")} - Simulator AFD";

    [RelayCommand]
    private async Task NewAsync()
    {
        if (await ConfirmDiscardAsync())
        {
            Session.Replace(DfaDocument.CreateEmpty(), null);
            StatusMessage = "Automat nou.";
        }
    }

    [RelayCommand]
    private async Task OpenAsync()
    {
        if (!await ConfirmDiscardAsync() || await _dialogs.PickOpenFileAsync() is not { } path)
        {
            return;
        }

        var result = DfaJson.LoadFile(path);
        if (result.Document is null)
        {
            await _dialogs.ShowErrorsAsync("Fisierul nu a putut fi deschis", result.Errors);
            return;
        }

        Session.Replace(result.Document, path);
        StatusMessage = $"Deschis {path}";
    }

    [RelayCommand]
    private async Task OpenExampleAsync(ExampleInfo example)
    {
        if (await ConfirmDiscardAsync())
        {
            Session.Replace(ExampleCatalog.Load(example.Id), null);
            StatusMessage = $"Exemplu: {example.Title}";
        }
    }

    [RelayCommand]
    private Task SaveAsync() => SaveCoreAsync(Session.FilePath);

    [RelayCommand]
    private Task SaveAsAsync() => SaveCoreAsync(null);

    // the drawing as an image; format is "png" or "svg" (the menu's CommandParameter).
    [RelayCommand]
    private async Task ExportImageAsync(string format)
    {
        if (await _dialogs.PickSaveImageAsync($"{Session.Document.Name}.{format}") is not { } path)
        {
            return;
        }

        var result = format == "svg"
            ? DfaCanvasSvg.SaveSvg(Session.Document, path)
            : DfaCanvasImage.SavePng(Session.Document, path);
        if (!result.Ok)
        {
            await _dialogs.ShowErrorAsync(result.Error!);
            return;
        }

        StatusMessage = $"Exportat {path}";
    }

    // DfaCanvas.StateClicked goes to the simulator (the "Guess" mode).
    [RelayCommand]
    private void StateClicked(string state) => Simulator.OnStateClicked(state);

    [RelayCommand]
    private void ShowNrAuto() => Navigation.ShowNrAuto();

    // undo / redo (Ctrl+Z / Ctrl+Y), enabled by CanUndo / CanRedo.
    [RelayCommand(CanExecute = nameof(CanUndo))]
    private void Undo() => Session.History.Undo();

    [RelayCommand(CanExecute = nameof(CanRedo))]
    private void Redo() => Session.History.Redo();

    private bool CanUndo() => Session.History.CanUndo;

    private bool CanRedo() => Session.History.CanRedo;

    // the trap state goes to the right of the drawing, at the states' average height.
    [RelayCommand]
    private void CompleteWithTrap()
    {
        var layout = Session.Document.Layout.Values;
        var position = Session.Document.Layout.Count == 0
            ? new Point2(TrapGap, TrapGap)
            : new Point2(layout.Max(p => p.X) + TrapGap, layout.Average(p => p.Y));
        if (Session.Document.CompleteWithTrap(position).Error is { } error)
        {
            StatusMessage = error;
        }
    }

    // DfaCanvas.StatusMessage: errors and info while editing.
    [RelayCommand]
    private void ShowStatus(string text) => StatusMessage = text;

    // Returns false when the current document must be kept (unsaved changes and the save was cancelled or failed).
    // Also used by NavigationService.OpenInSimulator ("Show automaton" from NrAuto).
    public async Task<bool> ConfirmDiscardAsync() =>
        !Session.IsDirty || !await _dialogs.ConfirmAsync("Salvezi modificarile?") || await SaveCoreAsync(Session.FilePath);

    private async Task<bool> SaveCoreAsync(string? path)
    {
        path ??= await _dialogs.PickSaveFileAsync(Session.Document.Name + ".dfa.json");
        if (path is null)
        {
            return false;
        }

        var result = DfaJson.SaveFile(Session.Document, path);
        if (!result.Ok)
        {
            await _dialogs.ShowErrorAsync(result.Error!);
            return false;
        }

        Session.FilePath = path;
        Session.IsDirty = false;
        StatusMessage = $"Salvat {path}";
        return true;
    }

    // Leaving the Simulate tab stops the simulation, so nothing stays highlighted on the drawing.
    partial void OnSelectedTabIndexChanged(int value)
    {
        if (value != (int)MainTab.Simulator)
        {
            Simulator.Stop();
        }

        OnPropertyChanged(nameof(CurrentCanvasMode));
    }

    private void OnSessionPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(DocumentSession.IsDirty))
        {
            OnPropertyChanged(nameof(Title));
        }
    }
}
