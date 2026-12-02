namespace Dfa.Core.Examples;

using Dfa.Core.Documents;
using Dfa.Core.Serialization;

public static class ExampleCatalog
{
    // An example is listed only once its embedded {id}.dfa.json exists.
    private static readonly ExampleInfo[] _known =
    [
        new("even-a", "Numar par de a"),
        new("starts-a", "Incepe cu a"),
        new("ends-ab", "Se termina in ab"),
        new("contains-aba", "Contine aba"),
        new("div3", "Numere binare divizibile cu 3"),
        new("length-3", "Lungime multiplu de 3"),
        new("license-plate", "Numar de inmatriculare (NrAuto)"),
        new("license-plate-counties", "Numar de inmatriculare cu coduri de judet (NrAuto)"),
    ];

    public static IReadOnlyList<ExampleInfo> All { get; } =
        [.. _known.Where(e => typeof(ExampleCatalog).Assembly.GetManifestResourceInfo(ResourceName(e.Id)) is not null)];

    public static DfaDocument Load(string id)
    {
        using var stream = typeof(ExampleCatalog).Assembly.GetManifestResourceStream(ResourceName(id))
            ?? throw new ArgumentException($"There is no example with id '{id}'.", nameof(id));
        using var reader = new StreamReader(stream);

        var result = DfaJson.Deserialize(reader.ReadToEnd());
        return result.Document
            ?? throw new InvalidOperationException($"Example '{id}' is broken: {string.Join(" ", result.Errors)}");
    }

    private static string ResourceName(string id) => $"{id}.dfa.json";
}
