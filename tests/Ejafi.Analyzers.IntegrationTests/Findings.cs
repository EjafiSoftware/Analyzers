using System.Text.Json;

namespace Ejafi.Analyzers.IntegrationTests;

/// <summary>Holds the rule IDs a sample build reported, read from the compiler's SARIF log.</summary>
public sealed class Findings
{
    public static readonly Findings None = new(Array.Empty<Finding>().ToLookup(finding => finding.File, finding => finding.Rule));

    private readonly ILookup<string, string> _rulesByFile;

    private Findings(ILookup<string, string> rulesByFile) => _rulesByFile = rulesByFile;

    public IEnumerable<string> For(string file) => _rulesByFile[file].Distinct();

    public static async Task<Findings> ReadAsync(string path)
    {
        await using var stream = File.OpenRead(path);
        using var log = await JsonDocument.ParseAsync(stream, cancellationToken: TestContext.Current.CancellationToken);
        return new(log.RootElement
            .GetProperty("runs")[0]
            .GetProperty("results")
            .EnumerateArray()
            .Where(result => result.TryGetProperty("locations", out _))
            .Select(ReadFinding)
            .ToLookup(finding => finding.File, finding => finding.Rule));
    }

    private static Finding ReadFinding(JsonElement result)
    {
        var location = result
            .GetProperty("locations")[0]
            .GetProperty("physicalLocation")
            .GetProperty("artifactLocation")
            .GetProperty("uri")
            .GetString();
        return new(Path.GetFileName(location) ?? string.Empty, result.GetProperty("ruleId").GetString() ?? string.Empty);
    }
}
