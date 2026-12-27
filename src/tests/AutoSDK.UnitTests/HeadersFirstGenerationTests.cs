using System.Reflection;
using AutoSDK.Generation;
using AutoSDK.Models;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace AutoSDK.UnitTests;

/// <summary>
/// Headers-first response surface: <c>CompletionOption</c> plus
/// <c>OnResponseHeadersAsync</c> on client/request options. A long-lived
/// response body (a consent wait that answers hours later) must not hide
/// headers the server committed at the start of the wait.
/// </summary>
[TestClass]
public class HeadersFirstGenerationTests
{
    private static Settings DefaultSettings => Settings.Default with
    {
        Namespace = "G",
        ClassName = "Api",
    };

    private const string Spec = """
        openapi: 3.0.3
        info:
          title: Test
          version: 1.0.0
        paths:
          /wait:
            post:
              operationId: waitForDecision
              responses:
                '200':
                  description: OK
                  content:
                    application/json:
                      schema:
                        type: object
                        properties:
                          id:
                            type: string
        """;

    [TestMethod]
    public void Runtime_HeadersCallbackRunsBeforeBodyWithHeadersReadAndAfterWithContentRead()
    {
        var probe = CompileProbe();
        var result = (string)probe.GetMethod("Run")!.Invoke(null, null)!;

        // Default buffering: the body is read before SendAsync returns, so
        // the callback can only observe headers afterwards. HeadersRead:
        // the callback fires at header time, before the body is touched,
        // and it also fires for an error status before the throw.
        result.Should().Be(
            "default:body,headers:req-1|headers-first:headers:req-1,body|error:headers:req-2,body,api-exception");
    }

    private static Type CompileProbe()
    {
        var settings = DefaultSettings with
        {
            TargetFramework = "net8.0",
            GenerateSdk = true,
            GenerateModels = true,
            GenerateMethods = true,
            GenerateConstructors = true,
        };
        var data = CSharpPipeline.PrepareAndEnrich(((Spec, settings), settings));
        var files = CSharpPipeline.GenerateFiles(data);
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
            assemblyName: "HeadersFirstProbe",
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

        return Assembly.Load(stream.ToArray()).GetType("G.Probe")!;
    }

    private const string ProbeSource = """
        namespace G
        {
            public static class Probe
            {
                private sealed class OrderContent : global::System.Net.Http.HttpContent
                {
                    private readonly byte[] _bytes;
                    private readonly global::System.Collections.Generic.List<string> _order;

                    public OrderContent(
                        string text,
                        global::System.Collections.Generic.List<string> order)
                    {
                        _bytes = global::System.Text.Encoding.UTF8.GetBytes(text);
                        _order = order;
                        Headers.ContentType = new global::System.Net.Http.Headers.MediaTypeHeaderValue("application/json");
                    }

                    protected override async global::System.Threading.Tasks.Task SerializeToStreamAsync(
                        global::System.IO.Stream stream,
                        global::System.Net.TransportContext? context)
                    {
                        _order.Add("body");
                        await stream.WriteAsync(_bytes, 0, _bytes.Length).ConfigureAwait(false);
                    }

                    protected override bool TryComputeLength(out long length)
                    {
                        length = _bytes.Length;
                        return true;
                    }

                    protected override global::System.Threading.Tasks.Task<global::System.IO.Stream> CreateContentReadStreamAsync(
                        global::System.Threading.CancellationToken cancellationToken)
                    {
                        _order.Add("body");
                        return global::System.Threading.Tasks.Task.FromResult<global::System.IO.Stream>(
                            new global::System.IO.MemoryStream(_bytes));
                    }
                }

                private sealed class Handler : global::System.Net.Http.HttpMessageHandler
                {
                    public global::System.Collections.Generic.List<string> Order { get; } =
                        new global::System.Collections.Generic.List<string>();

                    public bool Fail { get; set; }

                    protected override global::System.Threading.Tasks.Task<global::System.Net.Http.HttpResponseMessage> SendAsync(
                        global::System.Net.Http.HttpRequestMessage request,
                        global::System.Threading.CancellationToken cancellationToken)
                    {
                        var response = new global::System.Net.Http.HttpResponseMessage(
                            Fail
                                ? global::System.Net.HttpStatusCode.InternalServerError
                                : global::System.Net.HttpStatusCode.OK)
                        {
                            Content = new OrderContent("{\"id\":\"done\"}", Order),
                        };
                        response.Headers.TryAddWithoutValidation(
                            "X-Request-Id",
                            Fail ? "req-2" : "req-1");
                        return global::System.Threading.Tasks.Task.FromResult(response);
                    }
                }

                public static string Run()
                {
                    return RunAsync().GetAwaiter().GetResult();
                }

                private static async global::System.Threading.Tasks.Task<string> RunAsync()
                {
                    var handler = new Handler();
                    using var httpClient = new global::System.Net.Http.HttpClient(handler)
                    {
                        BaseAddress = new global::System.Uri("http://localhost/"),
                    };
                    using var client = new Api(httpClient, disposeHttpClient: false);

                    global::System.Func<global::System.Net.Http.HttpResponseMessage, global::System.Threading.CancellationToken, global::System.Threading.Tasks.Task> callback =
                        (response, _) =>
                        {
                            handler.Order.Add(
                                "headers:" + global::System.Linq.Enumerable.First(
                                    response.Headers.GetValues("X-Request-Id")));
                            return global::System.Threading.Tasks.Task.CompletedTask;
                        };

                    await client.WaitForDecisionAsync(
                        requestOptions: new AutoSDKRequestOptions
                        {
                            OnResponseHeadersAsync = callback,
                        }).ConfigureAwait(false);
                    var byDefault = "default:" + string.Join(",", handler.Order);

                    handler.Order.Clear();
                    await client.WaitForDecisionAsync(
                        requestOptions: new AutoSDKRequestOptions
                        {
                            CompletionOption = global::System.Net.Http.HttpCompletionOption.ResponseHeadersRead,
                            OnResponseHeadersAsync = callback,
                        }).ConfigureAwait(false);
                    var headersFirst = "headers-first:" + string.Join(",", handler.Order);

                    handler.Order.Clear();
                    handler.Fail = true;
                    try
                    {
                        await client.WaitForDecisionAsync(
                            requestOptions: new AutoSDKRequestOptions
                            {
                                CompletionOption = global::System.Net.Http.HttpCompletionOption.ResponseHeadersRead,
                                OnResponseHeadersAsync = callback,
                            }).ConfigureAwait(false);
                        handler.Order.Add("no-throw");
                    }
                    catch (ApiException)
                    {
                        handler.Order.Add("api-exception");
                    }

                    var error = "error:" + string.Join(",", handler.Order);
                    return byDefault + "|" + headersFirst + "|" + error;
                }
            }
        }
        """;
}
