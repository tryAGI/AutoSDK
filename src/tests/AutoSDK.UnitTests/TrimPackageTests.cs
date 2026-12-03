extern alias AutoSdkCli;
using System.IO.Compression;
using System.Xml.Linq;
using TrimCommand = AutoSdkCli::AutoSDK.CLI.Commands.TrimCommand;

namespace AutoSDK.UnitTests;

[TestClass]
public class TrimPackageTests
{
    [TestMethod]
    public void ReadPackage_TakesIdAndVersionFromTheNuspecAndRootsTheMatchingAssembly()
    {
        using var feed = new Feed();
        var path = feed.Add("Acme.Sdk", "0.0.0-dev.70", "lib/net10.0/Acme.Sdk.dll", "lib/net10.0/Acme.Sdk.Helpers.dll");
        var package = TrimCommand.ReadPackage(path);
        package.Should().Be(new TrimCommand.TrimPackage("Acme.Sdk", "0.0.0-dev.70", "Acme.Sdk"));
    }

    [TestMethod]
    public void ReadPackage_RootsTheOnlyLibraryWhenItsNameDiffersFromTheId()
    {
        using var feed = new Feed();
        var path = feed.Add("Acme.Sdk", "1.2.3", "lib/net10.0/Acme.dll", "lib/net8.0/Acme.dll");
        TrimCommand.ReadPackage(path).AssemblyName.Should().Be("Acme");
    }

    [TestMethod]
    public void ReadPackage_RefusesAnArchiveWithoutANuspec()
    {
        using var feed = new Feed();
        var path = Path.Combine(feed.DirectoryPath, "broken.nupkg");
        using (var archive = ZipFile.Open(path, ZipArchiveMode.Create))
            archive.CreateEntry("lib/net10.0/Acme.dll");
        var read = () => TrimCommand.ReadPackage(path);
        read.Should().Throw<InvalidDataException>();
    }

    [TestMethod]
    public void PackageProject_PinsTheExactVersionAndReportsEveryWarning()
    {
        var project = XDocument.Parse(TrimCommand.CreatePackageProject(
            new TrimCommand.TrimPackage("Acme.Sdk", "0.0.0-dev.70", "Acme.Sdk"), "net10.0", "linux-x64"));
        var reference = project.Descendants("PackageReference").Single();
        reference.Attribute("Include")!.Value.Should().Be("Acme.Sdk");
        reference.Attribute("Version")!.Value.Should().Be("[0.0.0-dev.70]");
        project.Descendants("TrimmerRootAssembly").Single().Attribute("Include")!.Value.Should().Be("Acme.Sdk");
        project.Descendants("TrimmerSingleWarn").Single().Value.Should().Be("false");
        project.Descendants("RestorePackagesPath").Single().Value.Should().Be("$(MSBuildProjectDirectory)/packages");
        project.Descendants("ProjectReference").Should().BeEmpty();
    }

    [TestMethod]
    public void NuGetConfig_MapsEveryLocalPackageToTheFeedAndTheRestToNuGetOrg()
    {
        using var feed = new Feed();
        feed.Add("Acme.Sdk", "1.0.0", "lib/net10.0/Acme.Sdk.dll");
        feed.Add("Acme.Sdk.Models", "1.0.0", "lib/net10.0/Acme.Sdk.Models.dll");
        File.WriteAllBytes(Path.Combine(feed.DirectoryPath, "Acme.Sdk.1.0.0.symbols.nupkg"), [1]);
        var ids = TrimCommand.LocalPackageIds(feed.DirectoryPath);
        ids.Should().Equal("Acme.Sdk", "Acme.Sdk.Models");

        var config = XDocument.Parse(TrimCommand.CreateNuGetConfig(feed.DirectoryPath, ids));
        config.Descendants("add").Select(add => add.Attribute("value")!.Value)
            .Should().Equal(feed.DirectoryPath, "https://api.nuget.org/v3/index.json");
        var mapping = config.Descendants("packageSource")
            .ToDictionary(source => source.Attribute("key")!.Value,
                source => source.Elements("package").Select(package => package.Attribute("pattern")!.Value).ToList());
        mapping["local"].Should().Equal("Acme.Sdk", "Acme.Sdk.Models");
        mapping["nuget.org"].Should().Equal("*");
    }

    private sealed class Feed : IDisposable
    {
        public string DirectoryPath { get; } = Directory.CreateTempSubdirectory("autosdk-trim-package-").FullName;

        public string Add(string id, string version, params string[] libraries)
        {
            var path = Path.Combine(DirectoryPath, $"{id}.{version}.nupkg");
            using var archive = ZipFile.Open(path, ZipArchiveMode.Create);
            using (var writer = new StreamWriter(archive.CreateEntry($"{id}.nuspec").Open()))
            {
                writer.Write($"""
                    <?xml version="1.0" encoding="utf-8"?>
                    <package xmlns="http://schemas.microsoft.com/packaging/2013/05/nuspec.xsd">
                      <metadata><id>{id}</id><version>{version}</version></metadata>
                    </package>
                    """);
            }
            foreach (var library in libraries)
                archive.CreateEntry(library);
            return path;
        }

        public void Dispose() => Directory.Delete(DirectoryPath, recursive: true);
    }
}
