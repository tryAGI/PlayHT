#nullable enable

namespace PlayHT
{
    public partial interface ITextToSpeechClient
    {
        /// <summary>
        /// Stream generated speech bytes<br/>
        /// Streams audio bytes from the selected PlayAI model.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::PlayHT.ApiException"></exception>
        global::System.Threading.Tasks.Task<byte[]> StreamSpeechAsync(

            global::PlayHT.StreamSpeechRequest request,
            global::PlayHT.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Stream generated speech bytes<br/>
        /// Streams audio bytes from the selected PlayAI model.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::PlayHT.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.IO.Stream> StreamSpeechAsStreamAsync(

            global::PlayHT.StreamSpeechRequest request,
            global::PlayHT.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Stream generated speech bytes<br/>
        /// Streams audio bytes from the selected PlayAI model.
        /// </summary>
        /// <param name="request"></param>
        /// <returns>The response metadata and an unbuffered body stream. The caller must dispose Body to release the HTTP response.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::PlayHT.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::PlayHT.AutoSDKHttpResponse<global::System.IO.Stream>> StreamSpeechAsStreamAsResponseAsync(

            global::PlayHT.StreamSpeechRequest request,
            global::PlayHT.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Stream generated speech bytes<br/>
        /// Streams audio bytes from the selected PlayAI model.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="destination">The buffer writer the response body is written to without materializing a byte array.</param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <exception cref="global::PlayHT.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> StreamSpeechWriteToAsync(

            global::PlayHT.StreamSpeechRequest request,
            global::System.Buffers.IBufferWriter<byte> destination,
            global::PlayHT.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Stream generated speech bytes<br/>
        /// Streams audio bytes from the selected PlayAI model.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::PlayHT.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::PlayHT.AutoSDKHttpResponse<byte[]>> StreamSpeechAsResponseAsync(

            global::PlayHT.StreamSpeechRequest request,
            global::PlayHT.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Stream generated speech bytes<br/>
        /// Streams audio bytes from the selected PlayAI model.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<byte[]> StreamSpeechAsync(
            global::PlayHT.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}