namespace Dfa.Tests;

using Dfa.Core.Documents;
using Dfa.Core.Model;
using Xunit;
using Automat = Dfa.Core.Model.Dfa;

public class ModelTests
{
    // a, b; q0 --a--> q1, q1 --a--> q0, b = bucla; q0 initiala si finala
    private static Automat EvenA()
    {
        var dfa = new Automat();
        dfa.AddSymbol("a");
        dfa.AddSymbol("b");
        dfa.AddState("q0");
        dfa.AddState("q1");
        dfa.SetStart("q0");
        dfa.SetFinal("q0", true);
        dfa.AddTransition("q0", "a", "q1");
        dfa.AddTransition("q1", "a", "q0");
        dfa.AddTransition("q0", "b", "q0");
        dfa.AddTransition("q1", "b", "q1");
        return dfa;
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Empty_state_name_is_refused(string name)
    {
        Assert.False(new Automat().AddState(name).Ok);
    }

    [Fact]
    public void Duplicate_state_name_is_refused()
    {
        var dfa = EvenA();
        var result = dfa.AddState("q0");
        Assert.False(result.Ok);
        Assert.Contains("q0", result.Error);
        Assert.Equal(2, dfa.States.Count);
    }

    [Fact]
    public void Second_transition_on_same_symbol_is_refused_with_a_message()
    {
        var dfa = EvenA();
        var result = dfa.AddTransition("q0", "a", "q0");
        Assert.False(result.Ok);
        Assert.Equal("Din q0 exista deja o tranzitie pe 'a' spre q1.", result.Error);
        Assert.Equal("q1", dfa.Next("q0", "a"));
    }

    [Fact]
    public void A_group_of_symbols_is_added_all_or_nothing()
    {
        var dfa = new Automat();
        dfa.AddSymbol("a");
        dfa.AddSymbol("b");
        dfa.AddState("q0");
        dfa.AddState("q1");
        dfa.AddTransition("q0", "b", "q0");

        Assert.False(dfa.AddTransitions("q0", ["a", "b"], "q1").Ok);
        Assert.Null(dfa.Next("q0", "a"));

        Assert.False(dfa.AddTransitions("q1", ["a", "a"], "q0").Ok);
        Assert.Null(dfa.Next("q1", "a"));
    }

    [Fact]
    public void Transition_needs_known_states_and_symbols()
    {
        var dfa = EvenA();
        Assert.False(dfa.AddTransition("zz", "a", "q0").Ok);
        Assert.False(dfa.AddTransition("q0", "a", "zz").Ok);
        Assert.False(dfa.AddTransition("q0", "c", "q0").Ok);
        Assert.False(dfa.RemoveTransition("zz", "a").Ok);
        Assert.False(dfa.RemoveTransition("q0", "c").Ok);
    }

    [Fact]
    public void Removing_a_missing_transition_fails_and_an_existing_one_works()
    {
        var dfa = EvenA();
        Assert.True(dfa.RemoveTransition("q0", "a").Ok);
        Assert.False(dfa.RemoveTransition("q0", "a").Ok);
        Assert.Null(dfa.Next("q0", "a"));
    }

    [Fact]
    public void Removing_a_state_drops_its_transitions_and_roles()
    {
        var dfa = EvenA();
        Assert.True(dfa.RemoveState("q1").Ok);
        Assert.Null(dfa.Next("q0", "a"));
        Assert.Equal("q0", dfa.Next("q0", "b"));
        Assert.True(dfa.RemoveState("q0").Ok);
        Assert.Null(dfa.StartState);
        Assert.Empty(dfa.FinalStates);
        Assert.False(dfa.RemoveState("q0").Ok);
    }

    [Fact]
    public void Renaming_a_state_updates_transitions_start_and_finals()
    {
        var dfa = EvenA();
        Assert.True(dfa.RenameState("q0", "par").Ok);
        Assert.Equal("par", dfa.StartState);
        Assert.True(dfa.IsFinal("par"));
        Assert.Equal("par", dfa.Next("q1", "a"));
        Assert.Equal("q1", dfa.Next("par", "a"));
        Assert.Equal("par", dfa.Next("par", "b"));
        Assert.Null(dfa.Next("q0", "a"));
    }

    [Fact]
    public void Rename_checks_its_arguments()
    {
        var dfa = EvenA();
        Assert.False(dfa.RenameState("zz", "x").Ok);
        Assert.False(dfa.RenameState("q0", "q1").Ok);
        Assert.False(dfa.RenameState("q0", "").Ok);
        Assert.True(dfa.RenameState("q0", "q0").Ok);
    }

    [Fact]
    public void Start_and_final_need_an_existing_state()
    {
        var dfa = EvenA();
        Assert.False(dfa.SetStart("zz").Ok);
        Assert.False(dfa.SetFinal("zz", true).Ok);
        Assert.True(dfa.SetStart(null).Ok);
        Assert.Null(dfa.StartState);
        Assert.True(dfa.SetFinal("q0", false).Ok);
        Assert.False(dfa.IsFinal("q0"));
    }

    [Fact]
    public void Edges_group_symbols_with_same_source_and_target()
    {
        var dfa = EvenA();
        var loop = Assert.Single(dfa.Edges, e => e.From == "q0" && e.To == "q0");
        Assert.Equal(["b"], loop.Symbols);

        dfa.RemoveTransition("q0", "b");
        dfa.AddTransition("q0", "b", "q1");
        var edge = Assert.Single(dfa.Edges, e => e.From == "q0" && e.To == "q1");
        Assert.Equal(["a", "b"], edge.Symbols);
    }

    [Fact]
    public void Clone_is_independent_of_the_original()
    {
        var dfa = EvenA();
        var copy = dfa.Clone();
        copy.RemoveState("q1");
        copy.AddSymbolClass(new SymbolClass("D", "0123"));
        Assert.Equal(2, dfa.States.Count);
        Assert.Equal("q1", dfa.Next("q0", "a"));
        Assert.Empty(dfa.SymbolClasses);
        Assert.Equal(3, copy.Alphabet.Count);
    }

    [Theory]
    [InlineData("ab")]
    [InlineData("")]
    public void A_simple_symbol_is_exactly_one_character(string symbol)
    {
        Assert.False(new Automat().AddSymbol(symbol).Ok);
    }

    [Fact]
    public void Symbols_cannot_be_added_twice_or_inside_a_class()
    {
        var dfa = new Automat();
        Assert.True(dfa.AddSymbol("a").Ok);
        Assert.False(dfa.AddSymbol("a").Ok);

        Assert.True(dfa.AddSymbolClass(SymbolClass.FromRanges("C", "0-9")).Ok);
        Assert.False(dfa.AddSymbol("5").Ok);
        Assert.False(dfa.AddSymbolClass(SymbolClass.FromRanges("D", "5-7")).Ok);
        Assert.False(dfa.AddSymbolClass(SymbolClass.FromRanges("C", "x")).Ok);
        Assert.False(dfa.AddSymbolClass(SymbolClass.FromRanges("E", "a")).Ok);
    }

    [Fact]
    public void SymbolOf_maps_characters_to_class_or_symbol()
    {
        var dfa = new Automat();
        dfa.AddSymbol("a");
        dfa.AddSymbolClass(SymbolClass.FromRanges("C", "0-9"));
        Assert.Equal("a", dfa.SymbolOf('a'));
        Assert.Equal("C", dfa.SymbolOf('7'));
        Assert.Null(dfa.SymbolOf('x'));
        // numele clasei nu e un simbol de intrare in sine
        Assert.Null(dfa.SymbolOf('C'));
    }

    [Fact]
    public void A_symbol_in_use_cannot_be_removed()
    {
        var dfa = EvenA();
        var result = dfa.RemoveSymbol("a");
        Assert.False(result.Ok);
        Assert.Contains("2 tranzitii", result.Error);

        dfa.RemoveTransition("q0", "a");
        dfa.RemoveTransition("q1", "a");
        Assert.True(dfa.RemoveSymbol("a").Ok);
        Assert.False(dfa.RemoveSymbol("a").Ok);
    }

    [Fact]
    public void Removing_a_class_removes_it_from_the_alphabet()
    {
        var dfa = new Automat();
        dfa.AddSymbolClass(SymbolClass.FromRanges("C", "0-9"));
        Assert.True(dfa.RemoveSymbol("C").Ok);
        Assert.Empty(dfa.SymbolClasses);
        Assert.Empty(dfa.Alphabet);
    }

    [Theory]
    [InlineData("A-C", "ABC")]
    [InlineData("C-A", "ABC")]
    [InlineData("a-cx", "abcx")]
    [InlineData("0-2-", "012-")]
    [InlineData("aa", "a")]
    [InlineData("", "")]
    public void Ranges_expand_to_characters(string ranges, string expected)
    {
        var symbolClass = SymbolClass.FromRanges("X", ranges);
        Assert.Equal(expected, symbolClass.Characters);
        Assert.All(expected, c => Assert.True(symbolClass.Contains(c)));
        Assert.False(symbolClass.Contains('#'));
    }

    [Fact]
    public void OpResult_carries_the_error()
    {
        Assert.True(OpResult.Success.Ok);
        Assert.Null(OpResult.Success.Error);
        var fail = OpResult.Fail("nu merge");
        Assert.False(fail.Ok);
        Assert.Equal("nu merge", fail.Error);
    }
}

public class DocumentTests
{
    private static DfaDocument Small()
    {
        var doc = DfaDocument.CreateEmpty("test");
        doc.AddSymbol("a");
        doc.AddSymbol("b");
        doc.AddState(new Point2(10, 10));
        doc.AddState(new Point2(100, 10));
        doc.SetStart("q0");
        doc.SetFinal("q1", true);
        doc.AddTransitions("q0", ["a"], "q1");
        return doc;
    }

    [Fact]
    public void New_states_get_the_first_free_q_name()
    {
        var doc = DfaDocument.CreateEmpty();
        doc.AddState(new Point2(0, 0));
        doc.AddState(new Point2(0, 0));
        doc.AddState(new Point2(0, 0));
        doc.RemoveState("q1");
        doc.AddState(new Point2(5, 5));
        Assert.Equal(["q0", "q2", "q1"], doc.Dfa.States);
        Assert.Equal(new Point2(5, 5), doc.Layout["q1"]);
        Assert.False(doc.Layout.ContainsKey("zz"));
    }

    [Fact]
    public void Rename_moves_layout_and_description()
    {
        var doc = Small();
        doc.SetDescription("q0", "inceput");
        Assert.True(doc.RenameState("q0", "start").Ok);
        Assert.Equal("inceput", doc.Descriptions["start"]);
        Assert.False(doc.Descriptions.ContainsKey("q0"));
        Assert.Equal(new Point2(10, 10), doc.Layout["start"]);
        Assert.False(doc.RenameState("start", "q1").Ok);
    }

    [Fact]
    public void Removing_a_state_clears_layout_and_description()
    {
        var doc = Small();
        doc.SetDescription("q1", "final");
        doc.RemoveState("q1");
        Assert.False(doc.Layout.ContainsKey("q1"));
        Assert.False(doc.Descriptions.ContainsKey("q1"));
        Assert.False(doc.RemoveState("q1").Ok);
    }

    [Fact]
    public void Move_changes_only_the_layout()
    {
        var doc = Small();
        var kinds = new List<DocumentChangeKind>();
        doc.Changed += (_, e) => kinds.Add(e.Kind);
        Assert.True(doc.MoveState("q0", new Point2(3, 4)).Ok);
        Assert.Equal(new Point2(3, 4), doc.Layout["q0"]);
        Assert.False(doc.MoveState("zz", new Point2(0, 0)).Ok);
        Assert.Equal([DocumentChangeKind.Layout], kinds);
    }

    [Fact]
    public void An_empty_description_removes_it()
    {
        var doc = Small();
        Assert.True(doc.SetDescription("q0", "text").Ok);
        Assert.True(doc.SetDescription("q0", "  ").Ok);
        Assert.False(doc.Descriptions.ContainsKey("q0"));
        Assert.False(doc.SetDescription("zz", "x").Ok);
    }

    [Fact]
    public void SetTransition_replaces_clears_and_keeps_the_old_one_on_failure()
    {
        var doc = Small();
        Assert.True(doc.SetTransition("q0", "a", "q0").Ok);
        Assert.Equal("q0", doc.Dfa.Next("q0", "a"));
        Assert.True(doc.SetTransition("q0", "a", "q0").Ok);

        Assert.False(doc.SetTransition("q0", "a", "zz").Ok);
        Assert.Equal("q0", doc.Dfa.Next("q0", "a"));

        Assert.True(doc.SetTransition("q0", "a", null).Ok);
        Assert.Null(doc.Dfa.Next("q0", "a"));
        Assert.True(doc.SetTransition("q0", "a", null).Ok);

        Assert.True(doc.SetTransition("q1", "b", "q0").Ok);
        Assert.False(doc.SetTransition("q1", "c", "q0").Ok);
    }

    [Fact]
    public void RemoveEdge_deletes_every_symbol_of_the_arrow()
    {
        var doc = Small();
        doc.AddTransitions("q0", ["b"], "q1");
        Assert.True(doc.RemoveEdge("q0", "q1").Ok);
        Assert.Null(doc.Dfa.Next("q0", "a"));
        Assert.Null(doc.Dfa.Next("q0", "b"));
        Assert.False(doc.RemoveEdge("q0", "q1").Ok);
        Assert.False(doc.RemoveEdge("zz", "q1").Ok);
        Assert.False(doc.RemoveEdge("q0", "zz").Ok);
    }

    [Fact]
    public void CompleteWithTrap_fills_every_missing_transition_once()
    {
        var doc = Small();
        Assert.True(doc.CompleteWithTrap(new Point2(50, 50)).Ok);

        var dfa = doc.Dfa;
        Assert.Contains("capcana", dfa.States);
        Assert.False(dfa.IsFinal("capcana"));
        foreach (var state in dfa.States)
        {
            Assert.All(dfa.Alphabet, symbol => Assert.NotNull(dfa.Next(state, symbol)));
        }

        Assert.Equal("capcana", dfa.Next("q0", "b"));
        Assert.Equal("q1", dfa.Next("q0", "a"));
        Assert.False(doc.CompleteWithTrap(new Point2(0, 0)).Ok);
    }

    [Fact]
    public void CompleteWithTrap_refuses_when_the_name_is_taken()
    {
        var doc = Small();
        doc.AddState("capcana", new Point2(0, 0));
        Assert.False(doc.CompleteWithTrap(new Point2(0, 0)).Ok);
    }

    [Fact]
    public void Tests_are_stored_and_reported()
    {
        var doc = Small();
        var kinds = new List<DocumentChangeKind>();
        doc.Changed += (_, e) => kinds.Add(e.Kind);
        doc.SetTests([new TestCase("a", true), new TestCase("", false)]);
        Assert.Equal(2, doc.Tests.Count);
        Assert.Equal([DocumentChangeKind.Tests], kinds);
    }

    [Fact]
    public void Failed_edits_do_not_raise_Changed()
    {
        var doc = Small();
        var raised = 0;
        doc.Changed += (_, _) => raised++;
        doc.AddState("q0", new Point2(0, 0));
        doc.SetStart("zz");
        doc.AddSymbol("ab");
        Assert.Equal(0, raised);
    }

    [Fact]
    public void Clone_and_RestoreFrom_copy_everything()
    {
        var doc = Small();
        doc.SetDescription("q0", "x");
        doc.SetTests([new TestCase("a", true)]);
        var snapshot = doc.Clone();

        doc.RemoveState("q0");
        doc.Name = "altceva";
        doc.RestoreFrom(snapshot);

        Assert.Equal("test", doc.Name);
        Assert.Contains("q0", doc.Dfa.States);
        Assert.Equal("x", doc.Descriptions["q0"]);
        Assert.Single(doc.Tests);
        Assert.Equal(new Point2(10, 10), doc.Layout["q0"]);
    }
}

public class HistoryTests
{
    [Fact]
    public void Undo_and_redo_walk_through_the_edits()
    {
        var doc = DfaDocument.CreateEmpty();
        var history = new DocumentHistory(doc);
        Assert.False(history.CanUndo);
        Assert.False(history.CanRedo);

        doc.AddState(new Point2(0, 0));
        doc.AddState(new Point2(1, 1));
        Assert.True(history.CanUndo);

        history.Undo();
        Assert.Equal(["q0"], doc.Dfa.States);
        Assert.True(history.CanRedo);

        history.Undo();
        Assert.Empty(doc.Dfa.States);
        Assert.False(history.CanUndo);

        history.Redo();
        history.Redo();
        Assert.Equal(["q0", "q1"], doc.Dfa.States);
        Assert.False(history.CanRedo);
    }

    [Fact]
    public void A_new_edit_clears_the_redo_stack()
    {
        var doc = DfaDocument.CreateEmpty();
        var history = new DocumentHistory(doc);
        doc.AddState(new Point2(0, 0));
        history.Undo();
        Assert.True(history.CanRedo);
        doc.AddState(new Point2(0, 0));
        Assert.False(history.CanRedo);
    }

    [Fact]
    public void Undo_and_redo_with_nothing_to_do_are_harmless()
    {
        var doc = DfaDocument.CreateEmpty();
        var history = new DocumentHistory(doc);
        history.Undo();
        history.Redo();
        Assert.Empty(doc.Dfa.States);
    }

    [Fact]
    public void Capacity_drops_the_oldest_snapshots()
    {
        var doc = DfaDocument.CreateEmpty();
        var history = new DocumentHistory(doc, capacity: 2);
        for (var i = 0; i < 4; i++)
        {
            doc.AddState(new Point2(i, i));
        }

        history.Undo();
        history.Undo();
        Assert.False(history.CanUndo);
        Assert.Equal(2, doc.Dfa.States.Count);
    }

    [Fact]
    public void Clear_forgets_the_past_and_notifies()
    {
        var doc = DfaDocument.CreateEmpty();
        var history = new DocumentHistory(doc);
        var raised = 0;
        history.Changed += (_, _) => raised++;
        doc.AddState(new Point2(0, 0));
        history.Undo();
        history.Clear();
        Assert.False(history.CanUndo);
        Assert.False(history.CanRedo);
        Assert.Equal(3, raised);

        doc.AddState(new Point2(0, 0));
        history.Undo();
        Assert.Empty(doc.Dfa.States);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Capacity_must_be_positive(int capacity)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new DocumentHistory(DfaDocument.CreateEmpty(), capacity));
    }
}
