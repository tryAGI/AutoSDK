using System.Reflection;
using AutoSDK.Generation;
using AutoSDK.Models;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace AutoSDK.UnitTests;

/// <summary>
/// The additive memory-upload surfaces: a base64-in-JSON request payload
/// taken as <c>ReadOnlyMemory&lt;byte&gt;</c> and spliced into the
/// serialized body, multipart binary parts taken as
/// <c>ReadOnlyMemory&lt;byte&gt;</c>/<c>ReadOnlySequence&lt;byte&gt;</c>,
/// and the combined variants that pair a memory upload with a
/// <c>WriteToAsync</c> response sink. Borrowed memory is never copied
/// into an array or retained, a fresh content instance per attempt
/// resends it on retries, and an error status writes nothing to the
/// destination.
/// </summary>
// Not parallelised: the allocation guard measures process-wide allocated
// bytes around a warm call, which parallel tests would pollute.
[TestClass]
[DoNotParallelize]
public class BufferUploadGenerationTests
{
    public TestContext TestContext { get; set; } = null!;

    private static Settings DefaultSettings => Settings.Default with
    {
        Namespace = "G",
        ClassName = "Api",
    };

    private const string UploadSpec = """
        openapi: 3.0.3
        info:
          title: Test
          version: 1.0.0
        paths:
          /upload-json:
            post:
              operationId: uploadJson
              requestBody:
                required: true
                content:
                  application/json:
                    schema:
                      type: object
                      required: [data, mimeType]
                      properties:
                        data:
                          type: string
                          format: byte
                        mimeType:
                          type: string
                        count:
                          type: integer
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
          /nullable-json:
            post:
              operationId: nullableJson
              requestBody:
                required: true
                content:
                  application/json:
                    schema:
                      type: object
                      required: [data, text]
                      properties:
                        data:
                          anyOf:
                            - type: string
                              format: byte
                            - type: 'null'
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
          /multipart:
            post:
              operationId: uploadMultipart
              requestBody:
                required: true
                content:
                  multipart/form-data:
                    schema:
                      type: object
                      required: [file, purpose]
                      properties:
                        file:
                          type: string
                          format: binary
                        purpose:
                          type: string
                        filename:
                          type: string
                        image:
                          type: string
                          format: binary
                        imagename:
                          type: string
              responses:
                '200':
                  description: OK
                  content:
                    application/octet-stream:
                      schema:
                        type: string
                        format: binary
          /raw:
            post:
              operationId: uploadRaw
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
                    application/octet-stream:
                      schema:
                        type: string
                        format: binary
        """;

    [TestMethod]
    public void SingleRequiredBase64Property_GeneratesMemoryUploadAndCombinedWriteTo()
    {
        var endPoint = LoadEndPoints(UploadSpec).Single(x => x.NotAsyncMethodName == "UploadJson");

        endPoint.HasBase64RequestPayload.Should().BeTrue();
        endPoint.Base64RequestPropertyId.Should().Be("data");
        Sources.ShouldGenerateBase64JsonRequestMethod(endPoint).Should().BeTrue();
        Sources.ShouldGenerateBufferSupport(endPoint).Should().BeTrue();

        var generatedCode = Sources.GenerateEndPoint(endPoint);
        var generatedInterface = Sources.GenerateEndPointInterface(endPoint);

        // The memory overload replaces the byte[] property parameter; the
        // combined variant adds the sink destination.
        generatedCode.Should().Contain("global::System.ReadOnlyMemory<byte> data,");
        generatedCode.Should().Contain("AutoSDKBase64JsonContent.Split(");
        generatedCode.Should().Contain("new global::G.AutoSDKBase64JsonContent(");
        generatedCode.Should().Contain("Task<long> UploadJsonWriteToAsync(");
        // Two WriteTo variants: model request and memory request.
        generatedCode.Split("UploadJsonWriteToAsync(").Length.Should().Be(3);
        // The old surfaces stay.
        generatedCode.Should().Contain("byte[] data,");
        generatedInterface.Should().Contain("global::System.ReadOnlyMemory<byte> data,");
        generatedInterface.Split("UploadJsonWriteToAsync(").Length.Should().Be(3);
    }

    [TestMethod]
    public void NullableBase64Property_GeneratesNoMemoryUpload()
    {
        // The flattened byte[] parameter for a nullable property is
        // optional with a default, so a memory overload would make calls
        // omitting the payload ambiguous. The model and flattened byte[]
        // surfaces remain the way to send a nullable payload.
        var endPoint = LoadEndPoints(UploadSpec).Single(x => x.NotAsyncMethodName == "NullableJson");

        endPoint.HasBase64RequestPayload.Should().BeFalse();
        Sources.ShouldGenerateBase64JsonRequestMethod(endPoint).Should().BeFalse();
        Sources.GenerateEndPoint(endPoint).Should().NotContain("ReadOnlyMemory<byte>");
    }

    [TestMethod]
    public void OptionalNestedAndMultipleBase64Leaves_GenerateNoMemoryUpload()
    {
        foreach (var (name, schema) in new[]
        {
            // Optional leaf: a call omitting it would be ambiguous with
            // the flattened byte[] overload.
            ("optional", """
                type: object
                properties:
                  data:
                    type: string
                    format: byte
                  text:
                    type: string
                """),
            // Nested leaf: replacing it would mean cloning the model graph.
            ("nested", """
                type: object
                required: [inlineData]
                properties:
                  inlineData:
                    type: object
                    required: [data]
                    properties:
                      data:
                        type: string
                        format: byte
                  text:
                    type: string
                """),
            // Two leaves: no single provable payload.
            ("pair", """
                type: object
                required: [first, second]
                properties:
                  first:
                    type: string
                    format: byte
                  second:
                    type: string
                    format: byte
                """),
            // Array of payloads: wildcard location, not one memory.
            ("array", """
                type: object
                required: [items]
                properties:
                  items:
                    type: array
                    items:
                      type: string
                      format: byte
                """),
        })
        {
            var indentedSchema = string.Join(
                "\n",
                schema.Split('\n').Select(line => "                        " + line));
            var endPoint = LoadEndPoints($"""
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
                {indentedSchema}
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

            endPoint.HasBase64RequestPayload.Should().BeFalse(name);
            Sources.ShouldGenerateBase64JsonRequestMethod(endPoint).Should().BeFalse(name);
            Sources.GenerateEndPoint(endPoint).Should().NotContain("ReadOnlyMemory<byte> data", name);
        }
    }

    [TestMethod]
    public void MultipartBinaryPart_GeneratesMemoryAndSequenceUploadsAndCombinedWriteTo()
    {
        var endPoint = LoadEndPoints(UploadSpec).Single(x => x.NotAsyncMethodName == "UploadMultipart");

        Sources.ShouldGenerateMultipartMemoryMethods(endPoint).Should().BeTrue();
        Sources.ShouldGenerateBufferSupport(endPoint).Should().BeTrue();

        var generatedCode = Sources.GenerateEndPoint(endPoint);
        var generatedInterface = Sources.GenerateEndPointInterface(endPoint);

        generatedCode.Should().Contain("global::System.ReadOnlyMemory<byte> file,");
        generatedCode.Should().Contain("global::System.Buffers.ReadOnlySequence<byte> file,");
        generatedCode.Should().Contain("new global::G.AutoSDKReadOnlyMemoryContent(file)");
        generatedCode.Should().Contain("new global::G.AutoSDKReadOnlySequenceContent(file)");
        // Combined variants: model, memory, and sequence inputs each get
        // a WriteTo sink for the binary response.
        generatedCode.Split("UploadMultipartWriteToAsync(").Length.Should().Be(4);
        generatedInterface.Split("UploadMultipartWriteToAsync(").Length.Should().Be(4);
        // The old surfaces stay, including the stream pair.
        generatedCode.Should().Contain("byte[] file,");
        generatedCode.Should().Contain("global::System.IO.Stream file,");
        // An optional binary part is nullable memory/sequence, omitted
        // when null (a nullable struct has no != against default).
        generatedCode.Should().Contain("global::System.ReadOnlyMemory<byte>? image = default");
        generatedCode.Should().Contain("global::System.Buffers.ReadOnlySequence<byte>? image = default");
        generatedCode.Should().Contain("if (image is not null)");
    }

    [TestMethod]
    public void RawBinaryBodyWithBinaryResponse_GeneratesCombinedMemoryWriteTo()
    {
        var endPoint = LoadEndPoints(UploadSpec).Single(x => x.NotAsyncMethodName == "UploadRaw");

        var generatedCode = Sources.GenerateEndPoint(endPoint);

        // Model/byte[] WriteTo plus the combined memory WriteTo.
        generatedCode.Split("UploadRawWriteToAsync(").Length.Should().Be(3);
        generatedCode.Should().Contain("global::System.ReadOnlyMemory<byte> request,");
        generatedCode.Should().Contain("AutoSDKBufferWriterCopy.WriteToAsync(");
    }

    [TestMethod]
    public void Runtime_MemoryUploadsRetryByteExactAndCombinedWriteToDecodes()
    {
        var probe = CompileProbe();
        var result = probe.GetMethod("Run")!.Invoke(null, null)!;
        var (jsonBodies, jsonPayload, jsonContentLength, multipartBodies,
             multipartPayload, sequenceBody, rawBodies, rawPayload) =
            ((string, string, long?, string, string, string, string, string))result;

        // The same borrowed memory was resent on the retry, byte for
        // byte, with the other fields serialized exactly as the model
        // overload serializes them.
        var jsonAttempts = jsonBodies.Split('|');
        jsonAttempts.Length.Should().Be(2);
        jsonAttempts[1].Should().Be(jsonAttempts[0]);
        jsonAttempts[0].Should().Contain("\"mimeType\":\"text/plain\"");
        jsonAttempts[0].Should().Contain("\"count\":3");
        var dataField = jsonAttempts[0].Split("\"data\":\"")[1].Split('"')[0];
        System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(dataField))
            .Should().Be("hello payload");
        jsonContentLength.Should().Be(System.Text.Encoding.UTF8.GetByteCount(jsonAttempts[0]));
        jsonPayload.Should().Be("hello");

        var multipartAttempts = multipartBodies.Split('|');
        multipartAttempts.Length.Should().Be(2);
        // The multipart boundary is regenerated per attempt; everything
        // else, including the payload part bytes, is identical.
        NormalizeBoundary(multipartAttempts[1]).Should().Be(NormalizeBoundary(multipartAttempts[0]));
        multipartAttempts[0].Should().Contain("multipart-payload-bytes");
        multipartAttempts[0].Should().Contain("purpose");
        multipartAttempts[0].Should().Contain("data.bin");
        multipartAttempts[0].Should().NotContain("name=\"image\"");
        multipartPayload.Should().Be("resp");

        sequenceBody.Should().Contain("seq-payload-bytes");

        var rawAttempts = rawBodies.Split('|');
        rawAttempts.Length.Should().Be(2);
        rawAttempts.Should().BeEquivalentTo("raw-payload", "raw-payload");
        rawPayload.Should().Be("raw-resp");
    }

    [TestMethod]
    public void Runtime_ErrorStatusWritesNothingToDestination()
    {
        var probe = CompileProbe();
        var result = probe.GetMethod("RunError")!.Invoke(null, null)!;
        var (jsonDestinationLength, multipartDestinationLength) = ((long, long))result;

        jsonDestinationLength.Should().Be(0);
        multipartDestinationLength.Should().Be(0);
    }

    [TestMethod]
    public void Runtime_UploadAllocationsStayBoundedForLargePayload()
    {
        var probe = CompileProbe();
        var result = probe.GetMethod("MeasureAllocations")!.Invoke(null, null)!;
        var (base64Allocated, multipartAllocated, sequenceAllocated) = ((long, long, long))result;

        TestContext.WriteLine(
            $"warm allocations for a 768 KiB payload: base64-json {base64Allocated} B/op, " +
            $"multipart-memory {multipartAllocated} B/op, multipart-sequence {sequenceAllocated} B/op");

        // A 768 KiB payload sent warm through a discarding handler: the
        // borrowed memory is encoded/written chunk by chunk from rented
        // buffers, so allocations stay in the small-object noise instead
        // of scaling with the payload (a materialized base64 string alone
        // would be 1 MiB).
        base64Allocated.Should().BeLessThan(64 * 1024,
            $"warm base64-json upload allocated {base64Allocated} bytes for a 768 KiB payload");
        multipartAllocated.Should().BeLessThan(64 * 1024,
            $"warm multipart memory upload allocated {multipartAllocated} bytes for a 768 KiB payload");
        sequenceAllocated.Should().BeLessThan(64 * 1024,
            $"warm multipart sequence upload allocated {sequenceAllocated} bytes for a 768 KiB payload");
    }

    private static string NormalizeBoundary(string body)
    {
        var boundary = body.Split('\n')[0].Trim().TrimStart('-');
        return body.Replace(boundary, "BOUNDARY", StringComparison.Ordinal);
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
        var data = CSharpPipeline.PrepareAndEnrich(((UploadSpec, settings), settings));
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
            assemblyName: "BufferUploadProbe",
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
                private sealed class Handler : global::System.Net.Http.HttpMessageHandler
                {
                    public global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.List<string>> Bodies { get; } =
                        new global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.List<string>>();

                    public long? JsonContentLength { get; private set; }

                    public bool FailWithError { get; set; }

                    public bool DiscardBodies { get; set; }

                    public long DiscardedBytes { get; private set; }

                    private readonly global::System.Collections.Generic.Dictionary<string, int> _attempts =
                        new global::System.Collections.Generic.Dictionary<string, int>();

                    protected override async global::System.Threading.Tasks.Task<global::System.Net.Http.HttpResponseMessage> SendAsync(
                        global::System.Net.Http.HttpRequestMessage request,
                        global::System.Threading.CancellationToken cancellationToken)
                    {
                        var path = request.RequestUri!.AbsolutePath;
                        if (DiscardBodies)
                        {
                            // Simulate a transport: serialize the content
                            // into a discarding stream without buffering it.
                            var discard = new DiscardStream();
                            await request.Content!.CopyToAsync(discard).ConfigureAwait(false);
                            DiscardedBytes += discard.Written;
                        }
                        else
                        {
                            var body = await request.Content!.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
                            if (!Bodies.TryGetValue(path, out var list))
                            {
                                list = new global::System.Collections.Generic.List<string>();
                                Bodies[path] = list;
                            }

                            list.Add(body);
                            if (path == "/upload-json")
                            {
                                JsonContentLength = request.Content!.Headers.ContentLength;
                            }
                        }

                        if (FailWithError)
                        {
                            return new global::System.Net.Http.HttpResponseMessage(
                                global::System.Net.HttpStatusCode.BadRequest)
                            {
                                Content = new global::System.Net.Http.StringContent("{\"error\":\"no\"}"),
                            };
                        }

                        _attempts.TryGetValue(path, out var attempt);
                        _attempts[path] = attempt + 1;
                        if (!DiscardBodies && attempt == 0 &&
                            (path == "/upload-json" || path == "/multipart" || path == "/raw"))
                        {
                            return new global::System.Net.Http.HttpResponseMessage(
                                global::System.Net.HttpStatusCode.ServiceUnavailable);
                        }

                        return path switch
                        {
                            "/upload-json" => Json("{\"mimeType\":\"text/plain\",\"data\":\"aGVsbG8=\"}"),
                            "/nullable-json" => Json("{\"text\":\"hi\"}"),
                            "/multipart" => Bytes("resp"),
                            "/raw" => Bytes("raw-resp"),
                            _ => new global::System.Net.Http.HttpResponseMessage(
                                global::System.Net.HttpStatusCode.NotFound),
                        };
                    }

                    private static global::System.Net.Http.HttpResponseMessage Json(string body) =>
                        new global::System.Net.Http.HttpResponseMessage(global::System.Net.HttpStatusCode.OK)
                        {
                            Content = new global::System.Net.Http.StringContent(
                                body,
                                global::System.Text.Encoding.UTF8,
                                "application/json"),
                        };

                    private static global::System.Net.Http.HttpResponseMessage Bytes(string body) =>
                        new global::System.Net.Http.HttpResponseMessage(global::System.Net.HttpStatusCode.OK)
                        {
                            Content = new global::System.Net.Http.ByteArrayContent(
                                global::System.Text.Encoding.UTF8.GetBytes(body))
                            {
                                Headers =
                                {
                                    ContentType = new global::System.Net.Http.Headers.MediaTypeHeaderValue(
                                        "application/octet-stream"),
                                },
                            },
                        };
                }

                private sealed class DiscardStream : global::System.IO.Stream
                {
                    public long Written { get; private set; }

                    public override bool CanRead => false;
                    public override bool CanSeek => false;
                    public override bool CanWrite => true;
                    public override long Length => Written;
                    public override long Position
                    {
                        get => Written;
                        set => throw new global::System.NotSupportedException();
                    }

                    public override void Flush()
                    {
                    }

                    public override int Read(byte[] buffer, int offset, int count) =>
                        throw new global::System.NotSupportedException();

                    public override long Seek(long offset, global::System.IO.SeekOrigin origin) =>
                        throw new global::System.NotSupportedException();

                    public override void SetLength(long value) =>
                        throw new global::System.NotSupportedException();

                    public override void Write(byte[] buffer, int offset, int count) =>
                        Written += count;

                    public override global::System.Threading.Tasks.ValueTask WriteAsync(
                        global::System.ReadOnlyMemory<byte> buffer,
                        global::System.Threading.CancellationToken cancellationToken = default)
                    {
                        Written += buffer.Length;
                        return default;
                    }
                }

                private static AutoSDKRequestOptions RetryOptions => new AutoSDKRequestOptions
                {
                    Retry = new AutoSDKRetryOptions
                    {
                        MaxAttempts = 2,
                        Delay = global::System.TimeSpan.Zero,
                    },
                };

                public static (string, string, long?, string, string, string, string, string) Run()
                {
                    return RunAsync().GetAwaiter().GetResult();
                }

                private static async global::System.Threading.Tasks.Task<(string, string, long?, string, string, string, string, string)> RunAsync()
                {
                    var handler = new Handler();
                    using var httpClient = new global::System.Net.Http.HttpClient(handler)
                    {
                        BaseAddress = new global::System.Uri("http://localhost/"),
                    };
                    using var client = new Api(httpClient, disposeHttpClient: false);

                    // Combined: base64 memory upload + base64 sink, retried.
                    var jsonDestination = new global::System.Buffers.ArrayBufferWriter<byte>();
                    await client.UploadJsonWriteToAsync(
                        data: new global::System.ReadOnlyMemory<byte>(
                            global::System.Text.Encoding.UTF8.GetBytes("hello payload")),
                        mimeType: "text/plain",
                        destination: jsonDestination,
                        count: 3,
                        requestOptions: RetryOptions).ConfigureAwait(false);
                    var jsonPayload = global::System.Text.Encoding.UTF8.GetString(jsonDestination.WrittenSpan);

                    // Combined: multipart memory upload + binary sink, retried.
                    var multipartDestination = new global::System.Buffers.ArrayBufferWriter<byte>();
                    await client.UploadMultipartWriteToAsync(
                        file: new global::System.ReadOnlyMemory<byte>(
                            global::System.Text.Encoding.UTF8.GetBytes("multipart-payload-bytes")),
                        purpose: "assistants",
                        destination: multipartDestination,
                        filename: "data.bin",
                        requestOptions: RetryOptions).ConfigureAwait(false);
                    var multipartPayload = global::System.Text.Encoding.UTF8.GetString(multipartDestination.WrittenSpan);

                    // Multipart sequence upload from three segments.
                    var lastSegment = new Segment(global::System.Text.Encoding.UTF8.GetBytes("-bytes"));
                    var firstSegment = new Segment(
                        global::System.Text.Encoding.UTF8.GetBytes("seq-"),
                        new Segment(
                            global::System.Text.Encoding.UTF8.GetBytes("payload"),
                            lastSegment));
                    var sequence = new global::System.Buffers.ReadOnlySequence<byte>(
                        firstSegment, 0, lastSegment, lastSegment.Memory.Length);
                    var sequenceResponse = await client.UploadMultipartAsync(
                        file: sequence,
                        purpose: "assistants",
                        filename: "data.bin").ConfigureAwait(false);
                    if (global::System.Text.Encoding.UTF8.GetString(sequenceResponse) != "resp")
                    {
                        throw new global::System.InvalidOperationException("Sequence response mismatch.");
                    }

                    // Optional binary part present: sent from memory.
                    await client.UploadMultipartAsync(
                        file: new global::System.ReadOnlyMemory<byte>(
                            global::System.Text.Encoding.UTF8.GetBytes("multipart-payload-bytes")),
                        purpose: "assistants",
                        filename: "data.bin",
                        imagename: "image.bin",
                        image: new global::System.ReadOnlyMemory<byte>(
                            global::System.Text.Encoding.UTF8.GetBytes("optional-image-bytes"))).ConfigureAwait(false);
                    if (!handler.Bodies["/multipart"][3].Contains("optional-image-bytes") ||
                        !handler.Bodies["/multipart"][3].Contains("name=\"image\""))
                    {
                        throw new global::System.InvalidOperationException("Optional image part missing.");
                    }

                    // Combined: raw memory upload + binary sink, retried.
                    var rawDestination = new global::System.Buffers.ArrayBufferWriter<byte>();
                    await client.UploadRawWriteToAsync(
                        request: new global::System.ReadOnlyMemory<byte>(
                            global::System.Text.Encoding.UTF8.GetBytes("raw-payload")),
                        destination: rawDestination,
                        requestOptions: RetryOptions).ConfigureAwait(false);
                    var rawPayload = global::System.Text.Encoding.UTF8.GetString(rawDestination.WrittenSpan);

                    return (
                        string.Join("|", handler.Bodies["/upload-json"]),
                        jsonPayload,
                        handler.JsonContentLength,
                        string.Join("|", handler.Bodies["/multipart"].GetRange(0, 2)),
                        multipartPayload,
                        handler.Bodies["/multipart"][2],
                        string.Join("|", handler.Bodies["/raw"]),
                        rawPayload);
                }

                public static (long, long) RunError()
                {
                    return RunErrorAsync().GetAwaiter().GetResult();
                }

                private static async global::System.Threading.Tasks.Task<(long, long)> RunErrorAsync()
                {
                    var handler = new Handler { FailWithError = true };
                    using var httpClient = new global::System.Net.Http.HttpClient(handler)
                    {
                        BaseAddress = new global::System.Uri("http://localhost/"),
                    };
                    using var client = new Api(httpClient, disposeHttpClient: false);

                    var jsonDestination = new global::System.Buffers.ArrayBufferWriter<byte>();
                    try
                    {
                        await client.UploadJsonWriteToAsync(
                            data: new global::System.ReadOnlyMemory<byte>(
                                global::System.Text.Encoding.UTF8.GetBytes("hello payload")),
                            mimeType: "text/plain",
                            destination: jsonDestination).ConfigureAwait(false);
                        throw new global::System.InvalidOperationException("Expected an ApiException.");
                    }
                    catch (ApiException)
                    {
                    }

                    var multipartDestination = new global::System.Buffers.ArrayBufferWriter<byte>();
                    try
                    {
                        await client.UploadMultipartWriteToAsync(
                            file: new global::System.ReadOnlyMemory<byte>(
                                global::System.Text.Encoding.UTF8.GetBytes("multipart-payload-bytes")),
                            purpose: "assistants",
                            destination: multipartDestination,
                            filename: "data.bin").ConfigureAwait(false);
                        throw new global::System.InvalidOperationException("Expected an ApiException.");
                    }
                    catch (ApiException)
                    {
                    }

                    return (jsonDestination.WrittenCount, multipartDestination.WrittenCount);
                }

                public static (long, long, long) MeasureAllocations()
                {
                    return MeasureAllocationsAsync().GetAwaiter().GetResult();
                }

                private static async global::System.Threading.Tasks.Task<(long, long, long)> MeasureAllocationsAsync()
                {
                    var payload = new byte[768 * 1024];
                    new global::System.Random(42).NextBytes(payload);
                    var memory = new global::System.ReadOnlyMemory<byte>(payload);
                    var lastSegment = new Segment(new global::System.ReadOnlyMemory<byte>(payload, 512 * 1024, 256 * 1024));
                    var firstSegment = new Segment(
                        new global::System.ReadOnlyMemory<byte>(payload, 0, 256 * 1024),
                        new Segment(
                            new global::System.ReadOnlyMemory<byte>(payload, 256 * 1024, 256 * 1024),
                            lastSegment));
                    var sequence = new global::System.Buffers.ReadOnlySequence<byte>(
                        firstSegment, 0, lastSegment, lastSegment.Memory.Length);

                    var handler = new Handler { DiscardBodies = true };
                    using var httpClient = new global::System.Net.Http.HttpClient(handler)
                    {
                        BaseAddress = new global::System.Uri("http://localhost/"),
                    };
                    using var client = new Api(httpClient, disposeHttpClient: false);

                    async global::System.Threading.Tasks.Task<long> Measure(
                        global::System.Func<global::System.Threading.Tasks.Task> call)
                    {
                        // Warm, then average over several calls: the
                        // process-wide counter also sees background
                        // threadpool noise, which a single call cannot
                        // distinguish from the upload itself.
                        for (var i = 0; i < 3; i++)
                        {
                            await call().ConfigureAwait(false);
                        }

                        global::System.GC.Collect();
                        global::System.GC.WaitForPendingFinalizers();
                        var before = global::System.GC.GetTotalAllocatedBytes(precise: true);
                        for (var i = 0; i < 5; i++)
                        {
                            await call().ConfigureAwait(false);
                        }

                        return (global::System.GC.GetTotalAllocatedBytes(precise: true) - before) / 5;
                    }

                    var base64Allocated = await Measure(async () =>
                    {
                        var model = await client.UploadJsonAsync(
                            data: memory,
                            mimeType: "application/octet-stream").ConfigureAwait(false);
                        if (model.Data == null)
                        {
                            throw new global::System.InvalidOperationException("Missing response payload.");
                        }
                    }).ConfigureAwait(false);

                    var multipartAllocated = await Measure(async () =>
                    {
                        var response = await client.UploadMultipartAsync(
                            file: memory,
                            purpose: "assistants",
                            filename: "data.bin").ConfigureAwait(false);
                        if (response.Length != 4)
                        {
                            throw new global::System.InvalidOperationException("Multipart response mismatch.");
                        }
                    }).ConfigureAwait(false);

                    var sequenceAllocated = await Measure(async () =>
                    {
                        var response = await client.UploadMultipartAsync(
                            file: sequence,
                            purpose: "assistants",
                            filename: "data.bin").ConfigureAwait(false);
                        if (response.Length != 4)
                        {
                            throw new global::System.InvalidOperationException("Sequence response mismatch.");
                        }
                    }).ConfigureAwait(false);

                    if (handler.DiscardedBytes < 3L * 768 * 1024)
                    {
                        throw new global::System.InvalidOperationException(
                            "Handler discarded only " + handler.DiscardedBytes + " bytes.");
                    }

                    return (base64Allocated, multipartAllocated, sequenceAllocated);
                }

                private sealed class Segment : global::System.Buffers.ReadOnlySequenceSegment<byte>
                {
                    public Segment(global::System.ReadOnlyMemory<byte> memory, Segment? next = null)
                    {
                        Memory = memory;
                        Next = next;
                        RunningIndex = 0;
                        if (next != null)
                        {
                            next.RunningIndex = memory.Length;
                            if (next.Next is Segment last)
                            {
                                last.RunningIndex = memory.Length + next.Memory.Length;
                            }
                        }
                    }
                }
            }
        }
        """;
}
