using AutoSDK.Extensions;
using AutoSDK.Generation;
using AutoSDK.Models;
using AutoSDK.Naming.Methods;

namespace AutoSDK.UnitTests;

[TestClass]
public class ResponseTypeInferenceTests
{
    private static readonly Lazy<AutoSDK.Models.Data> ElevenLabsDefaultData = new(
        static () => LoadDataFromResource(
            "elevenlabs.json",
            DefaultSettings with
            {
                IgnoreOpenApiErrors = true,
            }));

    private static readonly Lazy<AutoSDK.Models.Data> ElevenLabsMethodAndPathData = new(
        static () => LoadDataFromResource(
            "elevenlabs.json",
            DefaultSettings with
            {
                IgnoreOpenApiErrors = true,
                MethodNamingConvention = MethodNamingConvention.MethodAndPath,
            }));

    private static readonly Lazy<AutoSDK.Models.Data> CohereStreamingData = new(
        static () => LoadDataFromResource(
            "cohere.yaml",
            DefaultSettings with
            {
                IgnoreOpenApiErrors = true,
            }));

    private static Settings DefaultSettings => Settings.Default with
    {
        Namespace = "G",
        ClassName = "Api",
    };

    [TestMethod]
    [DataRow("audio/mpeg")]
    [DataRow("audio/*")]
    [DataRow("application/octet-stream")]
    [DataRow("application/zip")]
    public void EmptyBinaryMediaTypeResponse_GeneratesByteArrayReturnType(string mimeType)
    {
        var endPoint = LoadEndPoint($@"openapi: 3.0.1
info:
  title: Test
  version: 1.0.0
paths:
  /audio:
    get:
      operationId: getAudio
      responses:
        '200':
          description: OK
          content:
            '{mimeType}': {{}}
");

        endPoint.ContentType.Should().Be(ContentType.ByteArray);
        endPoint.SuccessResponse.Type.CSharpTypeWithoutNullability.Should().Be("byte[]");

        var generatedCode = Sources.GenerateEndPoint(endPoint);
        var generatedInterface = Sources.GenerateEndPointInterface(endPoint);

        generatedCode.Should().Contain("Task<byte[]> GetAudioAsync(");
        generatedCode.Should().Contain("Task<global::System.IO.Stream> GetAudioAsStreamAsync(");
        generatedCode.Should().Contain("Task<long> GetAudioWriteToAsync(");
        generatedCode.Should().Contain("global::System.Buffers.IBufferWriter<byte> destination");
        generatedCode.Should().Contain("ReadAsByteArrayAsync(");
        generatedCode.Should().Contain("HttpCompletionOption.ResponseHeadersRead");
        generatedCode.Should().Contain("return new global::G.ResponseStream(__response, __content);");
        generatedCode.Should().Contain("return __response.Body;");
        generatedCode.Should().Contain("body: __content");
        generatedInterface.Should().Contain("Task<global::System.IO.Stream> GetAudioAsStreamAsync(");
        generatedInterface.Should().Contain("Task<long> GetAudioWriteToAsync(");
        generatedInterface.Should().Contain("Task<global::G.AutoSDKHttpResponse<global::System.IO.Stream>> GetAudioAsStreamAsResponseAsync(");
        var wrappedStream = Sources.GenerateMethod(endPoint, returnResponseWrapper: true, returnStreamResponse: true);
        wrappedStream.Should().Contain("HttpCompletionOption.ResponseHeadersRead");
        wrappedStream.Should().Contain("body: new global::G.ResponseStream(__response, __content)");
        wrappedStream.Should().NotContain("ReadAsByteArrayAsync");
        Sources.ShouldGenerateResponseStreamSupport(endPoint).Should().BeTrue();
    }

    [TestMethod]
    public void ExplicitBinarySchema_UsesByteArrayTransportForUnknownMimeType()
    {
        var endPoint = LoadEndPoint(@"openapi: 3.0.1
info:
  title: Test
  version: 1.0.0
paths:
  /document:
    get:
      operationId: getDocument
      responses:
        '200':
          description: OK
          content:
            'application/pdf':
              schema:
                type: string
                format: binary
");

        endPoint.ContentType.Should().Be(ContentType.ByteArray);
        endPoint.SuccessResponse.Type.CSharpTypeWithoutNullability.Should().Be("byte[]");

        var generatedCode = Sources.GenerateEndPoint(endPoint);

        generatedCode.Should().Contain("Task<byte[]> GetDocumentAsync(");
        generatedCode.Should().Contain("Task<global::System.IO.Stream> GetDocumentAsStreamAsync(");
        generatedCode.Should().Contain("ReadAsByteArrayAsync(");
        generatedCode.Should().Contain("HttpCompletionOption.ResponseHeadersRead");
        generatedCode.Should().Contain("return new global::G.ResponseStream(__response, __content);");
        generatedCode.Should().Contain("return __response.Body;");
        generatedCode.Should().Contain("body: __content");
        Sources.ShouldGenerateResponseStreamSupport(endPoint).Should().BeTrue();
    }

    [TestMethod]
    public void RealElevenLabsBufferedBinaryResponses_GenerateByteArrayMethods()
    {
        var data = ElevenLabsDefaultData.Value;
        var expectedPaths = new[]
        {
            "\"/v1/audio-isolation\"",
            "$\"/v1/voices/{voiceId}/samples/{sampleId}/audio\"",
        };

        foreach (var expectedPath in expectedPaths)
        {
            var endPoint = data.Methods.Single(x => string.Equals(x.Path, expectedPath, StringComparison.Ordinal));

            endPoint.ContentType.Should().Be(ContentType.ByteArray);
            endPoint.SuccessResponse.Type.CSharpTypeWithoutNullability.Should().Be("byte[]");

            var generatedCode = Sources.GenerateEndPoint(endPoint);

            generatedCode.Should().Contain("Task<byte[]>");
            generatedCode.Should().Contain("Task<global::System.IO.Stream>");
            generatedCode.Should().Contain("HttpCompletionOption.ResponseHeadersRead");
            generatedCode.Should().Contain("return new global::G.ResponseStream(__response, __content);");
            generatedCode.Should().Contain("ReadAsByteArrayAsync(");
            generatedCode.Should().Contain("return __response.Body;");
            generatedCode.Should().Contain("body: __content");
            Sources.ShouldGenerateResponseStreamSupport(endPoint).Should().BeTrue();
        }
    }

    [TestMethod]
    public void RealElevenLabsFernBinaryStreamingResponses_GenerateStreamMethods()
    {
        var data = ElevenLabsDefaultData.Value;
        var expectedPaths = new[]
        {
            "\"/v1/audio-isolation/stream\"",
            "$\"/v1/convai/conversations/{conversationId}/audio\"",
            "$\"/v1/text-to-speech/{voiceId}/stream\"",
            "$\"/v1/speech-to-speech/{voiceId}/stream\"",
            "$\"/v1/studio/projects/{projectId}/snapshots/{projectSnapshotId}/stream\"",
            "$\"/v1/studio/projects/{projectId}/chapters/{chapterId}/snapshots/{chapterSnapshotId}/stream\"",
        };

        foreach (var expectedPath in expectedPaths)
        {
            var endPoint = data.Methods.Single(x => string.Equals(x.Path, expectedPath, StringComparison.Ordinal));

            endPoint.RawStream.Should().BeTrue($"Path={endPoint.Path}, StreamFormat={endPoint.StreamFormat}, ContentType={endPoint.ContentType}, ReturnType={endPoint.SuccessResponse.Type.CSharpTypeWithoutNullability}");
            endPoint.ContentType.Should().Be(ContentType.Stream);
            endPoint.SuccessResponse.Type.CSharpTypeWithoutNullability.Should().Be("global::System.IO.Stream");

            var generatedCode = Sources.GenerateEndPoint(endPoint);

            generatedCode.Should().Contain("Task<global::System.IO.Stream>");
            generatedCode.Should().Contain("HttpCompletionOption.ResponseHeadersRead");
            generatedCode.Should().Contain("body: new global::G.ResponseStream(__response, __content)");
            generatedCode.Should().NotContain("using var __response = await HttpClient.SendAsync(");
            generatedCode.Should().NotContain("ReadAsByteArrayAsync(");
            Sources.ShouldGenerateResponseStreamSupport(endPoint).Should().BeTrue();
        }
    }

    [TestMethod]
    public void RealElevenLabsFernJsonStreamingResponses_GenerateAsyncEnumerableMethods()
    {
        var data = ElevenLabsMethodAndPathData.Value;
        var expectedPaths = new[]
        {
            "$\"/v1/text-to-speech/{voiceId}/stream/with-timestamps\"",
            "\"/v1/text-to-dialogue/stream/with-timestamps\"",
        };

        foreach (var expectedPath in expectedPaths)
        {
            var endPoint = data.Methods.Single(x => string.Equals(x.Path, expectedPath, StringComparison.Ordinal));

            endPoint.EnumerableStream.Should().BeTrue();
            endPoint.ContentType.Should().Be(ContentType.String);
            endPoint.SuccessResponse.Type.CSharpTypeWithoutNullability.Should().NotBe("string");

            var generatedCode = Sources.GenerateEndPoint(endPoint);

            generatedCode.Should().Contain("IAsyncEnumerable<");
            generatedCode.Should().Contain("HttpCompletionOption.ResponseHeadersRead");
            generatedCode.Should().Contain("ReadLineAsync()");
            generatedCode.Should().Contain("String.IsNullOrWhiteSpace(__content)");
            generatedCode.Should().Contain("continue;");
            generatedCode.Should().Contain("yield return __streamedResponse;");
            generatedCode.Should().NotContain("Task<byte[]>");
        }
    }

    [TestMethod]
    public void RealCohereFernStreamingMetadata_SplitsChatIntoRegularAndNdjsonStreamMethods()
    {
        var data = CohereStreamingData.Value;
        var chatEndPoints = data.Methods
            .Where(x => string.Equals(x.Path, "\"/v1/chat\"", StringComparison.Ordinal))
            .ToArray();

        chatEndPoints.Should().HaveCount(2);
        chatEndPoints.Select(x => x.ForcedRequestStreamValue).Should().BeEquivalentTo([false, true]);

        var regularEndPoint = chatEndPoints.Single(x => x.ForcedRequestStreamValue == false);
        var streamEndPoint = chatEndPoints.Single(x => x.ForcedRequestStreamValue == true);
        regularEndPoint.SuccessResponse.Type.CSharpTypeWithoutNullability.Should().Be("global::G.NonStreamedChatResponse");
        streamEndPoint.SuccessResponse.Type.CSharpTypeWithoutNullability.Should().Be("global::G.StreamedChatResponse");

        regularEndPoint.StreamFormat.Should().Be(StreamFormat.None);
        var regularCode = Sources.GenerateEndPoint(regularEndPoint);
        regularCode.Should().Contain("Task<global::G.NonStreamedChatResponse> ChatAsync(");
        regularCode.Should().NotContain("Task<global::G.OneOf<");

        streamEndPoint.StreamFormat.Should().Be(StreamFormat.Ndjson);
        var streamCode = Sources.GenerateEndPoint(streamEndPoint);
        streamCode.Should().Contain("IAsyncEnumerable<global::G.StreamedChatResponse> ChatAsStreamAsync(");
        streamCode.Should().Contain("ReadLineAsync()");
        streamCode.Should().NotContain("Task<global::G.OneOf<");
    }

    [TestMethod]
    public void RealCohereFernStreamingMetadata_SplitsChatV2IntoRegularAndSseStreamMethods()
    {
        var data = CohereStreamingData.Value;
        var chatEndPoints = data.Methods
            .Where(x => string.Equals(x.Path, "\"/v2/chat\"", StringComparison.Ordinal))
            .ToArray();

        chatEndPoints.Should().HaveCount(2);
        chatEndPoints.Select(x => x.ForcedRequestStreamValue).Should().BeEquivalentTo([false, true]);

        var regularEndPoint = chatEndPoints.Single(x => x.ForcedRequestStreamValue == false);
        var streamEndPoint = chatEndPoints.Single(x => x.ForcedRequestStreamValue == true);
        regularEndPoint.SuccessResponse.Type.CSharpTypeWithoutNullability.Should().Be("global::G.ChatResponse");
        streamEndPoint.SuccessResponse.Type.CSharpTypeWithoutNullability.Should().Be("global::G.StreamedChatResponseV2");

        regularEndPoint.StreamFormat.Should().Be(StreamFormat.None);
        var regularCode = Sources.GenerateEndPoint(regularEndPoint);
        regularCode.Should().Contain("Task<global::G.ChatResponse> Chat2Async(");
        regularCode.Should().NotContain("Task<global::G.OneOf<");

        streamEndPoint.StreamFormat.Should().Be(StreamFormat.ServerSentEvents);
        var streamCode = Sources.GenerateEndPoint(streamEndPoint);
        streamCode.Should().Contain("IAsyncEnumerable<global::G.StreamedChatResponseV2> Chat2AsStreamAsync(");
        streamCode.Should().Contain("SseParser");
        streamCode.Should().NotContain("Task<global::G.OneOf<");
    }

    [TestMethod]
    public void FernStreamingMetadata_WithCustomSseTerminator_UsesConfiguredTerminator()
    {
        var settings = DefaultSettings;
        var data = AutoSDK.Generation.Data.Prepare(((@"openapi: 3.0.1
info:
  title: Test
  version: 1.0.0
paths:
  /events:
    post:
      operationId: streamEvents
      x-fern-streaming:
        format: sse
        terminator: ""[COMPLETE]""
      responses:
        '200':
          description: OK
          content:
            text/event-stream:
              schema:
                type: object
                properties:
                  delta:
                    type: string
", settings), GlobalSettings: settings));
        var streamEndPoint = data.Methods.Single();

        streamEndPoint.StreamFormat.Should().Be(StreamFormat.ServerSentEvents);
        var generatedCode = Sources.GenerateEndPoint(streamEndPoint);

        generatedCode.Should().Contain("__content == \"[COMPLETE]\"");
    }

    [TestMethod]
    public void OpenApi32MediaTypeItemSchema_SseResponse_UsesStreamedItemType()
    {
        var settings = DefaultSettings;
        var data = AutoSDK.Generation.Data.Prepare(((@"openapi: 3.2.0
info:
  title: Test
  version: 1.0.0
components:
  schemas:
    StreamChunk:
      type: object
      properties:
        delta:
          type: string
  mediaTypes:
    StreamChunkSse:
      itemSchema:
        $ref: '#/components/schemas/StreamChunk'
paths:
  /events:
    get:
      operationId: streamEvents
      responses:
        '200':
          description: OK
          content:
            text/event-stream:
              $ref: '#/components/mediaTypes/StreamChunkSse'
", settings), GlobalSettings: settings));
        var endPoint = data.Methods.Single();

        endPoint.StreamFormat.Should().Be(StreamFormat.ServerSentEvents);
        endPoint.SuccessResponse.Type.CSharpTypeWithoutNullability.Should().Be("global::G.StreamChunk");

        var generatedCode = Sources.GenerateEndPoint(endPoint);

        generatedCode.Should().Contain("IAsyncEnumerable<global::G.StreamChunk> StreamEventsAsync(");
        generatedCode.Should().Contain("SseParser");
    }

    [TestMethod]
    public void OpenApi32SequentialJson_ArraySchema_UsesArrayItemTypeForStreaming()
    {
        var settings = DefaultSettings;
        var data = AutoSDK.Generation.Data.Prepare(((@"openapi: 3.2.0
info:
  title: Test
  version: 1.0.0
components:
  schemas:
    StreamChunk:
      type: object
      properties:
        delta:
          type: string
paths:
  /records:
    get:
      operationId: streamRecords
      responses:
        '200':
          description: OK
          content:
            application/json-seq:
              schema:
                type: array
                items:
                  $ref: '#/components/schemas/StreamChunk'
", settings), GlobalSettings: settings));
        var endPoint = data.Methods.Single();

        endPoint.StreamFormat.Should().Be(StreamFormat.Ndjson);
        endPoint.SuccessResponse.Type.CSharpTypeWithoutNullability.Should().Be("global::G.StreamChunk");

        var generatedCode = Sources.GenerateEndPoint(endPoint);

        generatedCode.Should().Contain("IAsyncEnumerable<global::G.StreamChunk> StreamRecordsAsync(");
        generatedCode.Should().Contain("if (__character == '\\u001e')");
    }

    [TestMethod]
    public void ErrorResponse_StreamPath_PopulatesResponseBody()
    {
        var endPoint = LoadEndPoint(@"openapi: 3.0.1
info:
  title: Test
  version: 1.0.0
paths:
  /items:
    get:
      operationId: listItems
      responses:
        '200':
          description: OK
          content:
            application/json:
              schema:
                type: array
                items:
                  type: string
        '400':
          description: Bad Request
          content:
            application/json:
              schema:
                type: object
                properties:
                  error:
                    type: string
");

        var generatedCode = Sources.GenerateEndPoint(endPoint);

        // Error handler else (stream) branch should read as string, not stream
        generatedCode.Should().Contain("responseBody: __content_400");
        // The else branch should use ReadAsStringAsync for error responses
        generatedCode.Should().NotContain("__contentStream_400");
    }

    [TestMethod]
    public void SuccessPath_StreamCatch_PopulatesResponseBody()
    {
        var endPoint = LoadEndPoint(@"openapi: 3.0.1
info:
  title: Test
  version: 1.0.0
paths:
  /items:
    get:
      operationId: listItems
      responses:
        '200':
          description: OK
          content:
            application/json:
              schema:
                type: array
                items:
                  type: string
");

        var generatedCode = Sources.GenerateEndPoint(endPoint);

        // The stream catch block should attempt to read response body
        // and populate ResponseBody in ApiException
        generatedCode.Should().Contain("responseBody: __content,");
    }

    [TestMethod]
    public void RawStream_Catch_PopulatesResponseBody()
    {
        var endPoint = LoadEndPoint(@"openapi: 3.0.1
info:
  title: Test
  version: 1.0.0
paths:
  /audio:
    get:
      operationId: getAudio
      x-fern-streaming: true
      responses:
        '200':
          description: OK
          content:
            application/octet-stream:
              schema:
                type: string
                format: binary
");

        var generatedCode = Sources.GenerateEndPoint(endPoint);

        // RawStream catch block should populate ResponseBody
        generatedCode.Should().Contain("responseBody: __content,");
    }

    [TestMethod]
    public void SseStream_Catch_PopulatesResponseBody()
    {
        var settings = DefaultSettings;
        var data = AutoSDK.Generation.Data.Prepare(((@"openapi: 3.0.1
info:
  title: Test
  version: 1.0.0
paths:
  /events:
    get:
      operationId: streamEvents
      responses:
        '200':
          description: OK
          content:
            text/event-stream:
              schema:
                type: object
                properties:
                  data:
                    type: string
", settings), GlobalSettings: settings));
        var endPoint = data.Methods.Single();

        endPoint.StreamFormat.Should().Be(StreamFormat.ServerSentEvents);

        var generatedCode = Sources.GenerateEndPoint(endPoint);

        // SSE catch block should populate ResponseBody
        generatedCode.Should().Contain("responseBody: __content,");
    }

    [TestMethod]
    public void AwsEventStreamResponse_DetectsStreamFormatAndGeneratesFrameReader()
    {
        var settings = DefaultSettings;
        var data = AutoSDK.Generation.Data.Prepare(((@"openapi: 3.0.1
info:
  title: BedrockLike
  version: 1.0.0
paths:
  /v1/invoke-stream:
    post:
      operationId: invokeStream
      responses:
        '200':
          description: OK
          content:
            application/vnd.amazon.eventstream:
              schema:
                type: object
                properties:
                  data:
                    type: string
", settings), GlobalSettings: settings));
        var endPoint = data.Methods.Single();

        endPoint.StreamFormat.Should().Be(StreamFormat.AwsEventStream);

        var generatedCode = Sources.GenerateEndPoint(endPoint);

        // Method body iterates frames via the generated reader and dispatches on
        // exception/error frames before yielding deserialized payloads.
        generatedCode.Should().Contain("AutoSDKAwsEventStreamReader");
        generatedCode.Should().Contain(".ReadAsync(__stream");
        generatedCode.Should().Contain("if (__frame.IsException || __frame.IsError)");
        generatedCode.Should().Contain("throw new global::G.AutoSDKAwsEventStreamException");
        generatedCode.Should().Contain("__frame.PayloadAsString");
    }

    [TestMethod]
    public void AwsEventStreamSupport_GeneratesFrameReaderHelpers()
    {
        var supportSource = Sources.AwsEventStreamSupport(DefaultSettings).Text;

        supportSource.Should().Contain("public sealed class AutoSDKAwsEventStreamFrame");
        supportSource.Should().Contain("public static class AutoSDKAwsEventStreamReader");
        supportSource.Should().Contain("public sealed class AutoSDKAwsEventStreamException");
        supportSource.Should().Contain("ReadAsync(");
        supportSource.Should().Contain("ParseHeaders(");
        // Header type identifiers for the AWS EventStream binary protocol.
        supportSource.Should().Contain("TypeString = 7");
        supportSource.Should().Contain("TypeUuid = 9");
    }

    [TestMethod]
    public void NdjsonStream_Catch_PopulatesResponseBody()
    {
        var settings = DefaultSettings;
        var data = AutoSDK.Generation.Data.Prepare(((@"openapi: 3.0.1
info:
  title: Test
  version: 1.0.0
paths:
  /events:
    get:
      operationId: streamEvents
      responses:
        '200':
          description: OK
          content:
            application/x-ndjson:
              schema:
                type: object
                properties:
                  data:
                    type: string
", settings), GlobalSettings: settings));
        var endPoint = data.Methods.Single();

        endPoint.StreamFormat.Should().Be(StreamFormat.Ndjson);

        var generatedCode = Sources.GenerateEndPoint(endPoint);

        // NDJSON catch block should populate ResponseBody
        generatedCode.Should().Contain("responseBody: __content,");
        // EndOfStream performs a synchronous read; cancellation must reach the pending line read.
        generatedCode.Should().NotContain("__reader.EndOfStream");
        generatedCode.Should().Contain("ReadLineAsync(__effectiveCancellationToken)");
        generatedCode.Should().Contain("__effectiveCancellationToken.ThrowIfCancellationRequested()");
        generatedCode.Should().Contain("if (__content is null)");
    }

    [TestMethod]
    public void BufferedBinaryAndSseResponses_GenerateUniqueStreamMethodNames()
    {
        var settings = DefaultSettings;
        var data = AutoSDK.Generation.Data.Prepare(((@"openapi: 3.0.1
info:
  title: Speech
  version: 1.0.0
paths:
  /audio/speech:
    post:
      operationId: createSpeech
      responses:
        '200':
          description: OK
          content:
            application/octet-stream:
              schema:
                type: string
                format: binary
            text/event-stream:
              schema:
                type: object
                properties:
                  audio:
                    type: string
", settings), GlobalSettings: settings));

        var binaryEndPoint = data.Methods.Single(x => !x.EnumerableStream);
        var sseEndPoint = data.Methods.Single(x => x.EnumerableStream);
        var binaryCode = Sources.GenerateEndPoint(binaryEndPoint);
        var sseCode = Sources.GenerateEndPoint(sseEndPoint);

        binaryCode.Should().Contain("Task<byte[]> CreateSpeechAsync(");
        binaryCode.Should().Contain("Task<global::System.IO.Stream> CreateSpeechAsStreamAsync(");
        sseCode.Should().Contain("IAsyncEnumerable<global::G.CreateSpeechResponse> CreateSpeechAsEventStreamAsync(");
        sseCode.Should().NotContain("CreateSpeechAsStreamAsync(");
    }

    private static EndPoint LoadEndPoint(string yaml)
    {
        var settings = DefaultSettings;
        var data = AutoSDK.Generation.Data.Prepare(((yaml, settings), GlobalSettings: settings));
        var operations = data.Methods;

        return operations.Single();
    }

    private static AutoSDK.Models.Data LoadDataFromResource(string resourceName, Settings settings)
    {
        return AutoSDK.Generation.Data.Prepare(((TestSpecCache.GetText(resourceName), settings), GlobalSettings: settings));
    }
}
