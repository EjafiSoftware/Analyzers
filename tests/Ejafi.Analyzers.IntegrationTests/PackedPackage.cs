using System.Diagnostics;
using System.Reflection;

namespace Ejafi.Analyzers.IntegrationTests;

/// <summary>Packs the package once and builds each sample project against it, so the tests see what a consumer sees.</summary>
public sealed class PackedPackage : IAsyncLifetime
{
    private static readonly string _samples = Path.Combine(AppContext.BaseDirectory, "Samples");

    private readonly DirectoryInfo _workspace = Directory.CreateTempSubdirectory("ejafi-analyzers-");
    private readonly string _version = $"0.0.0-test.{Guid.NewGuid():N}";

    public Findings Library { get; private set; } = Findings.None;

    public Findings Tests { get; private set; } = Findings.None;

    public async ValueTask InitializeAsync()
    {
        var feed = _workspace.CreateSubdirectory("feed");
        CopySample("Directory.Packages.props", _workspace);
        await RunDotnetAsync($"pack \"{ReadMetadata("PackageProject")}\" -c Release -o \"{feed.FullName}\" -p:Version={_version}");
        Library = await BuildSampleAsync("Library", feed);
        Tests = await BuildSampleAsync("Tests", feed);
    }

    public ValueTask DisposeAsync()
    {
        _workspace.Delete(recursive: true);
        return ValueTask.CompletedTask;
    }

    private async Task<Findings> BuildSampleAsync(string name, DirectoryInfo feed)
    {
        var project = _workspace.CreateSubdirectory(name);
        foreach (var file in Directory.EnumerateFiles(Path.Combine(_samples, name)))
        {
            CopySample(file, project);
        }

        await RunDotnetAsync(
            $"build \"{project.FullName}\" -p:AnalyzersVersion={_version}"
            + $" -p:RestoreAdditionalProjectSources=\"{feed.FullName}\""
            + $" -p:RestorePackagesPath=\"{Path.Combine(_workspace.FullName, "packages")}\""
            + $" -p:RestoreFallbackFolders=\"{ReadMetadata("NuGetPackageRoot").TrimEnd(Path.DirectorySeparatorChar)}\"");
        return await Findings.ReadAsync(Path.Combine(project.FullName, "findings.sarif"));
    }

    private static void CopySample(string file, DirectoryInfo destination) =>
        File.Copy(Path.Combine(_samples, file), Path.Combine(destination.FullName, Path.GetFileName(file)));

    private static async Task RunDotnetAsync(string arguments)
    {
        using var process = Process.Start(new ProcessStartInfo("dotnet", $"{arguments} -nodeReuse:false") { RedirectStandardOutput = true })
            ?? throw new InvalidOperationException("The dotnet command did not start.");
        var output = await process.StandardOutput.ReadToEndAsync(TestContext.Current.CancellationToken);
        await process.WaitForExitAsync(TestContext.Current.CancellationToken);
        if (process.ExitCode != 0)
        {
            throw new InvalidOperationException($"dotnet {arguments} failed:{Environment.NewLine}{output}");
        }
    }

    private static string ReadMetadata(string key) =>
        typeof(PackedPackage).Assembly
            .GetCustomAttributes<AssemblyMetadataAttribute>()
            .Single(attribute => attribute.Key == key)
            .Value ?? throw new InvalidOperationException($"The build did not set {key}.");
}
