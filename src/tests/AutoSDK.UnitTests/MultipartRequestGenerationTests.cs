using AutoSDK.Generation;
using AutoSDK.Models;

namespace AutoSDK.UnitTests;

[TestClass]
public class MultipartRequestGenerationTests
{
    private static Settings DefaultSettings => Settings.Default with
    {
        TargetFramework = "net8.0",
        Namespace = "G",
        ClassName = "Api",
        GenerateMethods = true,
        GenerateModels = true,
        GenerateSdk = true,
        GenerateJsonSerializerContextTypes = true,
    };

    [TestMethod]
    public void MultipartFormData_GeneratesHttpCompatiblePrimitiveAndFileParts()
    {
        const string yaml = """
openapi: 3.0.3
info:
  title: Multipart
  version: 1.0.0
paths:
  /v1/speech-to-text:
    post:
      operationId: createSpeechToText
      requestBody:
        required: true
        content:
          multipart/form-data:
            schema:
              type: object
              required:
                - model_id
                - file
              properties:
                model_id:
                  type: string
                file:
                  type: string
                  format: binary
                diarize:
                  type: boolean
                num_speakers:
                  type: integer
                temperature:
                  type: number
      responses:
        '200':
          description: ok
          content:
            application/json:
              schema:
                type: object
                properties:
                  text:
                    type: string
""";

        var data = AutoSDK.Generation.Data.Prepare(((yaml, DefaultSettings), GlobalSettings: DefaultSettings));
        var method = data.Methods.Single(x => x.NotAsyncMethodName == "CreateSpeechToText");
        var methodCode = Sources.GenerateEndPoint(method);

        methodCode.Should().Contain("(global::System.Convert.ToString(request.Diarize, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()");
        methodCode.Should().Contain("global::System.Convert.ToString(request.NumSpeakers, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty");
        methodCode.Should().Contain("global::System.Convert.ToString(request.Temperature, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty");
        methodCode.Should().Contain("\".m4a\" => \"audio/mp4\"");
        methodCode.Should().Contain("\"application/octet-stream\"");
        methodCode.Should().Contain("byte[] file,");
        methodCode.Should().Contain("global::System.IO.Stream file,");
        methodCode.Should().Contain("file = file ?? throw new global::System.ArgumentNullException(nameof(file));");
        methodCode.Should().Contain("File = global::System.Array.Empty<byte>(),");
        methodCode.Should().Contain("Filename = filename,");
        methodCode.Should().Contain("var __contentFile = new global::System.Net.Http.StreamContent(file);");
        methodCode.Should().Contain("supportsRetry: false");
        methodCode.Should().NotContain(".Value.ToString(global::System.Globalization.CultureInfo.InvariantCulture)");
        methodCode.Should().NotContain("$\"{request.Diarize}");
        methodCode.Should().NotContain("$\"{request.NumSpeakers}");
        methodCode.Should().NotContain("$\"{request.Temperature}");
    }

    [TestMethod]
    public void MultipartFormData_RequestPartDoesNotShadowStreamRequestWrapper()
    {
        const string yaml = """
openapi: 3.0.3
info:
  title: Audio Decisions
  version: 1.0.0
paths:
  /decisions:
    post:
      operationId: createDecision
      requestBody:
        required: true
        content:
          multipart/form-data:
            schema:
              type: object
              required: [request, file]
              properties:
                request:
                  type: object
                  properties:
                    instructions:
                      type: string
                file:
                  type: string
                  format: binary
      responses:
        '204':
          description: ok
""";

        var data = AutoSDK.Generation.Data.Prepare(((yaml, DefaultSettings), GlobalSettings: DefaultSettings));
        var method = data.Methods.Single(x => x.NotAsyncMethodName == "CreateDecision");
        var methodCode = Sources.GenerateEndPoint(method);

        methodCode.Should().Contain("requestPart,");
        methodCode.Should().Contain("Request = requestPart,");
        methodCode.Should().Contain("__contentRequest.Headers.ContentType = new global::System.Net.Http.Headers.MediaTypeHeaderValue(\"application/json\")");
        methodCode.Should().Contain("global::System.IO.Stream file,");
        methodCode.Should().Contain("request.Request");
        methodCode.Should().Contain("name: \"\\\"request\\\"\"");
    }

    [TestMethod]
    public void MultipartFormData_GeneratesStreamOverloadForRepeatedFileParts()
    {
        const string yaml = """
openapi: 3.0.3
info:
  title: Multipart
  version: 1.0.0
paths:
  /v1/voices:
    post:
      operationId: createVoice
      requestBody:
        required: true
        content:
          multipart/form-data:
            schema:
              type: object
              required:
                - files
              properties:
                files:
                  type: array
                  items:
                    type: string
                    format: binary
                name:
                  type: string
      responses:
        '204':
          description: ok
""";

        var data = AutoSDK.Generation.Data.Prepare(((yaml, DefaultSettings), GlobalSettings: DefaultSettings));
        var method = data.Methods.Single(x => x.NotAsyncMethodName == "CreateVoice");
        var methodCode = Sources.GenerateEndPoint(method);

        methodCode.Should().Contain("global::System.Collections.Generic.IReadOnlyList<global::System.IO.Stream> files,");
        methodCode.Should().Contain("global::System.Collections.Generic.IReadOnlyList<string>? filesFileNames = default,");
        methodCode.Should().Contain("Files = new global::System.Collections.Generic.List<byte[]>(),");
        methodCode.Should().Contain("for (var __iFiles = 0; __iFiles < files.Count; __iFiles++)");
        methodCode.Should().Contain("var __contentFiles = new global::System.Net.Http.StreamContent(files[__iFiles]);");
        methodCode.Should().Contain("filesFileNames != null &&");
        methodCode.Should().Contain(": $\"file{__iFiles}.bin\";");
        methodCode.Should().Contain("supportsRetry: false");
    }

    [TestMethod]
    public void MultipartFormData_StreamVariantPinsHiddenStreamDiscriminator()
    {
        const string yaml = """
openapi: 3.0.3
info:
  title: Multipart
  version: 1.0.0
paths:
  /audio/transcriptions:
    post:
      operationId: createTranscription
      requestBody:
        required: true
        content:
          multipart/form-data:
            schema:
              type: object
              required:
                - file
                - model
              properties:
                file:
                  type: string
                  format: binary
                model:
                  type: string
                stream:
                  type: boolean
      responses:
        '200':
          description: ok
          content:
            application/json:
              schema:
                type: object
                properties:
                  text:
                    type: string
            text/event-stream:
              schema:
                type: object
                properties:
                  delta:
                    type: string
""";

        var data = AutoSDK.Generation.Data.Prepare(((yaml, DefaultSettings), GlobalSettings: DefaultSettings));
        var method = data.Methods.Single(x => x.ForcedRequestStreamValue == true);
        var methodCode = Sources.GenerateEndPoint(method);

        methodCode.Should().Contain("global::System.IO.Stream file,");
        methodCode.Should().Contain("Stream = true,");
        methodCode.Should().Contain("var __contentFile = new global::System.Net.Http.StreamContent(file);");
        methodCode.Should().NotContain("Stream = stream,");
        methodCode.Should().NotContain("bool? stream = default");
    }

    [TestMethod]
    public void MultipartFormData_OptionalFile_SkipsStreamOverloadToAvoidAmbiguity()
    {
        // ElevenLabs-style shape: file is optional, with an alternative `sourceUrl` field.
        // Without #312's fix, two convenience overloads differ only by the optional
        // file parameter type (byte[]? vs Stream?), and callers passing only sourceUrl
        // hit CS0121.
        const string yaml = """
                            openapi: 3.0.3
                            info:
                              title: OptionalFile
                              version: 1.0.0
                            paths:
                              /v1/speech-to-text:
                                post:
                                  operationId: convert
                                  requestBody:
                                    required: true
                                    content:
                                      multipart/form-data:
                                        schema:
                                          type: object
                                          required: [model_id]
                                          properties:
                                            model_id:
                                              type: string
                                            file:
                                              type: string
                                              format: binary
                                            source_url:
                                              type: string
                                  responses:
                                    '200':
                                      description: ok
                            """;

        var data = AutoSDK.Generation.Data.Prepare(((yaml, DefaultSettings), GlobalSettings: DefaultSettings));
        var method = data.Methods.Single(m => m.NotAsyncMethodName == "Convert");
        var methodCode = Sources.GenerateEndPoint(method);

        // byte[] convenience overload still emitted.
        methodCode.Should().Contain("byte[]? file = default");

        // Stream overload suppressed — callers passing only sourceUrl resolve unambiguously
        // to the byte[] overload.
        methodCode.Should().NotContain("global::System.IO.Stream? file = default");
        methodCode.Should().NotContain("global::System.IO.Stream file =");
    }

    [TestMethod]
    public void BinaryUnionWithJsonFirst_SelectsMultipartAndExpandsEverySupportedShape()
    {
        const string yaml = """
openapi: 3.0.3
info:
  title: Multipart selection
  version: 1.0.0
paths:
  /models/{model_id}:
    post:
      operationId: createModel
      parameters:
        - name: model_id
          in: path
          required: true
          schema:
            type: string
        - name: X-API-Key
          in: header
          required: true
          schema:
            type: string
      requestBody:
        required: true
        content:
          application/json:
            schema:
              $ref: '#/components/schemas/UploadRequest'
          application/x-www-form-urlencoded:
            schema:
              $ref: '#/components/schemas/UploadRequest'
          multipart/form-data:
            encoding:
              voices:
                contentType: audio/wav
            schema:
              $ref: '#/components/schemas/UploadRequest'
          application/msgpack:
            schema:
              $ref: '#/components/schemas/UploadRequest'
      responses:
        '204':
          description: ok
components:
  schemas:
    UploadRequest:
      type: object
      required: [voices]
      properties:
        voices:
          anyOf:
            - type: array
              items:
                type: string
                format: binary
            - type: string
              format: binary
        texts:
          anyOf:
            - type: array
              items:
                type: string
            - type: string
        tags:
          type: array
          items:
            type: string
""";

        var data = AutoSDK.Generation.Data.Prepare(((yaml, DefaultSettings), GlobalSettings: DefaultSettings));
        var method = data.Methods.Single(x => x.NotAsyncMethodName == "CreateModel");
        var methodCode = Sources.GenerateEndPoint(method);

        method.RequestMediaType.Should().Be("multipart/form-data");
        methodCode.Should().Contain("new global::System.Net.Http.MultipartFormDataContent()");
        methodCode.Should().Contain("request.Voices.TryPickValue1(out var __valueVoices1)");
        methodCode.Should().Contain("request.Voices.TryPickValue2(out var __valueVoices2)");
        methodCode.Should().Contain("for (var __iVoices1 = 0; __iVoices1 < (__valueVoices1!).Count; __iVoices1++)");
        methodCode.Should().Contain("new global::System.Net.Http.ByteArrayContent((__valueVoices1!)[__iVoices1]");
        methodCode.Should().Contain("new global::System.Net.Http.ByteArrayContent(__valueVoices2");
        methodCode.Should().Contain("new global::System.Net.Http.Headers.MediaTypeHeaderValue(\"audio/wav\")");
        methodCode.Should().Contain("for (var __iTexts1 = 0; __iTexts1 < (__valueTexts1!).Count; __iTexts1++)");
        methodCode.Should().Contain("name: \"\\\"voices\\\"\"");
        methodCode.Should().NotContain("request.Voices.ToString()");
        methodCode.Should().NotContain("name: \"\\\"model_id\\\"\"");
        methodCode.Should().NotContain("name: \"\\\"X-API-Key\\\"\"");
    }

    [TestMethod]
    public void DistinctNonBinaryJsonSchema_RemainsPrimaryOverMultipartUploadAlternative()
    {
        const string yaml = """
openapi: 3.0.3
info:
  title: Multipart selection counterexample
  version: 1.0.0
paths:
  /imports:
    post:
      operationId: createImport
      requestBody:
        required: true
        content:
          application/json:
            schema:
              type: object
              required: [source_url]
              properties:
                source_url:
                  type: string
                  format: uri
          multipart/form-data:
            schema:
              type: object
              required: [file]
              properties:
                file:
                  type: string
                  format: binary
      responses:
        '204':
          description: ok
""";

        var data = AutoSDK.Generation.Data.Prepare(((yaml, DefaultSettings), GlobalSettings: DefaultSettings));
        var method = data.Methods.Single(x => x.NotAsyncMethodName == "CreateImport");
        var methodCode = Sources.GenerateEndPoint(method);

        method.RequestMediaType.Should().Be("application/json");
        method.RequestType.Properties.Should().Contain("source_url");
        methodCode.Should().Contain("mediaType: \"application/json\"");
        methodCode.Should().NotContain("new global::System.Net.Http.MultipartFormDataContent()");
    }

    [TestMethod]
    public void OptionalMultipartArrays_AreNullForgivenInsideGuardedSerialization()
    {
        const string yaml = """
openapi: 3.0.3
info:
  title: Optional multipart arrays
  version: 1.0.0
paths:
  /jobs:
    post:
      operationId: createJob
      requestBody:
        required: true
        content:
          multipart/form-data:
            schema:
              type: object
              properties:
                upload_file_order:
                  type: array
                  writeOnly: true
                  items:
                    type: string
                job_file_mapping:
                  type: array
                  writeOnly: true
                  items:
                    type: array
                    items:
                      type: string
      responses:
        '204':
          description: ok
""";

        var data = AutoSDK.Generation.Data.Prepare(((yaml, DefaultSettings), GlobalSettings: DefaultSettings));
        var method = data.Methods.Single(x => x.NotAsyncMethodName == "CreateJob");
        var methodCode = Sources.GenerateEndPoint(method);

        methodCode.Should().Contain("if (request.UploadFileOrder != default)");
        methodCode.Should().Contain("Enumerable.Select(request.UploadFileOrder!, x =>");
        methodCode.Should().Contain("if (request.JobFileMapping != default)");
        methodCode.Should().Contain("Enumerable.Select(request.JobFileMapping!, x =>");
        method.Parameters.Single(x => x.Name == "UploadFileOrder").IsRequired.Should().BeFalse();
        method.Parameters.Single(x => x.Name == "JobFileMapping").IsRequired.Should().BeFalse();
    }

    [TestMethod]
    public void FreeFormJsonParts_AreSerializedAsJsonNotToString()
    {
        const string yaml = """
openapi: 3.0.3
info:
  title: Free-form JSON parts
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
                  additionalProperties: true
                labels:
                  type: object
                  additionalProperties:
                    type: string
                note:
                  type: string
                file:
                  type: string
                  format: binary
            encoding:
              metadata:
                contentType: application/json
              labels:
                contentType: application/vnd.labels+json; charset=utf-8
              note:
                contentType: text/plain
      responses:
        '204':
          description: ok
""";

        var data = AutoSDK.Generation.Data.Prepare(((yaml, DefaultSettings), GlobalSettings: DefaultSettings));
        var method = data.Methods.Single(x => x.NotAsyncMethodName == "UploadFile");
        var methodCode = Sources.GenerateEndPoint(method);

        methodCode.Should().Contain("var __contentMetadata = new global::System.Net.Http.StringContent(global::System.Text.Json.JsonSerializer.Serialize((request.Metadata!)");
        methodCode.Should().Contain("var __contentLabels = new global::System.Net.Http.StringContent(global::System.Text.Json.JsonSerializer.Serialize((request.Labels!)");
        methodCode.Should().NotContain("(request.Metadata!).ToString()");
        methodCode.Should().NotContain("(request.Labels!).ToString()");
        methodCode.Should().Contain("var __contentNote = new global::System.Net.Http.StringContent(request.Note ?? string.Empty);");
    }

    [TestMethod]
    public void ObjectPartsWithoutEncoding_DefaultToJson()
    {
        const string yaml = """
openapi: 3.0.3
info:
  title: Object parts without encoding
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
                  additionalProperties: true
                labels:
                  type: object
                  additionalProperties:
                    type: string
                note:
                  type: string
                count:
                  type: integer
                file:
                  type: string
                  format: binary
      responses:
        '204':
          description: ok
""";

        var data = AutoSDK.Generation.Data.Prepare(((yaml, DefaultSettings), GlobalSettings: DefaultSettings));
        var method = data.Methods.Single(x => x.NotAsyncMethodName == "UploadFile");
        var methodCode = Sources.GenerateEndPoint(method);

        method.Parameters.Single(x => x.Id == "metadata").ContentType.Should().Be("application/json");
        method.Parameters.Single(x => x.Id == "labels").ContentType.Should().Be("application/json");
        method.Parameters.Single(x => x.Id == "note").ContentType.Should().BeNull();
        method.Parameters.Single(x => x.Id == "count").ContentType.Should().BeNull();
        methodCode.Should().Contain("__contentMetadata.Headers.ContentType = new global::System.Net.Http.Headers.MediaTypeHeaderValue(\"application/json\")");
        methodCode.Should().Contain("global::System.Text.Json.JsonSerializer.Serialize((request.Metadata!)");
        methodCode.Should().NotContain("(request.Metadata!).ToString()");
        methodCode.Should().NotContain("(request.Labels!).ToString()");
    }
}
