namespace Dfa.Tests;

using Dfa.Core.Documents;
using Dfa.Core.Examples;
using Dfa.Core.Model;
using Dfa.Core.Serialization;
using Dfa.Core.Simulation;
using Dfa.Core.Validation;
using Xunit;
using Automat = Dfa.Core.Model.Dfa;

public class RunTests
{
    private static Automat Even() => ExampleCatalog.Load("even-a").Dfa;

    [Fact]
    public void The_execution_table_of_abba_matches_the_assignment()
    {
        var run = new DfaRun(Even(), "abba");
        Assert.Equal(4, run.Steps.Count);
        Assert.Equal(["q1", "q1", "q1", "q0"], run.Steps.Select(s => s.To));
        Assert.Equal(["q0", "q1", "q1", "q1"], run.Steps.Select(s => s.From));
        Assert.Equal([1, 2, 3, 4], run.Steps.Select(s => s.Number));
        Assert.Equal(Verdict.Accepted, run.FinalVerdict);
    }

    [Fact]
    public void Stepping_forward_and_back_moves_the_position()
    {
        var run = new DfaRun(Even(), "ab");
        var changes = 0;
        run.Changed += (_, _) => changes++;

        Assert.True(run.IsAtStart);
        Assert.Equal("q0", run.CurrentState);
        Assert.Null(run.LastStep);
        Assert.Equal("ab", run.RemainingInput);
        Assert.Equal(Verdict.InProgress, run.Verdict);
        Assert.Equal("Pas 0 din 2.", run.Explanation);

        run.StepForward();
        Assert.Equal("q1", run.CurrentState);
        Assert.Equal("b", run.RemainingInput);
        Assert.Equal('a', run.LastStep!.Character);

        run.StepForward();
        Assert.True(run.IsAtEnd);
        Assert.Equal(Verdict.Rejected, run.Verdict);
        Assert.Equal(RejectReason.EndedInNonFinal, run.Reason);
        Assert.Equal("", run.RemainingInput);

        run.StepBack();
        Assert.Equal(1, run.Position);
        run.Reset();
        Assert.True(run.IsAtStart);
        run.RunToEnd();
        Assert.True(run.IsAtEnd);
        Assert.Equal(5, changes);
    }

    [Fact]
    public void Stepping_past_the_ends_does_nothing()
    {
        var run = new DfaRun(Even(), "a");
        Assert.False(run.StepBack());
        run.RunToEnd();
        Assert.False(run.StepForward());
        Assert.Equal(1, run.Position);
    }

    [Fact]
    public void Empty_word_is_accepted_only_when_the_start_is_final()
    {
        Assert.True(Even().Accepts(""));
        Assert.False(ExampleCatalog.Load("starts-a").Dfa.Accepts(""));
        var run = new DfaRun(Even(), "");
        Assert.True(run.IsAtStart);
        Assert.True(run.IsAtEnd);
        Assert.Equal("ACCEPTAT: cuvantul s-a terminat in starea finala q0.", run.Explanation);
    }

    [Fact]
    public void Verdict_explains_a_rejection_in_a_non_final_state()
    {
        var run = new DfaRun(Even(), "a");
        run.RunToEnd();
        Assert.Equal("RESPINS: cuvantul s-a terminat in q1, care nu este stare finala.", run.Explanation);
    }

    [Fact]
    public void A_missing_transition_blocks_the_run_and_names_the_position()
    {
        var dfa = Even();
        dfa.RemoveTransition("q1", "b");
        var run = new DfaRun(dfa, "abab");
        Assert.Equal(2, run.Steps.Count);
        run.RunToEnd();
        Assert.True(run.IsBlocked);
        Assert.Equal(RejectReason.NoTransition, run.Reason);
        Assert.Equal("RESPINS: din q1 nu exista tranzitie pe 'b' (pozitia 2).", run.Explanation);
        Assert.Equal("q1", run.CurrentState);
    }

    [Fact]
    public void A_symbol_outside_the_alphabet_is_rejected_on_the_spot()
    {
        var run = new DfaRun(Even(), "abc");
        run.RunToEnd();
        Assert.Equal(RejectReason.NotInAlphabet, run.Reason);
        Assert.Equal(StepOutcome.NotInAlphabet, run.LastStep!.Outcome);
        Assert.Equal("RESPINS: simbolul 'c' nu apartine alfabetului (pozitia 3).", run.Explanation);
    }

    [Fact]
    public void Without_a_start_state_nothing_is_accepted()
    {
        var dfa = Even();
        dfa.SetStart(null);
        var run = new DfaRun(dfa, "aa");
        Assert.Empty(run.Steps);
        Assert.Equal(Verdict.Rejected, run.FinalVerdict);
        Assert.Equal(RejectReason.NoStartState, run.Reason);
        Assert.Equal("RESPINS: automatul nu are stare initiala.", run.Explanation);
        Assert.Null(run.CurrentState);
    }

    [Fact]
    public void A_class_transition_names_the_class_in_the_message()
    {
        var dfa = ExampleCatalog.Load("license-plate").Dfa;
        var run = new DfaRun(dfa, "B 1 ABC");
        run.RunToEnd();
        Assert.Equal(RejectReason.NoTransition, run.Reason);
        Assert.Contains("clasa", run.Explanation);
        Assert.Contains("pozitia 4", run.Explanation);
    }

    [Fact]
    public void Append_extends_the_run_one_step_at_a_time()
    {
        var run = new DfaRun(Even(), "");
        run.Append('a');
        Assert.Equal("q1", run.CurrentState);
        run.Append('a');
        Assert.Equal(Verdict.Accepted, run.Verdict);
        Assert.Equal("aa", run.Input);
        Assert.Equal(2, run.Steps.Count);
    }

    [Fact]
    public void Characters_typed_after_a_block_add_no_steps_and_RemoveLast_undoes_them()
    {
        var run = new DfaRun(Even(), "");
        run.Append('c');
        run.Append('a');
        run.Append('b');
        Assert.Single(run.Steps);
        Assert.Equal(RejectReason.NotInAlphabet, run.Reason);

        run.RemoveLast();
        run.RemoveLast();
        Assert.Single(run.Steps);
        run.RemoveLast();
        Assert.Empty(run.Steps);
        Assert.Equal("", run.Input);
        Assert.Equal(Verdict.Accepted, run.Verdict);
        run.RemoveLast();
        Assert.Equal("", run.Input);
    }

    [Fact]
    public void RemoveLast_goes_back_through_normal_steps()
    {
        var run = new DfaRun(Even(), "ab");
        var raised = 0;
        run.Changed += (_, _) => raised++;
        run.RemoveLast();
        Assert.Equal("a", run.Input);
        Assert.Equal("q1", run.CurrentState);
        Assert.Equal(1, raised);
    }

    [Theory]
    [InlineData("starts-a", "capcana", true)]
    [InlineData("starts-a", "q0", false)]
    [InlineData("starts-a", "q1", false)]
    [InlineData("even-a", "q1", false)]
    public void Trap_detection(string id, string state, bool expected)
    {
        Assert.Equal(expected, ExampleCatalog.Load(id).Dfa.IsTrap(state));
    }

    [Fact]
    public void An_automaton_without_alphabet_has_no_trap()
    {
        var dfa = new Automat();
        dfa.AddState("x");
        Assert.False(dfa.IsTrap("x"));
    }

    [Fact]
    public void Batch_summary_counts_passed_cases()
    {
        var result = BatchTester.Run(Even(), [new TestCase("", true), new TestCase("a", true), new TestCase("b", false)]);
        Assert.Equal(3, result.Total);
        Assert.Equal(1, result.Passed);
        Assert.Equal([true, false, false], result.Results.Select(r => r.Passed));
    }

    [Fact]
    public void Batch_with_no_cases_is_empty()
    {
        var result = BatchTester.Run(Even(), []);
        Assert.Equal(0, result.Total);
        Assert.Equal(0, result.Passed);
    }

    [Theory]
    [InlineData("div3", "0", true)]
    [InlineData("div3", "1001", true)]
    [InlineData("div3", "1", false)]
    [InlineData("div3", "100", false)]
    [InlineData("length-3", "", true)]
    [InlineData("length-3", "bbbaaa", true)]
    [InlineData("length-3", "abab", false)]
    [InlineData("contains-aba", "babab", true)]
    [InlineData("contains-aba", "bbb", false)]
    [InlineData("ends-ab", "ab", true)]
    [InlineData("ends-ab", "", false)]
    [InlineData("starts-a", "a", true)]
    [InlineData("starts-a", "", false)]
    public void Words_from_the_assignment_table(string id, string word, bool expected)
    {
        Assert.Equal(expected, ExampleCatalog.Load(id).Dfa.Accepts(word));
    }
}

public class ValidatorTests
{
    private static IReadOnlyList<ValidationIssue> Issues(Automat dfa) => DfaValidator.Validate(dfa);

    [Fact]
    public void Empty_automaton_has_blocking_errors()
    {
        var issues = Issues(new Automat());
        Assert.Contains(issues, i => i.Code == "NO_STATES" && i.Severity == Severity.Error);
        Assert.Contains(issues, i => i.Code == "EMPTY_ALPHABET" && i.Severity == Severity.Error);
        Assert.False(DfaValidator.CanSimulate(issues));
    }

    [Fact]
    public void Missing_start_state_is_an_error()
    {
        var dfa = ExampleCatalog.Load("even-a").Dfa;
        dfa.SetStart(null);
        var issues = Issues(dfa);
        Assert.Contains(issues, i => i.Code == "NO_START" && i.Severity == Severity.Error);
        Assert.False(DfaValidator.CanSimulate(issues));
    }

    [Fact]
    public void Unreachable_state_is_only_a_warning()
    {
        var dfa = ExampleCatalog.Load("even-a").Dfa;
        dfa.AddState("izolat");
        var issues = Issues(dfa);
        var warning = Assert.Single(issues, i => i.Code == "UNREACHABLE");
        Assert.Equal("izolat", warning.State);
        Assert.Equal(Severity.Warning, warning.Severity);
        Assert.True(DfaValidator.CanSimulate(issues));
    }

    [Fact]
    public void No_final_state_is_a_warning()
    {
        var dfa = ExampleCatalog.Load("even-a").Dfa;
        dfa.SetFinal("q0", false);
        var issues = Issues(dfa);
        Assert.Contains(issues, i => i.Code == "NO_FINAL" && i.Severity == Severity.Warning);
        Assert.True(DfaValidator.CanSimulate(issues));
    }

    [Fact]
    public void Missing_transitions_are_listed_as_info()
    {
        var dfa = ExampleCatalog.Load("even-a").Dfa;
        dfa.RemoveTransition("q1", "b");
        var info = Assert.Single(Issues(dfa), i => i.Code == "MISSING_TRANSITION");
        Assert.Equal(Severity.Info, info.Severity);
        Assert.Equal("q1", info.State);
        Assert.Equal("b", info.Symbol);
    }

    [Fact]
    public void Every_shipped_example_can_be_simulated_and_has_no_errors_or_warnings()
    {
        foreach (var example in ExampleCatalog.All)
        {
            var issues = Issues(ExampleCatalog.Load(example.Id).Dfa);
            Assert.True(
                issues.All(i => i.Severity == Severity.Info), $"{example.Id}: " + string.Join("; ", issues.Where(i => i.Severity != Severity.Info).Select(i => i.Message)));
        }
    }
}

public class GeneratorTests
{
    [Fact]
    public void First_words_come_shortest_first()
    {
        var dfa = ExampleCatalog.Load("even-a").Dfa;
        Assert.Equal(["", "b", "aa", "bb"], LanguageGenerator.FirstAccepted(dfa, 4));
    }

    [Fact]
    public void A_finite_language_stops_early()
    {
        var dfa = ExampleCatalog.Load("length-3").Dfa;
        Assert.Equal(["", "aaa", "aab"], LanguageGenerator.FirstAccepted(dfa, 3));
        var words = LanguageGenerator.FirstAccepted(dfa, 5, maxLength: 0);
        Assert.Equal([""], words);
    }

    [Fact]
    public void Count_zero_gives_nothing_and_negative_arguments_throw()
    {
        var dfa = ExampleCatalog.Load("even-a").Dfa;
        Assert.Empty(LanguageGenerator.FirstAccepted(dfa, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => LanguageGenerator.FirstAccepted(dfa, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => LanguageGenerator.FirstAccepted(dfa, 1, -1));
    }

    [Fact]
    public void Every_generated_word_is_accepted()
    {
        foreach (var id in new[] { "div3", "ends-ab", "contains-aba", "starts-a" })
        {
            var dfa = ExampleCatalog.Load(id).Dfa;
            var words = LanguageGenerator.FirstAccepted(dfa, 8);
            Assert.Equal(8, words.Count);
            Assert.All(words, w => Assert.True(dfa.Accepts(w), $"{id}: {w}"));
        }
    }

    [Fact]
    public void Without_a_start_state_or_final_states_the_language_is_empty()
    {
        var dfa = ExampleCatalog.Load("even-a").Dfa;
        dfa.SetFinal("q0", false);
        Assert.Empty(LanguageGenerator.FirstAccepted(dfa, 3));
        dfa.SetFinal("q0", true);
        dfa.SetStart(null);
        Assert.Empty(LanguageGenerator.FirstAccepted(dfa, 3));
    }

    [Fact]
    public void A_class_contributes_its_first_character()
    {
        var dfa = ExampleCatalog.Load("license-plate").Dfa;
        var word = Assert.Single(LanguageGenerator.FirstAccepted(dfa, 1));
        Assert.True(dfa.Accepts(word));
        Assert.All(word, c => Assert.Contains(c, "AB0 "));
    }

    [Fact]
    public void An_empty_class_never_appears_in_words()
    {
        var dfa = new Automat();
        dfa.AddSymbolClass(new SymbolClass("X", ""));
        dfa.AddSymbol("a");
        dfa.AddState("s");
        dfa.SetStart("s");
        dfa.SetFinal("s", true);
        dfa.AddTransition("s", "X", "s");
        dfa.AddTransition("s", "a", "s");
        Assert.Equal(["", "a", "aa"], LanguageGenerator.FirstAccepted(dfa, 3));
    }
}

public class JsonTests
{
    [Fact]
    public void Every_example_survives_a_round_trip()
    {
        foreach (var example in ExampleCatalog.All)
        {
            var original = ExampleCatalog.Load(example.Id);
            var json = DfaJson.Serialize(original);
            var loaded = DfaJson.Deserialize(json);
            Assert.True(loaded.Ok, $"{example.Id}: " + string.Join(" ", loaded.Errors));
            Assert.Equal(json, DfaJson.Serialize(loaded.Document!));
            Assert.Equal(original.Tests, loaded.Document!.Tests);
            Assert.Equal(original.Descriptions, loaded.Document.Descriptions);
        }
    }

    [Theory]
    [InlineData("", "JSON valid")]
    [InlineData("{ nu e json", "JSON valid")]
    [InlineData("[1, 2]", "nu este un automat")]
    [InlineData("{\"format\":\"altceva\",\"version\":1}", "nu este un automat")]
    [InlineData("{\"format\":\"dfa-simulator\"}", "version")]
    [InlineData("{\"format\":\"dfa-simulator\",\"version\":\"unu\"}", "version")]
    [InlineData("{\"format\":\"dfa-simulator\",\"version\":99}", "versiune mai noua")]
    public void Corrupt_files_give_an_error_message_not_an_exception(string json, string expectedPart)
    {
        var result = DfaJson.Deserialize(json);
        Assert.False(result.Ok);
        Assert.Null(result.Document);
        Assert.Contains(result.Errors, e => e.Contains(expectedPart));
    }

    [Fact]
    public void Missing_required_fields_are_reported()
    {
        var result = DfaJson.Deserialize("{\"format\":\"dfa-simulator\",\"version\":1}");
        Assert.False(result.Ok);
        Assert.Contains(result.Errors, e => e.Contains("alphabet"));
        Assert.Contains(result.Errors, e => e.Contains("states"));
    }

    [Fact]
    public void Inconsistent_content_is_reported()
    {
        const string json = """
        {
          "format": "dfa-simulator", "version": 1, "name": "x",
          "alphabet": ["a", "a"],
          "states": ["q0", "q0", "q1"],
          "start": "nu-exista",
          "finals": ["fantoma"],
          "transitions": [
            { "from": "q0", "symbol": "a", "to": "q1" },
            { "from": "q0", "symbol": "a", "to": "q0" },
            { "from": "q0", "symbol": "z", "to": "q1" },
            { "from": "zz", "symbol": "a", "to": "q1" }
          ],
          "layout": { "q0": { "x": "sus", "y": 1 } },
          "descriptions": { "zz": "text" },
          "tests": [ { "word": "a" } ]
        }
        """;
        var result = DfaJson.Deserialize(json);
        Assert.False(result.Ok);
        Assert.True(result.Errors.Count >= 5, string.Join(" | ", result.Errors));
        Assert.Contains(result.Errors, e => e.Contains("de doua ori"));
    }

    [Fact]
    public void Wrongly_typed_fields_are_reported()
    {
        const string json = """
        {
          "format": "dfa-simulator", "version": 1, "name": 5,
          "alphabet": "a",
          "symbolClasses": [ 1, { "name": "C" } ],
          "states": [ 1 ],
          "transitions": { },
          "tests": [ "a" ]
        }
        """;
        var result = DfaJson.Deserialize(json);
        Assert.False(result.Ok);
        Assert.NotEmpty(result.Errors);
    }

    [Fact]
    public void A_class_missing_from_the_alphabet_is_reported()
    {
        const string json = """
        {
          "format": "dfa-simulator", "version": 1, "name": "x",
          "symbolClasses": [ { "name": "C", "chars": "012" } ],
          "alphabet": ["a"], "states": ["q0"], "start": "q0"
        }
        """;
        var result = DfaJson.Deserialize(json);
        Assert.False(result.Ok);
        Assert.Contains(result.Errors, e => e.Contains("'C'"));
    }

    [Fact]
    public void A_minimal_file_without_layout_still_loads()
    {
        const string json = """
        {
          "format": "dfa-simulator", "version": 1,
          "alphabet": ["a"], "states": ["q0", "q1"], "start": "q0", "finals": ["q1"],
          "transitions": [ { "from": "q0", "symbol": "a", "to": "q1" } ]
        }
        """;
        var result = DfaJson.Deserialize(json);
        Assert.True(result.Ok, string.Join(" ", result.Errors));
        Assert.Equal(2, result.Document!.Layout.Count);
        Assert.True(result.Document.Dfa.Accepts("a"));
    }

    [Fact]
    public void Save_then_load_a_file()
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(dir.FullName, "par.dfa.json");
            var document = ExampleCatalog.Load("even-a");
            Assert.True(DfaJson.SaveFile(document, path).Ok);
            Assert.False(File.Exists(path + ".tmp"));

            var loaded = DfaJson.LoadFile(path);
            Assert.True(loaded.Ok);
            Assert.Equal("Numar par de a", loaded.Document!.Name);
            Assert.True(loaded.Document.Dfa.Accepts("abba"));

            // fara nume in fisier, numele vine din numele fisierului
            File.WriteAllText(
                Path.Combine(dir.FullName, "x.dfa.json"),
                "{\"format\":\"dfa-simulator\",\"version\":1,\"alphabet\":[\"a\"],\"states\":[\"s\"]}");
            Assert.Equal("x", DfaJson.LoadFile(Path.Combine(dir.FullName, "x.dfa.json")).Document!.Name);
            File.WriteAllText(
                Path.Combine(dir.FullName, "y.json"),
                "{\"format\":\"dfa-simulator\",\"version\":1,\"alphabet\":[\"a\"],\"states\":[\"s\"]}");
            Assert.Equal("y.json", DfaJson.LoadFile(Path.Combine(dir.FullName, "y.json")).Document!.Name);
        }
        finally
        {
            dir.Delete(recursive: true);
        }
    }

    [Fact]
    public void A_missing_file_is_an_error_message()
    {
        var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"), "lipsa.dfa.json");
        var result = DfaJson.LoadFile(path);
        Assert.False(result.Ok);
        Assert.Contains("Nu s-a putut deschide", result.Errors[0]);
    }

    [Fact]
    public void Saving_into_a_missing_folder_fails_cleanly()
    {
        var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"), "x.dfa.json");
        var result = DfaJson.SaveFile(DfaDocument.CreateEmpty(), path);
        Assert.False(result.Ok);
        Assert.Contains("Nu s-a putut salva", result.Error);
    }

    [Fact]
    public void Unknown_example_id_is_an_argument_error()
    {
        Assert.Throws<ArgumentException>(() => ExampleCatalog.Load("nu-exista"));
    }
}
