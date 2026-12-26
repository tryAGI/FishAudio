#nullable enable
#pragma warning disable MEAI001

using System.Buffers;
using Microsoft.Extensions.AI;

namespace FishAudio;

public sealed partial class FishAudioClient
{
    private const int TextToSpeechSinkBufferSize = 8 * 1024;

    /// <summary>
    /// Synthesizes speech via the raw audio stream (<c>POST /v1/tts</c>) and writes the
    /// response body directly into <paramref name="destination"/> as it arrives.
    /// </summary>
    /// <remarks>
    /// The response is read with <see cref="HttpCompletionOption.ResponseHeadersRead"/>
    /// straight into memory obtained from <see cref="IBufferWriter{T}.GetMemory(int)"/>,
    /// so no intermediate chunk array is allocated by the SDK and the audio is not copied
    /// out of an SDK-owned buffer. The caller owns the destination memory (for example a
    /// rented lease exposed as an <see cref="IBufferWriter{T}"/>).
    /// On a non-success status code nothing is written to <paramref name="destination"/>
    /// and an <see cref="ApiException"/> is thrown. If the stream fails mid-response,
    /// bytes already advanced into <paramref name="destination"/> stay there; the caller
    /// should discard them when this method throws.
    /// </remarks>
    /// <param name="text">The text to synthesize.</param>
    /// <param name="destination">The sink the audio bytes are written to.</param>
    /// <param name="options">Text-to-speech options, mapped exactly as in
    /// <see cref="ITextToSpeechClient.GetAudioAsync"/>.</param>
    /// <param name="cancellationToken">The token to cancel the operation with.</param>
    /// <returns>The total number of audio bytes written to <paramref name="destination"/>.</returns>
    [CLSCompliant(false)]
    public async Task<long> GetAudioToAsync(
        string text,
        IBufferWriter<byte> destination,
        TextToSpeechOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);
        ArgumentNullException.ThrowIfNull(destination);

        var resolved = ResolveTextToSpeechOptions(options);
        var request = CreateTtsRequest(text, options, resolved);

        return await GetAudioToCoreAsync(request, resolved.ModelId, destination, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Synthesizes speech via the raw audio stream (<c>POST /v1/tts</c>) and writes the
    /// response body directly into <paramref name="destination"/> as it arrives.
    /// </summary>
    /// <remarks>
    /// On a non-success status code nothing is written to <paramref name="destination"/>
    /// and an <see cref="ApiException"/> is thrown. If the stream fails mid-response,
    /// bytes already written to <paramref name="destination"/> stay there; the caller
    /// should discard them when this method throws. The destination stream is not
    /// flushed or disposed by this method.
    /// </remarks>
    /// <param name="text">The text to synthesize.</param>
    /// <param name="destination">The stream the audio bytes are written to.</param>
    /// <param name="options">Text-to-speech options, mapped exactly as in
    /// <see cref="ITextToSpeechClient.GetAudioAsync"/>.</param>
    /// <param name="cancellationToken">The token to cancel the operation with.</param>
    /// <returns>The total number of audio bytes written to <paramref name="destination"/>.</returns>
    [CLSCompliant(false)]
    public async Task<long> GetAudioToAsync(
        string text,
        Stream destination,
        TextToSpeechOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);
        ArgumentNullException.ThrowIfNull(destination);

        var resolved = ResolveTextToSpeechOptions(options);
        var request = CreateTtsRequest(text, options, resolved);

        return await GetAudioToCoreAsync(request, resolved.ModelId, destination, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Synthesizes speech for a fully specified <see cref="TTSRequest"/> via the raw
    /// audio stream (<c>POST /v1/tts</c>) and writes the response body directly into
    /// <paramref name="destination"/> as it arrives, without an intermediate chunk array.
    /// </summary>
    /// <param name="request">The synthesis request, sent as-is.</param>
    /// <param name="destination">The sink the audio bytes are written to.</param>
    /// <param name="modelId">The value of the <c>model</c> header; defaults to the
    /// same model as <see cref="ITextToSpeechClient.GetAudioAsync"/>.</param>
    /// <param name="cancellationToken">The token to cancel the operation with.</param>
    /// <returns>The total number of audio bytes written to <paramref name="destination"/>.</returns>
    public async Task<long> GetAudioToAsync(
        TTSRequest request,
        IBufferWriter<byte> destination,
        string? modelId = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Text);
        ArgumentNullException.ThrowIfNull(destination);

        return await GetAudioToCoreAsync(
            request,
            modelId is { Length: > 0 } ? modelId : DefaultTextToSpeechModel,
            destination,
            cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Synthesizes speech for a fully specified <see cref="TTSRequest"/> via the raw
    /// audio stream (<c>POST /v1/tts</c>) and writes the response body directly into
    /// <paramref name="destination"/> as it arrives.
    /// </summary>
    /// <param name="request">The synthesis request, sent as-is.</param>
    /// <param name="destination">The stream the audio bytes are written to.</param>
    /// <param name="modelId">The value of the <c>model</c> header; defaults to the
    /// same model as <see cref="ITextToSpeechClient.GetAudioAsync"/>.</param>
    /// <param name="cancellationToken">The token to cancel the operation with.</param>
    /// <returns>The total number of audio bytes written to <paramref name="destination"/>.</returns>
    public async Task<long> GetAudioToAsync(
        TTSRequest request,
        Stream destination,
        string? modelId = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Text);
        ArgumentNullException.ThrowIfNull(destination);

        return await GetAudioToCoreAsync(
            request,
            modelId is { Length: > 0 } ? modelId : DefaultTextToSpeechModel,
            destination,
            cancellationToken).ConfigureAwait(false);
    }

    private async Task<long> GetAudioToCoreAsync(
        TTSRequest request,
        string modelId,
        IBufferWriter<byte> destination,
        CancellationToken cancellationToken)
    {
        using var httpRequest = CreateTtsHttpRequest(request, modelId);
        using var response = await HttpClient.SendAsync(
            httpRequest,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken).ConfigureAwait(false);

        ProcessResponse(HttpClient, response);
        await ThrowIfNotSuccessAsync(response, cancellationToken).ConfigureAwait(false);

        var content = await response.Content
            .ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        await using (content.ConfigureAwait(false))
        {
            long total = 0;
            while (true)
            {
                var memory = destination.GetMemory(TextToSpeechSinkBufferSize);
                if (memory.IsEmpty)
                {
                    throw new InvalidOperationException(
                        "The destination IBufferWriter<byte> returned an empty memory buffer.");
                }

                var read = await content.ReadAsync(memory, cancellationToken).ConfigureAwait(false);
                if (read == 0)
                {
                    return total;
                }

                destination.Advance(read);
                total += read;
            }
        }
    }

    private async Task<long> GetAudioToCoreAsync(
        TTSRequest request,
        string modelId,
        Stream destination,
        CancellationToken cancellationToken)
    {
        using var httpRequest = CreateTtsHttpRequest(request, modelId);
        using var response = await HttpClient.SendAsync(
            httpRequest,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken).ConfigureAwait(false);

        ProcessResponse(HttpClient, response);
        await ThrowIfNotSuccessAsync(response, cancellationToken).ConfigureAwait(false);

        var content = await response.Content
            .ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        await using (content.ConfigureAwait(false))
        {
            var buffer = ArrayPool<byte>.Shared.Rent(TextToSpeechSinkBufferSize);
            try
            {
                long total = 0;
                while (true)
                {
                    var read = await content
                        .ReadAsync(buffer.AsMemory(0, TextToSpeechSinkBufferSize), cancellationToken)
                        .ConfigureAwait(false);
                    if (read == 0)
                    {
                        return total;
                    }

                    await destination
                        .WriteAsync(buffer.AsMemory(0, read), cancellationToken)
                        .ConfigureAwait(false);
                    total += read;
                }
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(buffer);
            }
        }
    }
}
