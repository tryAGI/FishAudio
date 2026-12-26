#nullable enable
#pragma warning disable MEAI001

using System.Buffers;
using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.AI;

namespace FishAudio.IntegrationTests;

public partial class Tests
{
    [TestMethod]
    public async Task GetAudioToAsync_BufferWriter_WritesChunkedAudioByteExact()
    {
        var audio = CreatePattern(70_001);
        var handler = new StaticResponseHandler(
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StreamContent(new ChunkedReadStream(audio, chunkSize: 7))
                {
                    Headers =
                    {
                        ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("audio/pcm"),
                    },
                },
                Headers =
                {
                    { "request-id", "fish-request-id" },
                },
            });
        using var client = new FishAudioClient(
            "test-api-key",
            new HttpClient(handler)
            {
                BaseAddress = new Uri(FishAudioClient.DefaultBaseUrl),
            });
        var destination = new TrackingBufferWriter(audio.Length);

        var written = await client.GetAudioToAsync(
            "Hello from Fish Audio.",
            destination,
            new TextToSpeechOptions
            {
                ModelId = "s2.1-pro-free",
                VoiceId = "voice-model-id",
                AudioFormat = "pcm",
            });

        written.Should().Be(audio.Length);
        destination.WrittenCount.Should().Be(audio.Length);
        destination.WrittenMemory.ToArray().Should().Equal(audio);
        // The sink must ask the destination for memory and advance it per chunk,
        // never materializing the whole response first.
        destination.GetMemoryCount.Should().BeGreaterThan(1);
        destination.AdvanceCount.Should().Be(destination.GetMemoryCount - 1);

        handler.LastRequest.Should().NotBeNull();
        handler.LastRequest!.RequestUri!.AbsolutePath.Should().Be("/v1/tts");
        handler.LastRequest.Headers.Authorization!.Scheme.Should().Be("Bearer");
        handler.LastRequest.Headers.Authorization.Parameter.Should().Be("test-api-key");
        handler.LastRequest.Headers.GetValues("model").Single().Should().Be("s2.1-pro-free");

        using var document = JsonDocument.Parse(handler.LastRequestBody!);
        document.RootElement.GetProperty("text").GetString().Should().Be("Hello from Fish Audio.");
        document.RootElement.GetProperty("reference_id").GetString().Should().Be("voice-model-id");
        document.RootElement.GetProperty("format").GetString().Should().Be("pcm");
    }

    [TestMethod]
    public async Task GetAudioToAsync_Stream_WritesChunkedAudioByteExact()
    {
        var audio = CreatePattern(40_003);
        var handler = new StaticResponseHandler(
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StreamContent(new ChunkedReadStream(audio, chunkSize: 1024)),
            });
        using var client = new FishAudioClient("test-api-key", new HttpClient(handler));
        using var destination = new MemoryStream();

        var written = await client.GetAudioToAsync(
            "Streaming to a stream.",
            destination,
            new TextToSpeechOptions { AudioFormat = "mp3" });

        written.Should().Be(audio.Length);
        destination.ToArray().Should().Equal(audio);
        handler.LastRequest!.RequestUri!.AbsolutePath.Should().Be("/v1/tts");
    }

    [TestMethod]
    public async Task GetAudioToAsync_RequestOverload_SendsRequestAsIs()
    {
        var audio = CreatePattern(1234);
        var handler = new StaticResponseHandler(
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StreamContent(new ChunkedReadStream(audio, chunkSize: 64)),
            });
        using var client = new FishAudioClient("test-api-key", new HttpClient(handler));
        var destination = new ArrayBufferWriter<byte>();

        var written = await client.GetAudioToAsync(
            new TTSRequest
            {
                Text = "Raw request text.",
                Format = TTSRequestFormat.Pcm,
                SampleRate = 24000,
            },
            destination,
            modelId: "s2-pro");

        written.Should().Be(audio.Length);
        destination.WrittenMemory.ToArray().Should().Equal(audio);
        handler.LastRequest!.Headers.GetValues("model").Single().Should().Be("s2-pro");

        using var document = JsonDocument.Parse(handler.LastRequestBody!);
        document.RootElement.GetProperty("text").GetString().Should().Be("Raw request text.");
        document.RootElement.GetProperty("format").GetString().Should().Be("pcm");
        document.RootElement.GetProperty("sample_rate").GetInt32().Should().Be(24000);
    }

    [TestMethod]
    public async Task GetAudioToAsync_Error_ThrowsAndWritesNothing()
    {
        var handler = new StaticResponseHandler(
            new HttpResponseMessage(HttpStatusCode.Unauthorized)
            {
                Content = new StringContent(
                    "{\"message\":\"invalid api key\"}",
                    Encoding.UTF8,
                    "application/json"),
            });
        using var client = new FishAudioClient("test-api-key", new HttpClient(handler));
        var destination = new ArrayBufferWriter<byte>();

        var act = async () => await client.GetAudioToAsync("Hello.", destination);

        var exception = (await act.Should().ThrowAsync<ApiException>()).Which;
        exception.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        exception.ResponseBody.Should().Contain("invalid api key");
        destination.WrittenCount.Should().Be(0);
    }

    [TestMethod]
    public async Task GetAudioToAsync_StreamError_ThrowsAndWritesNothing()
    {
        var handler = new StaticResponseHandler(
            new HttpResponseMessage(HttpStatusCode.InternalServerError)
            {
                Content = new StringContent("boom", Encoding.UTF8, "text/plain"),
            });
        using var client = new FishAudioClient("test-api-key", new HttpClient(handler));
        using var destination = new MemoryStream();

        var act = async () => await client.GetAudioToAsync("Hello.", destination);

        var exception = (await act.Should().ThrowAsync<ApiException>()).Which;
        exception.StatusCode.Should().Be(HttpStatusCode.InternalServerError);
        destination.Length.Should().Be(0);
    }

    [TestMethod]
    public async Task GetAudioToAsync_ValidatesArguments()
    {
        using var client = new FishAudioClient("test-api-key");

        var emptyText = async () => await client.GetAudioToAsync(" ", new ArrayBufferWriter<byte>());
        await emptyText.Should().ThrowAsync<ArgumentException>();

        var nullDestination = async () =>
            await client.GetAudioToAsync("Hello.", (IBufferWriter<byte>)null!);
        await nullDestination.Should().ThrowAsync<ArgumentNullException>();

        var emptyRequest = async () =>
            await client.GetAudioToAsync(new TTSRequest { Text = string.Empty }, new ArrayBufferWriter<byte>());
        await emptyRequest.Should().ThrowAsync<ArgumentException>();
    }


    [TestMethod]
    public async Task GetAudioToAsync_Callback_ReportsChunksInOrderByteExact()
    {
        var audio = CreatePattern(70_001);
        var handler = new StaticResponseHandler(
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StreamContent(new ChunkedReadStream(audio, chunkSize: 7)),
            });
        using var client = new FishAudioClient(
            "test-api-key",
            new HttpClient(handler)
            {
                BaseAddress = new Uri(FishAudioClient.DefaultBaseUrl),
            });
        var destination = new TrackingBufferWriter(audio.Length);
        var chunks = new List<(long Total, int Chunk)>();
        var inCallback = false;

        var written = await client.GetAudioToAsync(
            "Hello from Fish Audio.",
            destination,
            async (totalBytesWritten, chunkBytes, cancellationToken) =>
            {
                // Invocations are sequential and awaited: no second callback
                // may start while this one runs, and no bytes beyond the
                // reported total may have been advanced yet.
                inCallback.Should().BeFalse();
                inCallback = true;
                try
                {
                    chunkBytes.Should().BePositive();
                    destination.WrittenCount.Should().Be((int)totalBytesWritten);
                    var previousTotal = chunks.Count == 0 ? 0 : chunks[^1].Total;
                    (totalBytesWritten - previousTotal).Should().Be(chunkBytes);
                    // The new bytes are readable incrementally from the
                    // destination-owned range, without a copy by the SDK.
                    destination.WrittenMemory
                        .Slice((int)previousTotal, chunkBytes)
                        .ToArray()
                        .Should().Equal(audio.AsSpan((int)previousTotal, chunkBytes).ToArray());
                    chunks.Add((totalBytesWritten, chunkBytes));
                    await Task.Yield();
                    cancellationToken.ThrowIfCancellationRequested();
                }
                finally
                {
                    inCallback = false;
                }
            },
            new TextToSpeechOptions
            {
                ModelId = "s2.1-pro-free",
                AudioFormat = "pcm",
            });

        written.Should().Be(audio.Length);
        chunks.Count.Should().BeGreaterThan(1);
        chunks[^1].Total.Should().Be(audio.Length);
        chunks.Sum(static chunk => (long)chunk.Chunk).Should().Be(audio.Length);
        destination.WrittenMemory.ToArray().Should().Equal(audio);
        handler.LastRequest!.RequestUri!.AbsolutePath.Should().Be("/v1/tts");
    }

    [TestMethod]
    public async Task GetAudioToAsync_RequestCallback_ReportsChunksByteExact()
    {
        var audio = CreatePattern(1234);
        var handler = new StaticResponseHandler(
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StreamContent(new ChunkedReadStream(audio, chunkSize: 64)),
            });
        using var client = new FishAudioClient("test-api-key", new HttpClient(handler));
        var destination = new ArrayBufferWriter<byte>();
        var totals = new List<long>();

        var written = await client.GetAudioToAsync(
            new TTSRequest
            {
                Text = "Raw request text.",
                Format = TTSRequestFormat.Pcm,
                SampleRate = 24000,
            },
            destination,
            (totalBytesWritten, chunkBytes, _) =>
            {
                destination.WrittenCount.Should().Be((int)totalBytesWritten);
                chunkBytes.Should().BePositive();
                totals.Add(totalBytesWritten);
                return ValueTask.CompletedTask;
            },
            modelId: "s2-pro");

        written.Should().Be(audio.Length);
        totals.Count.Should().BeGreaterThan(1);
        totals[^1].Should().Be(audio.Length);
        destination.WrittenMemory.ToArray().Should().Equal(audio);
    }

    [TestMethod]
    public async Task GetAudioToAsync_Callback_EmptyResponse_NeverInvoked()
    {
        var handler = new StaticResponseHandler(
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StreamContent(new ChunkedReadStream([], chunkSize: 7)),
            });
        using var client = new FishAudioClient("test-api-key", new HttpClient(handler));
        var destination = new ArrayBufferWriter<byte>();
        var calls = 0;

        var written = await client.GetAudioToAsync(
            "Hello.",
            destination,
            (_, _, _) =>
            {
                calls++;
                return ValueTask.CompletedTask;
            });

        written.Should().Be(0);
        calls.Should().Be(0);
        destination.WrittenCount.Should().Be(0);
    }

    [TestMethod]
    public async Task GetAudioToAsync_Callback_ErrorBeforeData_NeverInvoked()
    {
        var handler = new StaticResponseHandler(
            new HttpResponseMessage(HttpStatusCode.Unauthorized)
            {
                Content = new StringContent(
                    "{\"message\":\"invalid api key\"}",
                    Encoding.UTF8,
                    "application/json"),
            });
        using var client = new FishAudioClient("test-api-key", new HttpClient(handler));
        var destination = new ArrayBufferWriter<byte>();
        var calls = 0;

        var act = async () => await client.GetAudioToAsync(
            "Hello.",
            destination,
            (_, _, _) =>
            {
                calls++;
                return ValueTask.CompletedTask;
            });

        await act.Should().ThrowAsync<ApiException>();
        calls.Should().Be(0);
        destination.WrittenCount.Should().Be(0);
    }

    [TestMethod]
    public async Task GetAudioToAsync_Callback_StreamErrorAfterPartialChunks_KeepsReportedPrefix()
    {
        var audio = CreatePattern(10_000);
        var handler = new StaticResponseHandler(
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StreamContent(
                    new FailingReadStream(audio, chunkSize: 256, failAfterBytes: 1000)),
            });
        using var client = new FishAudioClient("test-api-key", new HttpClient(handler));
        var destination = new ArrayBufferWriter<byte>();
        var chunks = new List<(long Total, int Chunk)>();

        var act = async () => await client.GetAudioToAsync(
            "Hello.",
            destination,
            (totalBytesWritten, chunkBytes, _) =>
            {
                chunks.Add((totalBytesWritten, chunkBytes));
                return ValueTask.CompletedTask;
            });

        await act.Should().ThrowAsync<IOException>();
        chunks.Count.Should().BeGreaterThan(1);
        for (var i = 1; i < chunks.Count; i++)
        {
            chunks[i].Total.Should().BeGreaterThan(chunks[i - 1].Total);
            (chunks[i].Total - chunks[i - 1].Total).Should().Be(chunks[i].Chunk);
        }

        // Everything advanced was reported, and the reported prefix is exact;
        // the caller discards the partial audio because the call threw.
        destination.WrittenCount.Should().Be((int)chunks[^1].Total);
        destination.WrittenMemory.ToArray()
            .Should().Equal(audio.AsSpan(0, destination.WrittenCount).ToArray());
    }

    [TestMethod]
    public async Task GetAudioToAsync_Callback_ThrowingCallback_AbortsWithThatException()
    {
        var audio = CreatePattern(10_000);
        var handler = new StaticResponseHandler(
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StreamContent(new ChunkedReadStream(audio, chunkSize: 256)),
            });
        using var client = new FishAudioClient("test-api-key", new HttpClient(handler));
        var destination = new ArrayBufferWriter<byte>();
        var calls = 0;
        long reportedTotal = 0;

        var act = async () => await client.GetAudioToAsync(
            "Hello.",
            destination,
            (totalBytesWritten, _, _) =>
            {
                calls++;
                reportedTotal = totalBytesWritten;
                throw new InvalidOperationException("consumer failed");
            });

        var exception = (await act.Should().ThrowAsync<InvalidOperationException>()).Which;
        exception.Message.Should().Be("consumer failed");
        calls.Should().Be(1);
        // The chunk the callback was reporting stays advanced, nothing more.
        destination.WrittenCount.Should().Be((int)reportedTotal);
    }

    [TestMethod]
    public async Task GetAudioToAsync_Callback_Cancellation_StopsAfterCurrentChunk()
    {
        var audio = CreatePattern(100_000);
        var handler = new StaticResponseHandler(
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StreamContent(new ChunkedReadStream(audio, chunkSize: 1024)),
            });
        using var client = new FishAudioClient("test-api-key", new HttpClient(handler));
        var destination = new ArrayBufferWriter<byte>();
        using var cancellation = new CancellationTokenSource();
        var calls = 0;
        long reportedTotal = 0;

        var act = async () => await client.GetAudioToAsync(
            "Hello.",
            destination,
            (totalBytesWritten, _, _) =>
            {
                calls++;
                reportedTotal = totalBytesWritten;
                cancellation.Cancel();
                return ValueTask.CompletedTask;
            },
            cancellationToken: cancellation.Token);

        await act.Should().ThrowAsync<OperationCanceledException>();
        calls.Should().Be(1);
        destination.WrittenCount.Should().Be((int)reportedTotal);
    }

    [TestMethod]
    public async Task GetAudioToAsync_Callback_NullCallback_Throws()
    {
        using var client = new FishAudioClient("test-api-key");

        var act = async () => await client.GetAudioToAsync(
            "Hello.",
            new ArrayBufferWriter<byte>(),
            (Func<long, int, CancellationToken, ValueTask>)null!);

        await act.Should().ThrowAsync<ArgumentNullException>();
    }

    private static byte[] CreatePattern(int length)
    {
        var bytes = new byte[length];
        for (var i = 0; i < bytes.Length; i++)
        {
            bytes[i] = (byte)(i % 251);
        }

        return bytes;
    }

    /// <summary>Returns at most <paramref name="chunkSize"/> bytes per read.</summary>
    private sealed class ChunkedReadStream(byte[] data, int chunkSize) : Stream
    {
        private int _position;

        public override bool CanRead => true;
        public override bool CanSeek => false;
        public override bool CanWrite => false;
        public override long Length => data.Length;
        public override long Position
        {
            get => _position;
            set => throw new NotSupportedException();
        }

        public override int Read(byte[] buffer, int offset, int count)
        {
            return Read(buffer.AsSpan(offset, count));
        }

        public override int Read(Span<byte> buffer)
        {
            var count = Math.Min(Math.Min(chunkSize, buffer.Length), data.Length - _position);
            if (count <= 0)
            {
                return 0;
            }

            data.AsSpan(_position, count).CopyTo(buffer);
            _position += count;
            return count;
        }

        public override ValueTask<int> ReadAsync(
            Memory<byte> buffer,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return ValueTask.FromResult(Read(buffer.Span));
        }

        public override void Flush()
        {
        }

        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    }

    /// <summary>
    /// An <see cref="IBufferWriter{T}"/> over one preallocated array: the SDK can only
    /// write by filling the memory it hands out, exactly like a rented lease writer.
    /// </summary>
    private sealed class TrackingBufferWriter(int capacity) : IBufferWriter<byte>
    {
        // Slack so GetMemory can always honour the size hint, per the IBufferWriter contract.
        private readonly byte[] _buffer = new byte[capacity + 8 * 1024];

        public int WrittenCount { get; private set; }
        public int GetMemoryCount { get; private set; }
        public int AdvanceCount { get; private set; }
        public ReadOnlyMemory<byte> WrittenMemory => _buffer.AsMemory(0, WrittenCount);

        public Memory<byte> GetMemory(int sizeHint = 0)
        {
            GetMemoryCount++;
            return _buffer.AsMemory(WrittenCount);
        }

        public Span<byte> GetSpan(int sizeHint = 0)
        {
            return GetMemory(sizeHint).Span;
        }

        public void Advance(int count)
        {
            AdvanceCount++;
            WrittenCount += count;
        }
    }

    /// <summary>
    /// Returns at most <paramref name="chunkSize"/> bytes per read and throws
    /// <see cref="IOException"/> once <paramref name="failAfterBytes"/> bytes
    /// have been delivered, simulating a stream that dies mid-response.
    /// </summary>
    private sealed class FailingReadStream(byte[] data, int chunkSize, int failAfterBytes) : Stream
    {
        private int _position;

        public override bool CanRead => true;
        public override bool CanSeek => false;
        public override bool CanWrite => false;
        public override long Length => data.Length;

        public override long Position
        {
            get => _position;
            set => throw new NotSupportedException();
        }

        public override int Read(byte[] buffer, int offset, int count)
        {
            return Read(buffer.AsSpan(offset, count));
        }

        public override int Read(Span<byte> buffer)
        {
            if (_position >= failAfterBytes)
            {
                throw new IOException("stream failed mid-response");
            }

            var count = Math.Min(
                Math.Min(chunkSize, buffer.Length),
                Math.Min(data.Length, failAfterBytes) - _position);
            if (count <= 0)
            {
                return 0;
            }

            data.AsSpan(_position, count).CopyTo(buffer);
            _position += count;
            return count;
        }

        public override ValueTask<int> ReadAsync(
            Memory<byte> buffer,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return ValueTask.FromResult(Read(buffer.Span));
        }

        public override void Flush()
        {
        }

        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    }
}
