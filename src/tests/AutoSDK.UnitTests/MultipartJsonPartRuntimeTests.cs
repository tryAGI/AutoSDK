using System.Reflection;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using AutoSDK.Generation;
using AutoSDK.Models;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace AutoSDK.UnitTests;

/// <summary>
/// Runs the code the generator emits for a free-form object multipart part against a real
/// source-generated <see cref="JsonSerializerContext"/>. The part is serialized by its runtime type,
/// so a value whose type the SDK's context does not register cannot be sent: this pins down what
/// that failure looks like, instead of leaving it to be discovered in a shipped SDK.
/// </summary>
[TestClass]
public class MultipartJsonPartRuntimeTests
{
    private const string Spec = """
openapi: 3.0.3
info:
  title: Free-form object part
  version: 1.0.0
paths:
  /upload:
    post:
      operationId: uploadFile
      requestBody:
        required: true
        content:
          multipart/form-data:
            schema:
              type: object
              required: [file]
              properties:
                metadata:
                  type: object
                file:
                  type: string
                  format: binary
      responses:
        '204':
          description: ok
""";

    [TestMethod]
    public void RegisteredRuntimeType_IsSentAsJson()
    {
        var content = Send(new Dictionary<string, string> { ["source"] = "crm" });

        content.Body.Should().Be("""{"source":"crm"}""");
        content.MediaType.Should().Be("application/json");
    }

    [TestMethod]
    public void UnregisteredRuntimeType_FailsNamingTheTypeAndTheContext()
    {
        var send = () => Send(new UnregisteredMetadata("crm"));

        var exception = send.Should().Throw<TargetInvocationException>().Which.InnerException;
        exception.Should().BeOfType<InvalidOperationException>();
        exception!.Message.Should()
            .Contain(typeof(UnregisteredMetadata).FullName!).And
            .Contain(nameof(FreeFormPartJsonContext)).And
            .Contain("JsonSerializableAttribute");
    }

    private static (string Body, string? MediaType) Send(object metadata)
    {
        var probe = CompileProbe();
        var result = probe.GetMethod("Send")!.Invoke(null, [metadata, FreeFormPartJsonContext.Default])!;
        var (body, mediaType) = ((string, string?))result;
        return (body, mediaType);
    }

    private static Type? _probe;

    private static Type CompileProbe()
    {
        if (_probe is not null)
        {
            return _probe;
        }

        var settings = Settings.Default with
        {
            TargetFramework = "net8.0",
            Namespace = "G",
            ClassName = "Api",
            GenerateMethods = true,
            GenerateModels = true,
            GenerateSdk = true,
            GenerateJsonSerializerContextTypes = true,
            JsonSerializerContext = "G.SourceGenerationContext",
        };
        var data = AutoSDK.Generation.Data.Prepare(((Spec, settings), GlobalSettings: settings));
        var methodCode = Sources.GenerateEndPoint(data.Methods.Single(x => x.NotAsyncMethodName == "UploadFile"));

        // The two statements that build the part, exactly as the generator wrote them.
        var statements = Regex.Matches(methodCode, @"^\s*(var __contentMetadata = .*;|__contentMetadata\..*;)\s*$", RegexOptions.Multiline)
            .Select(static match => match.Groups[1].Value)
            .Distinct() // the body is repeated in each overload
            .ToArray();
        statements.Should().HaveCount(2, "the generator emits the part and its content type");
        statements[0].Should().Contain(".GetType(), JsonSerializerContext)");

        var source = $$"""
namespace G
{
    public sealed class Request
    {
        public object? Metadata { get; set; }
    }

    public static class Probe
    {
        public static (string, string?) Send(object metadata, global::System.Text.Json.Serialization.JsonSerializerContext JsonSerializerContext)
        {
            var request = new Request { Metadata = metadata };
            {{string.Join("\n            ", statements)}}
            return (__contentMetadata.ReadAsStringAsync().GetAwaiter().GetResult(), __contentMetadata.Headers.ContentType?.MediaType);
        }
    }
}
""";

        var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
            .Split(Path.PathSeparator)
            .Where(static path => !string.IsNullOrEmpty(path))
            .Select(static path => MetadataReference.CreateFromFile(path))
            .ToArray();
        var compilation = CSharpCompilation.Create(
            assemblyName: "MultipartJsonPartProbe",
            syntaxTrees: [CSharpSyntaxTree.ParseText(source)],
            references: references,
            options: new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable));

        using var stream = new MemoryStream();
        var emit = compilation.Emit(stream);
        emit.Diagnostics.Where(static d => d.Severity == DiagnosticSeverity.Error).Select(static d => d.ToString())
            .Should().BeEmpty();

        _probe = Assembly.Load(stream.ToArray()).GetType("G.Probe")!;
        return _probe;
    }
}

public sealed record UnregisteredMetadata(string Source);

[JsonSerializable(typeof(Dictionary<string, string>))]
internal sealed partial class FreeFormPartJsonContext : JsonSerializerContext
{
}
