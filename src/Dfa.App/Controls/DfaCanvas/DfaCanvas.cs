namespace Dfa.App.Controls;

using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Media;
using Dfa.Core.Documents;

// Properties and events; painting is in DfaCanvas.Drawing.cs.
public sealed partial class DfaCanvas : UserControl
{
    public static readonly StyledProperty<DfaDocument?> DocumentProperty =
        AvaloniaProperty.Register<DfaCanvas, DfaDocument?>(nameof(Document));

    public static readonly StyledProperty<CanvasMode> ModeProperty =
        AvaloniaProperty.Register<DfaCanvas, CanvasMode>(nameof(Mode));

    public static readonly StyledProperty<string?> HighlightedStateProperty =
        AvaloniaProperty.Register<DfaCanvas, string?>(nameof(HighlightedState));

    public static readonly StyledProperty<HighlightKind> HighlightKindProperty =
        AvaloniaProperty.Register<DfaCanvas, HighlightKind>(nameof(HighlightKind));

    public static readonly StyledProperty<EdgeRef?> HighlightedEdgeProperty =
        AvaloniaProperty.Register<DfaCanvas, EdgeRef?>(nameof(HighlightedEdge));

    public static readonly StyledProperty<string?> SelectedStateProperty =
        AvaloniaProperty.Register<DfaCanvas, string?>(nameof(SelectedState), defaultBindingMode: BindingMode.TwoWay);

    static DfaCanvas()
    {
        AffectsRender<DfaCanvas>(
            DocumentProperty, SelectedStateProperty, HighlightedStateProperty, HighlightKindProperty, HighlightedEdgeProperty,
            ForegroundProperty, FontFamilyProperty);
        AffectsMeasure<DfaCanvas>(DocumentProperty);
    }

    public DfaCanvas()
    {
        // A background, so clicks on empty areas reach the canvas, and focus for the Delete key.
        Background = Brushes.Transparent;
        Focusable = true;

        // The theme brushes are read while painting, so a theme switch (Settings ▸ Theme) repaints.
        ActualThemeVariantChanged += (_, _) => InvalidateVisual();
    }

    public event EventHandler<string>? StateClicked;

    public event EventHandler<string>? StatusMessage;

    public DfaDocument? Document
    {
        get => GetValue(DocumentProperty);
        set => SetValue(DocumentProperty, value);
    }

    public CanvasMode Mode
    {
        get => GetValue(ModeProperty);
        set => SetValue(ModeProperty, value);
    }

    public string? HighlightedState
    {
        get => GetValue(HighlightedStateProperty);
        set => SetValue(HighlightedStateProperty, value);
    }

    public HighlightKind HighlightKind
    {
        get => GetValue(HighlightKindProperty);
        set => SetValue(HighlightKindProperty, value);
    }

    public EdgeRef? HighlightedEdge
    {
        get => GetValue(HighlightedEdgeProperty);
        set => SetValue(HighlightedEdgeProperty, value);
    }

    public string? SelectedState
    {
        get => GetValue(SelectedStateProperty);
        set => SetValue(SelectedStateProperty, value);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == DocumentProperty)
        {
            if (change.OldValue is DfaDocument old)
            {
                old.Changed -= OnDocumentChanged;
            }

            if (change.NewValue is DfaDocument document)
            {
                document.Changed += OnDocumentChanged;
            }
        }
    }

    private void OnDocumentChanged(object? sender, DocumentChangedEventArgs e)
    {
        // The selection may point at something that was just removed (Delete, undo, a replaced document).
        if (SelectedState is { } state && Document?.Dfa.States.Contains(state) != true)
        {
            SelectedState = null;
        }

        _selectedEdge = null;
        InvalidateMeasure();
        InvalidateVisual();
    }

    private void OnStateClicked(string state) => StateClicked?.Invoke(this, state);

    private void OnStatusMessage(string text) => StatusMessage?.Invoke(this, text);
}
