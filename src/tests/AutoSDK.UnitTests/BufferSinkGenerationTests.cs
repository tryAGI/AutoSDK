using System.Reflection;
using AutoSDK.Generation;
using AutoSDK.Models;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace AutoSDK.UnitTests;

/// <summary>
/// The two additive buffer surfaces: a sink variant that decodes the single
/// declared base64 payload of a JSON response incrementally into an
/// <c>IBufferWriter&lt;byte&gt;</c>, and a <c>ReadOnlyMemory&lt;byte&gt;</c>
/// overload for raw binary request bodies that sends caller-owned memory
/// without copying it into an array.
/// </summary>
[TestClass]
public class BufferSinkGenerationTests
{
    private static Settings DefaultSettings => Settings.Default with
    {
        Namespace = "G",
        ClassName = "Api",
    };

    private const string GenerateSpec = """
        openapi: 3.0.3
        info:
          title: Test
          version: 1.0.0
        paths:
          /generate:
            post:
              operationId: generate
              requestBody:
                required: true
                content:
                  application/octet-stream:
                    schema:
                      type: string
                      format: binary
              responses:
                '200':
                  description: OK
                  content:
                    application/json:
                      schema:
                        type: object
                        properties:
                          data:
                            type: string
                            format: byte
                          mimeType:
                            type: string
          /parts:
            get:
              operationId: getParts
              responses:
                '200':
                  description: OK
                  content:
                    application/json:
                      schema:
                        type: object
                        properties:
                          parts:
                            type: array
                            items:
                              type: object
                              properties:
                                inlineData:
                                  type: object
                                  properties:
                                    data:
                                      type: string
                                      format: byte
                                    mimeType:
                                      type: string
                                text:
                                  type: string
        """;

    [TestMethod]
    public void SingleBase64Property_GeneratesWriteToSinkVariant()
    {
        var endPoint = LoadEndPoints(GenerateSpec).Single(x => x.NotAsyncMethodName == "Generate");

        endPoint.HasBase64ResponsePayload.Should().BeTrue();
        endPoint.Base64ResponsePath.Should().Equal("Pdata");

        var generatedCode = Sources.GenerateEndPoint(endPoint);
        var generatedInterface = Sources.GenerateEndPointInterface(endPoint);

        generatedCode.Should().Contain("Task<long> GenerateWriteToAsync(");
        generatedCode.Should().Contain("global::System.Buffers.IBufferWriter<byte> destination,");
        generatedCode.Should().Contain("AutoSDKBase64JsonScanner.WriteToAsync(");
        generatedCode.Should().Contain("s_GenerateBase64Path");
        generatedCode.Should().Contain("\"data\",");
        // The old surfaces stay.
        generatedCode.Should().Contain("Task<global::G.GenerateResponse> GenerateAsync(");
        generatedInterface.Should().Contain("Task<long> GenerateWriteToAsync(");
        Sources.ShouldGenerateBufferSupport(endPoint).Should().BeTrue();
    }

    [TestMethod]
    public void NestedArrayBase64_GeneratesWildcardPathSinkVariant()
    {
        var endPoint = LoadEndPoints(GenerateSpec).Single(x => x.NotAsyncMethodName == "GetParts");

        endPoint.HasBase64ResponsePayload.Should().BeTrue();
        endPoint.Base64ResponsePath.Should().Equal("Pparts", "A", "PinlineData", "Pdata");

        var generatedCode = Sources.GenerateEndPoint(endPoint);
        generatedCode.Should().Contain("Task<long> GetPartsWriteToAsync(");
        generatedCode.Should().Contain("\"parts\",");
        generatedCode.Should().Contain("null,");
        generatedCode.Should().Contain("\"inlineData\",");
    }

    [TestMethod]
    public void DirectBase64JsonBody_WriteToDecodesInsteadOfCopyingJsonToken()
    {
        var endPoint = LoadEndPoints("""
            openapi: 3.0.3
            info:
              title: Test
              version: 1.0.0
            paths:
              /payload:
                get:
                  operationId: getPayload
                  responses:
                    '200':
                      description: OK
                      content:
                        application/json:
                          schema:
                            type: string
                            format: byte
            """).Single();

        endPoint.HasBase64ResponsePayload.Should().BeTrue();
        endPoint.Base64ResponsePath.Length.Should().Be(0);

        var generatedCode = Sources.GenerateEndPoint(endPoint);
        generatedCode.Should().Contain("Task<long> GetPayloadWriteToAsync(");
        generatedCode.Should().Contain("AutoSDKBase64JsonScanner.WriteToAsync(");
        // Exactly one WriteTo variant: the base64 sink replaces the raw one.
        generatedCode.Split("GetPayloadWriteToAsync(").Length.Should().Be(2);
    }

    [TestMethod]
    public void TwoBase64Leaves_GenerateNoSinkVariant()
    {
        var endPoint = LoadEndPoints("""
            openapi: 3.0.3
            info:
              title: Test
              version: 1.0.0
            paths:
              /pair:
                get:
                  operationId: getPair
                  responses:
                    '200':
                      description: OK
                      content:
                        application/json:
                          schema:
                            type: object
                            properties:
                              first:
                                type: string
                                format: byte
                              second:
                                type: string
                                format: byte
            """).Single();

        endPoint.HasBase64ResponsePayload.Should().BeFalse();
        Sources.GenerateEndPoint(endPoint).Should().NotContain("WriteToAsync(");
        Sources.ShouldGenerateBufferSupport(endPoint).Should().BeFalse();
    }

    [TestMethod]
    public void UnionBase64_GeneratesNoSinkVariant()
    {
        var endPoint = LoadEndPoints("""
            openapi: 3.0.3
            info:
              title: Test
              version: 1.0.0
            paths:
              /either:
                get:
                  operationId: getEither
                  responses:
                    '200':
                      description: OK
                      content:
                        application/json:
                          schema:
                            anyOf:
                              - type: object
                                properties:
                                  data:
                                    type: string
                                    format: byte
                              - type: object
                                properties:
                                  text:
                                    type: string
            """).Single();

        endPoint.HasBase64ResponsePayload.Should().BeFalse();
        Sources.GenerateEndPoint(endPoint).Should().NotContain("WriteToAsync(");
    }

    [TestMethod]
    public void NullableBase64Property_GeneratesSinkVariant()
    {
        var endPoint = LoadEndPoints("""
            openapi: 3.0.3
            info:
              title: Test
              version: 1.0.0
            paths:
              /maybe:
                get:
                  operationId: getMaybe
                  responses:
                    '200':
                      description: OK
                      content:
                        application/json:
                          schema:
                            type: object
                            properties:
                              data:
                                anyOf:
                                  - type: string
                                    format: byte
                                  - type: 'null'
            """).Single();

        endPoint.HasBase64ResponsePayload.Should().BeTrue();
        endPoint.Base64ResponsePath.Should().Equal("Pdata");
    }

    [TestMethod]
    public void BinaryRequestBody_GeneratesReadOnlyMemoryOverload()
    {
        var endPoint = LoadEndPoints(GenerateSpec).Single(x => x.NotAsyncMethodName == "Generate");

        Sources.ShouldGenerateReadOnlyMemoryRequestMethod(endPoint).Should().BeTrue();

        var generatedCode = Sources.GenerateEndPoint(endPoint);
        var generatedInterface = Sources.GenerateEndPointInterface(endPoint);

        generatedCode.Should().Contain("global::System.ReadOnlyMemory<byte> request,");
        generatedCode.Should().Contain("new global::G.AutoSDKReadOnlyMemoryContent(request)");
        generatedCode.Should().Contain("byte[] request,");
        generatedCode.Should().Contain("new global::System.Net.Http.ByteArrayContent(request)");
        generatedInterface.Should().Contain("global::System.ReadOnlyMemory<byte> request,");
        // The memory overload gets its own Prepare partial hooks.
        generatedCode.Should().Contain(
            "partial void PrepareGenerateArguments(\n            global::System.Net.Http.HttpClient httpClient,\n            global::System.ReadOnlyMemory<byte> request);");
    }

    [TestMethod]
    public void JsonRequestBody_GeneratesNoReadOnlyMemoryOverload()
    {
        var endPoint = LoadEndPoints("""
            openapi: 3.0.3
            info:
              title: Test
              version: 1.0.0
            paths:
              /echo:
                post:
                  operationId: echo
                  requestBody:
                    required: true
                    content:
                      application/json:
                        schema:
                          type: object
                          properties:
                            text:
                              type: string
                  responses:
                    '200':
                      description: OK
                      content:
                        application/json:
                          schema:
                            type: object
                            properties:
                              text:
                                type: string
            """).Single();

        Sources.ShouldGenerateReadOnlyMemoryRequestMethod(endPoint).Should().BeFalse();
        Sources.GenerateEndPoint(endPoint).Should().NotContain("ReadOnlyMemory<byte> request");
    }

    [TestMethod]
    public void Runtime_WriteToDecodesChunkedBase64AndMemoryUploadRetries()
    {
        var probe = CompileProbe();
        var result = probe.GetMethod("Run")!.Invoke(null, null)!;
        var (written, payload, partsPayload, requestBodies, contentLength) =
            ((long, string, string, string, long?))result;

        written.Should().Be(5);
        payload.Should().Be("hello");
        partsPayload.Should().Be("foobar");
        // The same memory was resent on the retry, byte for byte.
        requestBodies.Should().Be("upload-body|upload-body");
        contentLength.Should().Be(11);
    }

    [TestMethod]
    public void Runtime_ScannerAllocationStaysBoundedForLargePayload()
    {
        var probe = CompileProbe();
        var allocated = (long)probe.GetMethod("MeasureScannerAllocations")!.Invoke(null, null)!;

        // A 768 KiB payload (1 MiB of base64) decoded warm: the rented read
        // buffer and the destination span are reused, so allocations stay
        // in the small-object noise instead of scaling with the payload.
        allocated.Should().BeLessThan(64 * 1024, $"warm scanner allocated {allocated} bytes for a 768 KiB payload");
    }

    private static EndPoint[] LoadEndPoints(string yaml)
    {
        var settings = DefaultSettings;
        var data = AutoSDK.Generation.Data.Prepare(((yaml, settings), GlobalSettings: settings));
        return data.Methods.ToArray();
    }

    private static Type? _probe;

    private static Type CompileProbe()
    {
        if (_probe is not null)
        {
            return _probe;
        }

        var settings = DefaultSettings with
        {
            TargetFramework = "net8.0",
            GenerateSdk = true,
            GenerateModels = true,
            GenerateMethods = true,
            GenerateConstructors = true,
        };
        var data = CSharpPipeline.PrepareAndEnrich(((GenerateSpec, settings), settings));
        var files = CSharpPipeline.GenerateFiles(data);

        files.Select(static x => x.Name).Should().Contain("G.AutoSDKBufferSupport.g.cs");

        var sources = files
            .Where(static x => x.Name.EndsWith(".g.cs", StringComparison.Ordinal))
            .Select(static x => x.Text)
            .Append(ProbeSource)
            .ToArray();

        var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
            .Split(Path.PathSeparator)
            .Where(static path => !string.IsNullOrEmpty(path))
            .Select(static path => MetadataReference.CreateFromFile(path))
            .ToArray();
        var compilation = CSharpCompilation.Create(
            assemblyName: "BufferSinkProbe",
            syntaxTrees: sources.Select(static source => CSharpSyntaxTree.ParseText(source)).ToArray(),
            references: references,
            options: new CSharpCompilationOptions(
                OutputKind.DynamicallyLinkedLibrary,
                nullableContextOptions: NullableContextOptions.Enable));

        using var stream = new MemoryStream();
        var emit = compilation.Emit(stream);
        emit.Diagnostics
            .Where(static d => d.Severity == DiagnosticSeverity.Error)
            .Select(static d => d.ToString())
            .Should().BeEmpty();

        _probe = Assembly.Load(stream.ToArray()).GetType("G.Probe")!;
        return _probe;
    }

    private const string ProbeSource = """
        namespace G
        {
            public static class Probe
            {
                private sealed class ChunkedContent : global::System.Net.Http.HttpContent
                {
                    private readonly byte[] _bytes;

                    public ChunkedContent(string text)
                    {
                        _bytes = global::System.Text.Encoding.UTF8.GetBytes(text);
                        Headers.ContentType = new global::System.Net.Http.Headers.MediaTypeHeaderValue("application/json");
                    }

                    protected override global::System.Threading.Tasks.Task SerializeToStreamAsync(
                        global::System.IO.Stream stream,
                        global::System.Net.TransportContext? context) =>
                        stream.WriteAsync(_bytes, 0, _bytes.Length);

                    protected override bool TryComputeLength(out long length)
                    {
                        length = _bytes.Length;
                        return true;
                    }

                    protected override global::System.Threading.Tasks.Task<global::System.IO.Stream> CreateContentReadStreamAsync(
                        global::System.Threading.CancellationToken cancellationToken) =>
                        global::System.Threading.Tasks.Task.FromResult<global::System.IO.Stream>(
                            new ChunkedStream(new global::System.IO.MemoryStream(_bytes)));
                }

                private sealed class ChunkedStream : global::System.IO.Stream
                {
                    private readonly global::System.IO.Stream _inner;

                    public ChunkedStream(global::System.IO.Stream inner) => _inner = inner;

                    public override bool CanRead => true;
                    public override bool CanSeek => false;
                    public override bool CanWrite => false;
                    public override long Length => throw new global::System.NotSupportedException();
                    public override long Position
                    {
                        get => throw new global::System.NotSupportedException();
                        set => throw new global::System.NotSupportedException();
                    }

                    public override void Flush()
                    {
                    }

                    public override int Read(byte[] buffer, int offset, int count) =>
                        _inner.Read(buffer, offset, global::System.Math.Min(count, 3));

                    public override global::System.Threading.Tasks.ValueTask<int> ReadAsync(
                        global::System.Memory<byte> buffer,
                        global::System.Threading.CancellationToken cancellationToken = default) =>
                        _inner.ReadAsync(buffer.Slice(0, global::System.Math.Min(buffer.Length, 3)), cancellationToken);

                    public override long Seek(long offset, global::System.IO.SeekOrigin origin) =>
                        throw new global::System.NotSupportedException();

                    public override void SetLength(long value) =>
                        throw new global::System.NotSupportedException();

                    public override void Write(byte[] buffer, int offset, int count) =>
                        throw new global::System.NotSupportedException();
                }

                private sealed class Handler : global::System.Net.Http.HttpMessageHandler
                {
                    public global::System.Collections.Generic.List<string> Bodies { get; } =
                        new global::System.Collections.Generic.List<string>();

                    public long? ContentLength { get; private set; }

                    private int _generateAttempts;

                    protected override async global::System.Threading.Tasks.Task<global::System.Net.Http.HttpResponseMessage> SendAsync(
                        global::System.Net.Http.HttpRequestMessage request,
                        global::System.Threading.CancellationToken cancellationToken)
                    {
                        if (request.RequestUri!.AbsolutePath == "/generate")
                        {
                            Bodies.Add(await request.Content!.ReadAsStringAsync(cancellationToken).ConfigureAwait(false));
                            ContentLength = request.Content!.Headers.ContentLength;
                            if (++_generateAttempts == 1)
                            {
                                return new global::System.Net.Http.HttpResponseMessage(
                                    global::System.Net.HttpStatusCode.ServiceUnavailable);
                            }

                            return new global::System.Net.Http.HttpResponseMessage(global::System.Net.HttpStatusCode.OK)
                            {
                                Content = new ChunkedContent(
                                    "{\"mimeType\":\"text/plain\",\"data\":\"aGVsbG8=\"}"),
                            };
                        }

                        return new global::System.Net.Http.HttpResponseMessage(global::System.Net.HttpStatusCode.OK)
                        {
                            Content = new ChunkedContent(
                                "{\"parts\":[{\"text\":\"x\",\"inlineData\":{\"mimeType\":\"a\",\"data\":\"Zm9v\"}}," +
                                "{\"inlineData\":{\"data\":\"YmFy\"}},{\"text\":\"y\"}]}"),
                        };
                    }
                }

                public static (long, string, string, string, long?) Run()
                {
                    return RunAsync().GetAwaiter().GetResult();
                }

                private static async global::System.Threading.Tasks.Task<(long, string, string, string, long?)> RunAsync()
                {
                    var handler = new Handler();
                    using var httpClient = new global::System.Net.Http.HttpClient(handler)
                    {
                        BaseAddress = new global::System.Uri("http://localhost/"),
                    };
                    using var client = new Api(httpClient, disposeHttpClient: false);

                    var destination = new global::System.Buffers.ArrayBufferWriter<byte>();
                    var written = await client.GenerateWriteToAsync(
                        request: global::System.Text.Encoding.UTF8.GetBytes("upload-body"),
                        destination: destination,
                        requestOptions: new AutoSDKRequestOptions
                        {
                            Retry = new AutoSDKRetryOptions
                            {
                                MaxAttempts = 2,
                                Delay = global::System.TimeSpan.Zero,
                            },
                        }).ConfigureAwait(false);
                    var payload = global::System.Text.Encoding.UTF8.GetString(destination.WrittenSpan);

                    var partsDestination = new global::System.Buffers.ArrayBufferWriter<byte>();
                    await client.GetPartsWriteToAsync(destination: partsDestination).ConfigureAwait(false);
                    var partsPayload = global::System.Text.Encoding.UTF8.GetString(partsDestination.WrittenSpan);

                    // The memory overload sends the same bytes without an array copy.
                    var memory = new global::System.ReadOnlyMemory<byte>(
                        global::System.Text.Encoding.UTF8.GetBytes("upload-body"));
                    var model = await client.GenerateAsync(request: memory).ConfigureAwait(false);
                    if (model.Data == null || global::System.Text.Encoding.UTF8.GetString(model.Data) != "hello")
                    {
                        throw new global::System.InvalidOperationException("Memory overload response mismatch.");
                    }

                    return (
                        written,
                        payload,
                        partsPayload,
                        string.Join("|", handler.Bodies.GetRange(0, 2)),
                        handler.ContentLength);
                }

                private sealed class FixedWriter : global::System.Buffers.IBufferWriter<byte>
                {
                    private readonly byte[] _buffer;
                    private int _written;

                    public FixedWriter(int capacity) => _buffer = new byte[capacity];

                    public void Advance(int count) => _written += count;

                    public void Reset() => _written = 0;

                    public global::System.Memory<byte> GetMemory(int sizeHint = 0) =>
                        new global::System.Memory<byte>(_buffer, _written, _buffer.Length - _written);

                    public global::System.Span<byte> GetSpan(int sizeHint = 0) =>
                        new global::System.Span<byte>(_buffer, _written, _buffer.Length - _written);
                }

                public static long MeasureScannerAllocations()
                {
                    var payload = new byte[768 * 1024];
                    new global::System.Random(42).NextBytes(payload);
                    var json = global::System.Text.Encoding.UTF8.GetBytes(
                        "{\"data\":\"" + global::System.Convert.ToBase64String(payload) + "\"}");
                    var path = new string?[] { "data" };

                    var writer = new FixedWriter(payload.Length);
                    long RunOnce()
                    {
                        writer.Reset();
                        using var stream = new global::System.IO.MemoryStream(json);
                        return AutoSDKBase64JsonScanner.WriteToAsync(
                            stream,
                            writer,
                            path,
                            global::System.Threading.CancellationToken.None).GetAwaiter().GetResult();
                    }

                    RunOnce();
                    RunOnce();
                    var before = global::System.GC.GetAllocatedBytesForCurrentThread();
                    var written = RunOnce();
                    var allocated = global::System.GC.GetAllocatedBytesForCurrentThread() - before;
                    if (written != payload.Length)
                    {
                        throw new global::System.InvalidOperationException("Scanner wrote " + written);
                    }

                    return allocated;
                }
            }
        }
        """;
}
