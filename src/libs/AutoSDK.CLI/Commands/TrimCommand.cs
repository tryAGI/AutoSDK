using System.CommandLine;
using System.Diagnostics;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Security;
using System.Xml.Linq;
using AutoSDK.CLI.Trimming;

namespace AutoSDK.CLI.Commands;

internal sealed class TrimCommand : Command
{
    private Argument<string?> CsprojPath { get; } = new(
        name: "csproj-path")
    {
        Arity = ArgumentArity.ZeroOrOne,
        Description = "Path to the .csproj to validate for trimming/NativeAOT compatibility (omit when --package is given)",
    };

    private Option<string?> Package { get; } = new("--package")
    {
        Description = "Validate a built .nupkg instead of a project: it is referenced from its own folder as a local feed, so nothing of the SDK is compiled again. Every package in that folder resolves from it; other dependencies come from nuget.org.",
    };

    private Option<string> TargetFramework { get; } = new(
        name: "--target-framework",
        aliases: ["-t"])
    {
        DefaultValueFactory = _ => "net10.0",
        Description = "Target framework for publish",
    };

    private Option<string> RuntimeId { get; } = new(
        name: "--rid",
        aliases: ["-r"])
    {
        DefaultValueFactory = _ => string.Empty,
        Description = "Runtime identifier override (e.g., linux-x64, win-x64, osx-arm64). Auto-detected if not specified.",
    };

    private Option<bool> Verbose { get; } = new(
        name: "--verbose",
        aliases: ["-v"])
    {
        DefaultValueFactory = _ => false,
        Description = "Show full dotnet publish output",
    };

    private Option<bool> RemoveSymbols { get; } = new("--remove-symbols")
    {
        Description = "Remove managed symbols during trimming (reduces source/debug information). Native debug artifacts are reported separately.",
    };

    private Option<bool> NativeAot { get; } = new("--aot")
    {
        Description = "Publish with NativeAOT instead of managed trimming.",
    };

    private Option<string?> ReportJson { get; } = new("--report-json")
    {
        Description = "Write a JSON report with separate managed PE, embedded/external symbols, metadata and IL sizes.",
    };

    public TrimCommand() : base(name: "trim", description: "Validates trimming compatibility for a .csproj or a built .nupkg (use --aot for NativeAOT)")
    {
        Arguments.Add(CsprojPath);
        Options.Add(Package);
        Options.Add(TargetFramework);
        Options.Add(RuntimeId);
        Options.Add(Verbose);
        Options.Add(RemoveSymbols);
        Options.Add(NativeAot);
        Options.Add(ReportJson);

        SetAction(HandleAsync);
    }

    private async Task<int> HandleAsync(ParseResult parseResult)
    {
        var csprojPath = parseResult.GetValue(CsprojPath);
        var packagePath = parseResult.GetValue(Package);
        var targetFramework = parseResult.GetRequiredValue(TargetFramework);
        var runtimeId = parseResult.GetRequiredValue(RuntimeId);
        var verbose = parseResult.GetRequiredValue(Verbose);
        var removeSymbols = parseResult.GetValue(RemoveSymbols);
        var nativeAot = parseResult.GetValue(NativeAot);
        var reportPath = parseResult.GetValue(ReportJson);

        if (string.IsNullOrWhiteSpace(csprojPath) == string.IsNullOrWhiteSpace(packagePath))
        {
            await Console.Error.WriteLineAsync("Error: Give either a .csproj path or --package <nupkg>, not both.").ConfigureAwait(false);
            return 1;
        }

        // Detect runtime identifier (or use override)
        var rid = string.IsNullOrWhiteSpace(runtimeId)
            ? GetRuntimeIdentifier()
            : runtimeId;

        string projectName;
        string assemblyName;
        string tempDir;
        string trimmingCsproj;
        string? nugetConfig = null;
        if (!string.IsNullOrWhiteSpace(packagePath))
        {
            var fullPackagePath = Path.GetFullPath(packagePath);
            if (!File.Exists(fullPackagePath))
            {
                await Console.Error.WriteLineAsync($"Error: File not found: {fullPackagePath}").ConfigureAwait(false);
                return 1;
            }

            TrimPackage package;
            try
            {
                package = ReadPackage(fullPackagePath);
            }
            catch (Exception ex) when (ex is InvalidDataException or IOException or System.Xml.XmlException)
            {
                await Console.Error.WriteLineAsync($"Error: {fullPackagePath} is not a readable NuGet package: {ex.Message}").ConfigureAwait(false);
                return 1;
            }

            projectName = package.Id;
            assemblyName = package.AssemblyName;
            // Outside any repository: ancestor Directory.Build.props or central package management must not
            // change how the package is consumed.
            tempDir = Path.Combine(Path.GetTempPath(), "autosdk-trim", Guid.NewGuid().ToString("N"));
            var feed = Path.GetDirectoryName(fullPackagePath)!;
            trimmingCsproj = CreatePackageProject(package, targetFramework, rid);
            nugetConfig = CreateNuGetConfig(feed, LocalPackageIds(feed));
            await Console.Out.WriteLineAsync($"Package: {package.Id} {package.Version} ({fullPackagePath})").ConfigureAwait(false);
        }
        else
        {
            var fullCsprojPath = Path.GetFullPath(csprojPath!);
            if (!File.Exists(fullCsprojPath))
            {
                await Console.Error.WriteLineAsync($"Error: File not found: {fullCsprojPath}").ConfigureAwait(false);
                return 1;
            }

            var projectDir = Path.GetDirectoryName(fullCsprojPath)!;
            projectName = Path.GetFileNameWithoutExtension(fullCsprojPath);

            // Extract assembly name from .csproj (fallback to filename)
            assemblyName = projectName;
            try
            {
                var doc = XDocument.Load(fullCsprojPath);
                var asmElement = doc.Descendants("AssemblyName").FirstOrDefault();
                if (asmElement != null && !string.IsNullOrWhiteSpace(asmElement.Value))
                {
                    assemblyName = asmElement.Value;
                }
            }
            catch (Exception ex) when (ex is System.Xml.XmlException or IOException)
            {
                // Fallback to filename-based name
            }

            tempDir = Path.Combine(projectDir, ".autosdk-trim", Guid.NewGuid().ToString("N"));
            trimmingCsproj = CreateProjectReferenceProject(
                Path.GetRelativePath(tempDir, fullCsprojPath), assemblyName, targetFramework, rid);
        }

        var publishDir = Path.Combine(tempDir, "publish");

        try
        {
            // Create temp directory
            Directory.CreateDirectory(tempDir);

            // Write Program.cs
            var programCs = """
                return 0;
                """;
            await File.WriteAllTextAsync(
                Path.Combine(tempDir, "Program.cs"),
                programCs).ConfigureAwait(false);

            await File.WriteAllTextAsync(
                Path.Combine(tempDir, "TrimmingCheck.csproj"),
                trimmingCsproj).ConfigureAwait(false);
            if (nugetConfig is not null)
            {
                await File.WriteAllTextAsync(
                    Path.Combine(tempDir, "nuget.config"),
                    nugetConfig).ConfigureAwait(false);
            }

            await Console.Out.WriteLineAsync($"Validating trimming compatibility for {projectName}...").ConfigureAwait(false);
            await Console.Out.WriteLineAsync($"  Target framework: {targetFramework}").ConfigureAwait(false);
            await Console.Out.WriteLineAsync($"  Runtime identifier: {rid}").ConfigureAwait(false);
            await Console.Out.WriteLineAsync($"  Assembly name: {assemblyName}").ConfigureAwait(false);
            await Console.Out.WriteLineAsync().ConfigureAwait(false);

            // Run dotnet publish
            var psi = CreatePublishStartInfo(tempDir, publishDir, nativeAot, removeSymbols);
            var stopwatch = Stopwatch.StartNew();

            using var process = Process.Start(psi);
            if (process == null)
            {
                await Console.Error.WriteLineAsync("Error: Failed to start dotnet process.").ConfigureAwait(false);
                return 1;
            }

            // Both redirected pipes must be drained concurrently. A publish that writes
            // enough stderr can otherwise block while we wait for stdout to close.
            var stdoutTask = process.StandardOutput.ReadToEndAsync();
            var stderrTask = process.StandardError.ReadToEndAsync();
            await process.WaitForExitAsync().ConfigureAwait(false);
            stopwatch.Stop();
            var stdout = await stdoutTask.ConfigureAwait(false);
            var stderr = await stderrTask.ConfigureAwait(false);

            if (verbose)
            {
                if (!string.IsNullOrWhiteSpace(stdout))
                {
                    await Console.Out.WriteLineAsync(stdout).ConfigureAwait(false);
                }
                if (!string.IsNullOrWhiteSpace(stderr))
                {
                    await Console.Error.WriteLineAsync(stderr).ConfigureAwait(false);
                }
            }

            // Parse trimming warnings from output
            var allOutput = stdout + Environment.NewLine + stderr;
            var lines = allOutput.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            var trimmingWarnings = lines
                .Where(l => l.Contains("warning IL", StringComparison.OrdinalIgnoreCase))
                .Select(l => l.Trim())
                .ToList();
            var errors = lines
                .Where(l => l.Contains("error ", StringComparison.OrdinalIgnoreCase) &&
                            !l.Contains("0 Error", StringComparison.OrdinalIgnoreCase))
                .Select(l => l.Trim())
                .ToList();

            var report = TrimReport.Collect(
                publishDir, projectName, assemblyName, targetFramework, rid,
                nativeAot, removeSymbols, stopwatch.Elapsed.TotalSeconds,
                process.ExitCode, trimmingWarnings.Count);
            await Console.Out.WriteLineAsync(
                $"Published files: {report.PublishDirectoryBytes} bytes; external symbols: {report.ExternalSymbolBytes} bytes; application executable: {report.AppExecutableBytes} bytes.").ConfigureAwait(false);
            var targetAssembly = report.Assemblies.FirstOrDefault(
                assembly => string.Equals(assembly.File, assemblyName + ".dll", StringComparison.OrdinalIgnoreCase));
            if (targetAssembly is not null)
            {
                await Console.Out.WriteLineAsync(
                    $"Target DLL: {targetAssembly.FileBytes} bytes; embedded PDB: {targetAssembly.EmbeddedPortablePdbBytes} bytes; PE excluding embedded PDB: {targetAssembly.BytesWithoutEmbeddedPdbPayload} bytes.").ConfigureAwait(false);
                await Console.Out.WriteLineAsync(
                    $"Target metadata: {targetAssembly.MetadataBytes} bytes; IL: {targetAssembly.IlBytes} bytes.").ConfigureAwait(false);
            }
            await Console.Out.WriteLineAsync(
                "The target assembly is rooted for compatibility; these sizes do not measure unused endpoint pruning.").ConfigureAwait(false);
            if (!string.IsNullOrWhiteSpace(reportPath))
            {
                await report.WriteAsync(Path.GetFullPath(reportPath)).ConfigureAwait(false);
            }

            if (trimmingWarnings.Count > 0)
            {
                await Console.Out.WriteLineAsync($"Found {trimmingWarnings.Count} trimming warning(s):").ConfigureAwait(false);
                await Console.Out.WriteLineAsync().ConfigureAwait(false);
                foreach (var warning in trimmingWarnings)
                {
                    await Console.Out.WriteLineAsync($"  {warning}").ConfigureAwait(false);
                }
                await Console.Out.WriteLineAsync().ConfigureAwait(false);
            }

            if (errors.Count > 0 || process.ExitCode != 0)
            {
                if (errors.Count > 0)
                {
                    await Console.Error.WriteLineAsync($"Build failed with {errors.Count} error(s):").ConfigureAwait(false);
                    await Console.Error.WriteLineAsync().ConfigureAwait(false);
                    foreach (var error in errors)
                    {
                        await Console.Error.WriteLineAsync($"  {error}").ConfigureAwait(false);
                    }
                    await Console.Error.WriteLineAsync().ConfigureAwait(false);
                }
                else if (!verbose)
                {
                    await Console.Error.WriteLineAsync("Build failed. Run with --verbose for details.").ConfigureAwait(false);
                    await Console.Error.WriteLineAsync().ConfigureAwait(false);
                }

                return 1;
            }

            if (trimmingWarnings.Count == 0)
            {
                await Console.Out.WriteLineAsync("No trimming warnings found. The project is trimming-compatible.").ConfigureAwait(false);
                return 0;
            }
            else
            {
                return 1;
            }
        }
        finally
        {
            // Clean up temp directory
            try
            {
                if (Directory.Exists(tempDir))
                {
                    Directory.Delete(tempDir, recursive: true);
                }
            }
            catch (IOException)
            {
                // Best effort cleanup
            }
        }
    }

    internal sealed record TrimPackage(string Id, string Version, string AssemblyName);

    /// <summary>
    /// Reads the id and version from the package's .nuspec. The rooted assembly is the package's own
    /// <c>lib/*/{id}.dll</c>, or its only library assembly when the names differ.
    /// </summary>
    internal static TrimPackage ReadPackage(string nupkgPath)
    {
        using var archive = ZipFile.OpenRead(nupkgPath);
        var nuspec = archive.Entries.FirstOrDefault(entry =>
                         !entry.FullName.Contains('/', StringComparison.Ordinal) &&
                         entry.FullName.EndsWith(".nuspec", StringComparison.OrdinalIgnoreCase))
                     ?? throw new InvalidDataException("The package has no .nuspec.");
        XDocument document;
        using (var stream = nuspec.Open())
        {
            document = XDocument.Load(stream);
        }

        var metadata = document.Root?.Elements().FirstOrDefault(element => element.Name.LocalName == "metadata")
                       ?? throw new InvalidDataException("The .nuspec has no metadata.");
        string Value(string name) =>
            metadata.Elements().FirstOrDefault(element => element.Name.LocalName == name)?.Value.Trim() is { Length: > 0 } value
                ? value
                : throw new InvalidDataException($"The .nuspec has no {name}.");
        var id = Value("id");
        var version = Value("version");

        var libraries = archive.Entries
            .Where(entry => entry.FullName.StartsWith("lib/", StringComparison.OrdinalIgnoreCase) &&
                            entry.FullName.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
            .Select(entry => Path.GetFileNameWithoutExtension(entry.Name))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        var assemblyName = libraries.FirstOrDefault(name => string.Equals(name, id, StringComparison.OrdinalIgnoreCase))
                           ?? (libraries.Count == 1 ? libraries[0] : id);
        return new TrimPackage(id, version, assemblyName);
    }

    /// <summary>The ids of every package in the feed folder, so sibling packages of one family resolve locally.</summary>
    internal static IReadOnlyList<string> LocalPackageIds(string feedDirectory) =>
        Directory.EnumerateFiles(feedDirectory, "*.nupkg")
            .Where(path => !path.EndsWith(".symbols.nupkg", StringComparison.OrdinalIgnoreCase))
            .Select(path =>
            {
                try
                {
                    return ReadPackage(path).Id;
                }
                catch (Exception ex) when (ex is InvalidDataException or IOException or System.Xml.XmlException)
                {
                    return null;
                }
            })
            .OfType<string>()
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Order(StringComparer.OrdinalIgnoreCase)
            .ToList();

    internal static string CreateProjectReferenceProject(
        string relativeProjectPath, string assemblyName, string targetFramework, string rid) => $"""
        <Project Sdk="Microsoft.NET.Sdk">

          <PropertyGroup>
            <OutputType>Exe</OutputType>
            <TargetFramework>{targetFramework}</TargetFramework>
            <ImplicitUsings>enable</ImplicitUsings>
            <PublishTrimmed>true</PublishTrimmed>
            <EnableNETAnalyzers>false</EnableNETAnalyzers>
            <AnalysisMode>None</AnalysisMode>
            <NoWarn>$(NoWarn);CA1303</NoWarn>
          </PropertyGroup>

          <ItemGroup>
            <ProjectReference Include="{relativeProjectPath}" />
          </ItemGroup>

          <ItemGroup>
            <TrimmerRootAssembly Include="{assemblyName}" />
          </ItemGroup>

          <PropertyGroup Label="Publish">
            <RuntimeIdentifier>{rid}</RuntimeIdentifier>
            <SelfContained>true</SelfContained>
          </PropertyGroup>

        </Project>
        """;

    /// <summary>
    /// A package's trim warnings collapse into one IL2104 per assembly unless <c>TrimmerSingleWarn</c> is off,
    /// and a restore into the shared cache could reuse an older package with the same pre-release version, so
    /// both are set here. The exact version is pinned.
    /// </summary>
    internal static string CreatePackageProject(TrimPackage package, string targetFramework, string rid) => $"""
        <Project Sdk="Microsoft.NET.Sdk">

          <PropertyGroup>
            <OutputType>Exe</OutputType>
            <TargetFramework>{targetFramework}</TargetFramework>
            <PublishTrimmed>true</PublishTrimmed>
            <TrimmerSingleWarn>false</TrimmerSingleWarn>
            <EnableNETAnalyzers>false</EnableNETAnalyzers>
            <AnalysisMode>None</AnalysisMode>
            <ManagePackageVersionsCentrally>false</ManagePackageVersionsCentrally>
            <RestorePackagesPath>$(MSBuildProjectDirectory)/packages</RestorePackagesPath>
            <RuntimeIdentifier>{rid}</RuntimeIdentifier>
            <SelfContained>true</SelfContained>
          </PropertyGroup>

          <ItemGroup>
            <PackageReference Include="{SecurityElement.Escape(package.Id)}" Version="[{SecurityElement.Escape(package.Version)}]" />
            <TrimmerRootAssembly Include="{SecurityElement.Escape(package.AssemblyName)}" />
          </ItemGroup>

        </Project>
        """;

    internal static string CreateNuGetConfig(string feedDirectory, IReadOnlyList<string> localPackageIds)
    {
        var patterns = string.Join(Environment.NewLine, localPackageIds.Select(id =>
            $"""      <package pattern="{SecurityElement.Escape(id)}" />"""));
        return $"""
            <?xml version="1.0" encoding="utf-8"?>
            <configuration>
              <packageSources>
                <clear />
                <add key="local" value="{SecurityElement.Escape(feedDirectory)}" />
                <add key="nuget.org" value="https://api.nuget.org/v3/index.json" />
              </packageSources>
              <packageSourceMapping>
                <packageSource key="local">
            {patterns}
                </packageSource>
                <packageSource key="nuget.org">
                  <package pattern="*" />
                </packageSource>
              </packageSourceMapping>
            </configuration>
            """;
    }

    internal static ProcessStartInfo CreatePublishStartInfo(
        string workingDirectory, string publishDirectory, bool nativeAot, bool removeSymbols)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = "dotnet",
            WorkingDirectory = workingDirectory,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        };
        foreach (var argument in new[] { "publish", "TrimmingCheck.csproj", "-c", "Release", "--output", publishDirectory })
            startInfo.ArgumentList.Add(argument);
        // Analysis must not inherit SDK packaging from ancestor build props.
        startInfo.ArgumentList.Add("-p:GeneratePackageOnBuild=false");
        if (nativeAot)
            startInfo.ArgumentList.Add("-p:PublishAot=true");
        if (removeSymbols)
            startInfo.ArgumentList.Add("-p:TrimmerRemoveSymbols=true");
        return startInfo;
    }

    private static string GetRuntimeIdentifier()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            return RuntimeInformation.OSArchitecture == Architecture.Arm64
                ? "win-arm64"
                : "win-x64";
        }

        if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
        {
            return RuntimeInformation.OSArchitecture == Architecture.Arm64
                ? "osx-arm64"
                : "osx-x64";
        }

        return RuntimeInformation.OSArchitecture == Architecture.Arm64
            ? "linux-arm64"
            : "linux-x64";
    }
}