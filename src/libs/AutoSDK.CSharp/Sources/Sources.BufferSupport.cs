using AutoSDK.Extensions;
using AutoSDK.Models;

namespace AutoSDK.Generation;

public static partial class Sources
{
    /// <summary>
    /// Whether any endpoint needs the shared buffer support types: a
    /// base64-in-JSON sink variant or a <c>ReadOnlyMemory&lt;byte&gt;</c>
    /// upload overload.
    /// </summary>
    public static bool ShouldGenerateBufferSupport(EndPoint endPoint)
    {
        return ShouldGenerateBase64SinkMethod(endPoint) ||
               ShouldGenerateReadOnlyMemoryRequestMethod(endPoint);
    }

    public static string GenerateBufferSupport(CSharpSettings settings)
    {
        return $$"""
#nullable enable

namespace {{settings.Namespace}}
{
    /// <summary>
    /// An <see cref="global::System.Net.Http.HttpContent"/> over caller-owned
    /// memory. The bytes are never copied into a new array: serialization
    /// writes the memory itself, the length is known up front, and a fresh
    /// content instance is created for every send attempt, so retries resend
    /// the same memory. The caller must keep the memory valid and unmodified
    /// until the call completes.
    /// </summary>
    {{SharedMemberModifier(settings)}} sealed class AutoSDKReadOnlyMemoryContent : global::System.Net.Http.HttpContent
    {
        private readonly global::System.ReadOnlyMemory<byte> _memory;

        public AutoSDKReadOnlyMemoryContent(global::System.ReadOnlyMemory<byte> memory)
        {
            _memory = memory;
        }

        protected override bool TryComputeLength(out long length)
        {
            length = _memory.Length;
            return true;
        }

        protected override async global::System.Threading.Tasks.Task SerializeToStreamAsync(
            global::System.IO.Stream stream,
            global::System.Net.TransportContext? context)
        {
            await SerializeMemoryToStreamAsync(stream, global::System.Threading.CancellationToken.None).ConfigureAwait(false);
        }

#if NET5_0_OR_GREATER
        protected override async global::System.Threading.Tasks.Task SerializeToStreamAsync(
            global::System.IO.Stream stream,
            global::System.Net.TransportContext? context,
            global::System.Threading.CancellationToken cancellationToken)
        {
            await SerializeMemoryToStreamAsync(stream, cancellationToken).ConfigureAwait(false);
        }

        protected override global::System.Threading.Tasks.Task<global::System.IO.Stream> CreateContentReadStreamAsync(
            global::System.Threading.CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return global::System.Threading.Tasks.Task.FromResult(CreateContentReadStream());
        }
#endif

        private async global::System.Threading.Tasks.Task SerializeMemoryToStreamAsync(
            global::System.IO.Stream stream,
            global::System.Threading.CancellationToken cancellationToken)
        {
#if NETSTANDARD2_1_OR_GREATER || NETCOREAPP3_0_OR_GREATER
            await stream.WriteAsync(_memory, cancellationToken).ConfigureAwait(false);
#else
            if (global::System.Runtime.InteropServices.MemoryMarshal.TryGetArray(_memory, out var segment) &&
                segment.Array is not null)
            {
                await stream.WriteAsync(segment.Array, segment.Offset, segment.Count, cancellationToken).ConfigureAwait(false);
                return;
            }

            // Only an exotic MemoryManager-backed memory on an old target
            // framework reaches this chunked rented-buffer copy.
            var rented = global::System.Buffers.ArrayPool<byte>.Shared.Rent(8192);
            try
            {
                var remaining = _memory;
                while (!remaining.IsEmpty)
                {
                    var count = global::System.Math.Min(rented.Length, remaining.Length);
                    remaining.Span.Slice(0, count).CopyTo(rented);
                    await stream.WriteAsync(rented, 0, count, cancellationToken).ConfigureAwait(false);
                    remaining = remaining.Slice(count);
                }
            }
            finally
            {
                global::System.Buffers.ArrayPool<byte>.Shared.Return(rented);
            }
#endif
        }

#if NETSTANDARD2_1_OR_GREATER || NETCOREAPP3_0_OR_GREATER
        protected override global::System.Threading.Tasks.Task<global::System.IO.Stream> CreateContentReadStreamAsync()
        {
            return global::System.Threading.Tasks.Task.FromResult(CreateContentReadStream());
        }
#endif

        private global::System.IO.Stream CreateContentReadStream()
        {
            if (global::System.Runtime.InteropServices.MemoryMarshal.TryGetArray(_memory, out var segment) &&
                segment.Array is not null)
            {
                return new global::System.IO.MemoryStream(
                    segment.Array,
                    segment.Offset,
                    segment.Count,
                    writable: false,
                    publiclyVisible: false);
            }

            return new global::System.IO.MemoryStream(_memory.ToArray(), writable: false);
        }
    }

    /// <summary>
    /// Incremental JSON scanner that decodes the single base64 payload a
    /// response schema declares directly into a caller-provided
    /// <see cref="global::System.Buffers.IBufferWriter{T}"/>. The response
    /// is never deserialized into a model and neither the whole JSON body,
    /// the base64 string, nor a payload array is materialized: base64
    /// characters are decoded quantum by quantum as they arrive, so memory
    /// use is independent of the payload size. Only property names on the
    /// path to the payload are captured, bounded by the longest declared
    /// path segment.
    /// </summary>
    {{SharedMemberModifier(settings)}} static class AutoSDKBase64JsonScanner
    {
        /// <summary>
        /// Reads <paramref name="stream"/> to the end, writing every payload
        /// found at <paramref name="path"/> (a null segment matches any array
        /// element or map value, so array payloads concatenate in document
        /// order) base64-decoded into <paramref name="destination"/>.
        /// Returns the number of bytes written; a missing or null payload
        /// writes nothing. If reading or decoding fails after some payload
        /// was decoded, the destination may already contain a partial
        /// payload.
        /// </summary>
        public static async global::System.Threading.Tasks.Task<long> WriteToAsync(
            global::System.IO.Stream stream,
            global::System.Buffers.IBufferWriter<byte> destination,
            string?[] path,
            global::System.Threading.CancellationToken cancellationToken)
        {
            var scanner = new Scanner(path);
            var rented = global::System.Buffers.ArrayPool<byte>.Shared.Rent(64 * 1024);
            try
            {
                while (true)
                {
#if NETSTANDARD2_1_OR_GREATER || NETCOREAPP3_0_OR_GREATER
                    var read = await stream.ReadAsync(
                        new global::System.Memory<byte>(rented),
                        cancellationToken).ConfigureAwait(false);
#else
                    var read = await stream.ReadAsync(rented, 0, rented.Length, cancellationToken).ConfigureAwait(false);
#endif
                    if (read == 0)
                    {
                        break;
                    }

                    scanner.Process(new global::System.ReadOnlySpan<byte>(rented, 0, read), destination);
                }
            }
            finally
            {
                global::System.Buffers.ArrayPool<byte>.Shared.Return(rented);
            }

            return scanner.Complete(destination);
        }

        private sealed class Scanner
        {
            private struct Segment
            {
                public string? Name;
                public bool IsArrayElement;
                public bool Overflow;
            }

            private sealed class Frame
            {
                public bool IsObject;
                public bool ExpectingPropertyName;
                public Segment Segment;
                public string? PropertyName;
                public bool PropertyOverflow;
            }

            private readonly string?[] _path;
            private readonly int _propertyNameCap;
            private readonly global::System.Collections.Generic.List<Frame> _frames =
                new global::System.Collections.Generic.List<Frame>();
            private char[] _capture = new char[64];
            private int _captureLength;
            private bool _captureOverflow;
            private bool _inString;
            private bool _stringIsPropertyName;
            private bool _stringIsData;
            private bool _escaped;
            private int _unicodeRemaining;
            private int _unicodeValue;
            private bool _inPrimitive;
            private bool _primitiveIsDataPath;
            private int _primitiveLength;
            private char _primitiveFirst;
            private bool _sawAnyToken;
            private readonly int[] _quantum = new int[4];
            private int _quantumCount;
            private int _quantumPadding;
            private bool _dataFinished;
            private long _bytesWritten;

            public Scanner(string?[] path)
            {
                _path = path;
                var cap = 64;
                for (var i = 0; i < path.Length; i++)
                {
                    if (path[i] != null && path[i]!.Length > cap)
                    {
                        cap = path[i]!.Length;
                    }
                }

                _propertyNameCap = cap;
            }

            public void Process(
                global::System.ReadOnlySpan<byte> chunk,
                global::System.Buffers.IBufferWriter<byte> destination)
            {
                var output = new OutputCursor(destination);
                try
                {
                    for (var i = 0; i < chunk.Length; i++)
                    {
                        ProcessByte(chunk[i], ref output);
                    }
                }
                finally
                {
                    output.Flush();
                }
            }

            public long Complete(global::System.Buffers.IBufferWriter<byte> destination)
            {
                if (_inString || _frames.Count != 0 || !_sawAnyToken)
                {
                    throw new global::System.IO.InvalidDataException(
                        "The response body is not a complete JSON value.");
                }

                EndPrimitive();
                return _bytesWritten;
            }

            private ref struct OutputCursor
            {
                private readonly global::System.Buffers.IBufferWriter<byte> _writer;
                private global::System.Span<byte> _span;
                private int _written;

                public OutputCursor(global::System.Buffers.IBufferWriter<byte> writer)
                {
                    _writer = writer;
                    _span = default;
                    _written = 0;
                }

                public void WriteByte(byte value)
                {
                    if (_written == _span.Length)
                    {
                        Flush();
                        _span = _writer.GetSpan(16 * 1024);
                        if (_span.IsEmpty)
                        {
                            throw new global::System.InvalidOperationException(
                                "The destination IBufferWriter returned an empty span.");
                        }
                    }

                    _span[_written++] = value;
                }

                public void Flush()
                {
                    if (_written > 0)
                    {
                        _writer.Advance(_written);
                        _written = 0;
                    }

                    _span = default;
                }
            }

            private Segment CurrentSegment()
            {
                if (_frames.Count == 0)
                {
                    return new Segment { IsArrayElement = true };
                }

                var frame = _frames[_frames.Count - 1];
                return frame.IsObject
                    ? new Segment { Name = frame.PropertyName, Overflow = frame.PropertyOverflow }
                    : new Segment { IsArrayElement = true };
            }

            private bool MatchesPath(Segment current)
            {
                // The root value itself has an empty path; a value inside
                // containers has one segment per container level.
                var length = _frames.Count;
                if (length != _path.Length)
                {
                    return false;
                }

                for (var i = 0; i < length - 1; i++)
                {
                    if (!SegmentMatches(_path[i], _frames[i + 1].Segment))
                    {
                        return false;
                    }
                }

                return length == 0 || SegmentMatches(_path[length - 1], current);
            }

            private static bool SegmentMatches(string? declared, Segment actual)
            {
                if (declared is null)
                {
                    return true;
                }

                return !actual.IsArrayElement &&
                       !actual.Overflow &&
                       string.Equals(declared, actual.Name, global::System.StringComparison.Ordinal);
            }

            private void ProcessByte(byte value, ref OutputCursor output)
            {
                if (_inString)
                {
                    ProcessStringByte(value, ref output);
                    return;
                }

                switch (value)
                {
                    case (byte)' ':
                    case (byte)'\t':
                    case (byte)'\r':
                    case (byte)'\n':
                        EndPrimitive();
                        return;
                    case (byte)'{':
                    case (byte)'[':
                    {
                        EndPrimitive();
                        _sawAnyToken = true;
                        var segment = CurrentSegment();
                        if (MatchesPath(segment))
                        {
                            throw new global::System.IO.InvalidDataException(
                                "The declared base64 payload is not a JSON string.");
                        }

                        _frames.Add(new Frame
                        {
                            IsObject = value == (byte)'{',
                            ExpectingPropertyName = value == (byte)'{',
                            Segment = segment,
                        });
                        return;
                    }
                    case (byte)'}':
                    case (byte)']':
                    {
                        EndPrimitive();
                        if (_frames.Count == 0 ||
                            _frames[_frames.Count - 1].IsObject != (value == (byte)'}'))
                        {
                            throw new global::System.IO.InvalidDataException(
                                "The response body is not well-formed JSON.");
                        }

                        _frames.RemoveAt(_frames.Count - 1);
                        return;
                    }
                    case (byte)',':
                        EndPrimitive();
                        if (_frames.Count > 0 && _frames[_frames.Count - 1].IsObject)
                        {
                            _frames[_frames.Count - 1].ExpectingPropertyName = true;
                        }

                        return;
                    case (byte)':':
                        EndPrimitive();
                        return;
                    case (byte)'"':
                    {
                        EndPrimitive();
                        _sawAnyToken = true;
                        _inString = true;
                        _escaped = false;
                        _unicodeRemaining = 0;
                        _captureLength = 0;
                        _captureOverflow = false;
                        var frame = _frames.Count > 0 ? _frames[_frames.Count - 1] : null;
                        _stringIsPropertyName = frame != null && frame.IsObject && frame.ExpectingPropertyName;
                        _stringIsData = !_stringIsPropertyName && MatchesPath(CurrentSegment());
                        if (_stringIsData)
                        {
                            _quantumCount = 0;
                            _quantumPadding = 0;
                            _dataFinished = false;
                        }

                        return;
                    }
                    default:
                    {
                        if (!_inPrimitive)
                        {
                            _inPrimitive = true;
                            _sawAnyToken = true;
                            _primitiveLength = 0;
                            _primitiveFirst = (char)value;
                            _primitiveIsDataPath = MatchesPath(CurrentSegment());
                        }

                        _primitiveLength++;
                        return;
                    }
                }
            }

            private void EndPrimitive()
            {
                if (!_inPrimitive)
                {
                    return;
                }

                _inPrimitive = false;
                if (_primitiveIsDataPath &&
                    !(_primitiveLength == 4 && _primitiveFirst == 'n'))
                {
                    throw new global::System.IO.InvalidDataException(
                        "The declared base64 payload is not a JSON string.");
                }
            }

            private void ProcessStringByte(byte value, ref OutputCursor output)
            {
                if (_unicodeRemaining > 0)
                {
                    var digit = HexValue(value);
                    if (digit < 0)
                    {
                        throw new global::System.IO.InvalidDataException(
                            "The response body contains an invalid unicode escape.");
                    }

                    _unicodeValue = (_unicodeValue << 4) | digit;
                    if (--_unicodeRemaining == 0)
                    {
                        EmitStringChar((char)_unicodeValue, ref output);
                    }

                    return;
                }

                if (_escaped)
                {
                    _escaped = false;
                    switch (value)
                    {
                        case (byte)'"': EmitStringChar('"', ref output); return;
                        case (byte)'\\': EmitStringChar('\\', ref output); return;
                        case (byte)'/': EmitStringChar('/', ref output); return;
                        case (byte)'b': EmitStringChar('\b', ref output); return;
                        case (byte)'f': EmitStringChar('\f', ref output); return;
                        case (byte)'n': EmitStringChar('\n', ref output); return;
                        case (byte)'r': EmitStringChar('\r', ref output); return;
                        case (byte)'t': EmitStringChar('\t', ref output); return;
                        case (byte)'u':
                            _unicodeRemaining = 4;
                            _unicodeValue = 0;
                            return;
                        default:
                            throw new global::System.IO.InvalidDataException(
                                "The response body contains an invalid string escape.");
                    }
                }

                if (value == (byte)'\\')
                {
                    _escaped = true;
                    return;
                }

                if (value == (byte)'"')
                {
                    if (_utf8Remaining != 0)
                    {
                        throw new global::System.IO.InvalidDataException(
                            "The response body contains invalid UTF-8 in a property name.");
                    }

                    _inString = false;
                    if (_stringIsPropertyName)
                    {
                        var frame = _frames[_frames.Count - 1];
                        frame.PropertyName = _captureOverflow
                            ? null
                            : new string(_capture, 0, _captureLength);
                        frame.PropertyOverflow = _captureOverflow;
                        frame.ExpectingPropertyName = false;
                    }
                    else if (_stringIsData)
                    {
                        FinishDataString(ref output);
                    }

                    _stringIsPropertyName = false;
                    _stringIsData = false;
                    return;
                }

                if (value < 0x20)
                {
                    throw new global::System.IO.InvalidDataException(
                        "The response body contains a control character in a string.");
                }

                if (_stringIsData)
                {
                    if (value >= 0x80)
                    {
                        throw new global::System.IO.InvalidDataException(
                            "The declared base64 payload contains a non-ASCII character.");
                    }

                    FeedBase64((char)value, ref output);
                }
                else if (_stringIsPropertyName)
                {
                    // Property names are compared as UTF-8 bytes decoded
                    // incrementally only when non-ASCII; ASCII names, the
                    // overwhelmingly common case, capture directly. A
                    // non-ASCII byte cannot match an ASCII declared segment
                    // and is captured as a placeholder that only an exact
                    // unicode-escaped name could equal, so mark overflow
                    // unless the declared segments are non-ASCII-free.
                    if (value < 0x80)
                    {
                        Capture((char)value);
                    }
                    else
                    {
                        CaptureNonAsciiByte(value);
                    }
                }
            }

            private int _utf8Remaining;
            private int _utf8Value;
            private int _utf8Minimum;

            private void CaptureNonAsciiByte(byte value)
            {
                if (_utf8Remaining == 0)
                {
                    if (value >= 0xF0)
                    {
                        _utf8Remaining = 3;
                        _utf8Value = value & 0x07;
                        _utf8Minimum = 0x10000;
                    }
                    else if (value >= 0xE0)
                    {
                        _utf8Remaining = 2;
                        _utf8Value = value & 0x0F;
                        _utf8Minimum = 0x800;
                    }
                    else if (value >= 0xC0)
                    {
                        _utf8Remaining = 1;
                        _utf8Value = value & 0x1F;
                        _utf8Minimum = 0x80;
                    }
                    else
                    {
                        throw new global::System.IO.InvalidDataException(
                            "The response body contains invalid UTF-8 in a property name.");
                    }

                    return;
                }

                if ((value & 0xC0) != 0x80)
                {
                    throw new global::System.IO.InvalidDataException(
                        "The response body contains invalid UTF-8 in a property name.");
                }

                _utf8Value = (_utf8Value << 6) | (value & 0x3F);
                if (--_utf8Remaining != 0)
                {
                    return;
                }

                if (_utf8Value < _utf8Minimum || _utf8Value > 0x10FFFF)
                {
                    throw new global::System.IO.InvalidDataException(
                        "The response body contains invalid UTF-8 in a property name.");
                }

                if (_utf8Value <= 0xFFFF)
                {
                    Capture((char)_utf8Value);
                }
                else
                {
                    var scalar = _utf8Value - 0x10000;
                    Capture((char)(0xD800 + (scalar >> 10)));
                    Capture((char)(0xDC00 + (scalar & 0x3FF)));
                }
            }

            private void EmitStringChar(char value, ref OutputCursor output)
            {
                if (_stringIsData)
                {
                    FeedBase64(value, ref output);
                }
                else if (_stringIsPropertyName)
                {
                    Capture(value);
                }
            }

            private void Capture(char value)
            {
                if (_captureLength >= _propertyNameCap)
                {
                    _captureOverflow = true;
                    return;
                }

                if (_captureLength == _capture.Length)
                {
                    var grown = new char[_capture.Length * 2];
                    global::System.Array.Copy(_capture, grown, _capture.Length);
                    _capture = grown;
                }

                _capture[_captureLength++] = value;
            }

            private static int HexValue(byte value)
            {
                if (value >= (byte)'0' && value <= (byte)'9')
                {
                    return value - (byte)'0';
                }

                if (value >= (byte)'a' && value <= (byte)'f')
                {
                    return value - (byte)'a' + 10;
                }

                if (value >= (byte)'A' && value <= (byte)'F')
                {
                    return value - (byte)'A' + 10;
                }

                return -1;
            }

            private void FeedBase64(char value, ref OutputCursor output)
            {
                if (value == ' ' || value == '\t' || value == '\r' || value == '\n')
                {
                    return;
                }

                if (_dataFinished)
                {
                    throw InvalidBase64();
                }

                if (value == '=')
                {
                    _quantumPadding++;
                    if (_quantumCount + _quantumPadding > 4 || _quantumCount < 2)
                    {
                        throw InvalidBase64();
                    }

                    if (_quantumCount + _quantumPadding == 4)
                    {
                        DecodeQuantum(ref output);
                    }

                    return;
                }

                if (_quantumPadding > 0)
                {
                    throw InvalidBase64();
                }

                int sextet;
                if (value >= 'A' && value <= 'Z')
                {
                    sextet = value - 'A';
                }
                else if (value >= 'a' && value <= 'z')
                {
                    sextet = value - 'a' + 26;
                }
                else if (value >= '0' && value <= '9')
                {
                    sextet = value - '0' + 52;
                }
                else if (value == '+' || value == '-')
                {
                    sextet = 62;
                }
                else if (value == '/' || value == '_')
                {
                    sextet = 63;
                }
                else
                {
                    sextet = -1;
                }
                if (sextet < 0)
                {
                    throw InvalidBase64();
                }

                _quantum[_quantumCount++] = sextet;
                if (_quantumCount == 4)
                {
                    DecodeQuantum(ref output);
                }
            }

            private void DecodeQuantum(ref OutputCursor output)
            {
                var bytes = 3 - _quantumPadding;
                if (_quantumPadding > 0)
                {
                    _dataFinished = true;
                }
                WriteDecoded(ref output, (_quantum[0] << 2) | (_quantum[1] >> 4));
                if (bytes > 1)
                {
                    WriteDecoded(ref output, ((_quantum[1] & 0xF) << 4) | (_quantum[2] >> 2));
                }

                if (bytes > 2)
                {
                    WriteDecoded(ref output, ((_quantum[2] & 0x3) << 6) | _quantum[3]);
                }

                _quantumCount = 0;
                _quantumPadding = 0;
            }

            private void FinishDataString(ref OutputCursor output)
            {
                if (_quantumPadding > 0)
                {
                    // A padded quantum decodes as soon as it completes, so
                    // padding left over here never formed a whole quantum.
                    throw InvalidBase64();
                }

                if (_quantumCount == 1)
                {
                    throw InvalidBase64();
                }

                if (_quantumCount >= 2)
                {
                    WriteDecoded(ref output, (_quantum[0] << 2) | (_quantum[1] >> 4));
                    if (_quantumCount == 3)
                    {
                        WriteDecoded(ref output, ((_quantum[1] & 0xF) << 4) | (_quantum[2] >> 2));
                    }
                }

                _quantumCount = 0;
            }

            private void WriteDecoded(ref OutputCursor output, int value)
            {
                output.WriteByte((byte)value);
                _bytesWritten++;
            }

            private static global::System.IO.InvalidDataException InvalidBase64()
            {
                return new global::System.IO.InvalidDataException(
                    "The declared base64 payload is not valid base64.");
            }
        }
    }
}
""".RemoveBlankLinesWhereOnlyWhitespaces();
    }
}
