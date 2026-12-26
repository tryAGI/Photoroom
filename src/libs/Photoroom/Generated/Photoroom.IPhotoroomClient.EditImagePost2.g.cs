#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete

namespace Photoroom
{
    public partial interface IPhotoroomClient
    {
        /// <summary>
        /// [LEGACY] Image Editing v1 (Plus plan)<br/>
        /// Deprecated: use /v2/edit instead.<br/>
        /// This is a legacy endpoint, it is not recommended for new integrations.<br/>
        /// For new integrations, please use /v2/edit which offers all the same functionalities, plus additional AI features.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Photoroom.ApiException"></exception>
        global::System.Threading.Tasks.Task<byte[]> EditImagePost2Async(

            global::Photoroom.RenderImagePostParams request,
            global::Photoroom.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// [LEGACY] Image Editing v1 (Plus plan)<br/>
        /// Deprecated: use /v2/edit instead.<br/>
        /// This is a legacy endpoint, it is not recommended for new integrations.<br/>
        /// For new integrations, please use /v2/edit which offers all the same functionalities, plus additional AI features.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Photoroom.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.IO.Stream> EditImagePost2AsStreamAsync(

            global::Photoroom.RenderImagePostParams request,
            global::Photoroom.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// [LEGACY] Image Editing v1 (Plus plan)<br/>
        /// Deprecated: use /v2/edit instead.<br/>
        /// This is a legacy endpoint, it is not recommended for new integrations.<br/>
        /// For new integrations, please use /v2/edit which offers all the same functionalities, plus additional AI features.
        /// </summary>
        /// <param name="request"></param>
        /// <returns>The response metadata and an unbuffered body stream. The caller must dispose Body to release the HTTP response.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Photoroom.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Photoroom.AutoSDKHttpResponse<global::System.IO.Stream>> EditImagePost2AsStreamAsResponseAsync(

            global::Photoroom.RenderImagePostParams request,
            global::Photoroom.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// [LEGACY] Image Editing v1 (Plus plan)<br/>
        /// Deprecated: use /v2/edit instead.<br/>
        /// This is a legacy endpoint, it is not recommended for new integrations.<br/>
        /// For new integrations, please use /v2/edit which offers all the same functionalities, plus additional AI features.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="destination">The buffer writer the response body is written to without materializing a byte array.</param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <exception cref="global::Photoroom.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> EditImagePost2WriteToAsync(

            global::Photoroom.RenderImagePostParams request,
            global::System.Buffers.IBufferWriter<byte> destination,
            global::Photoroom.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// [LEGACY] Image Editing v1 (Plus plan)<br/>
        /// Deprecated: use /v2/edit instead.<br/>
        /// This is a legacy endpoint, it is not recommended for new integrations.<br/>
        /// For new integrations, please use /v2/edit which offers all the same functionalities, plus additional AI features.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Photoroom.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Photoroom.AutoSDKHttpResponse<byte[]>> EditImagePost2AsResponseAsync(

            global::Photoroom.RenderImagePostParams request,
            global::Photoroom.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// [LEGACY] Image Editing v1 (Plus plan)<br/>
        /// Deprecated: use /v2/edit instead.<br/>
        /// This is a legacy endpoint, it is not recommended for new integrations.<br/>
        /// For new integrations, please use /v2/edit which offers all the same functionalities, plus additional AI features.
        /// </summary>
        /// <param name="templateId">
        /// The ID of the template to render<br/>
        /// Example: 592dd982-4a1b-4cd9-ab11-21481d5a0064
        /// </param>
        /// <param name="imageFile">
        /// The image file to render
        /// </param>
        /// <param name="imageFilename">
        /// The image file to render
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<byte[]> EditImagePost2Async(
            string templateId,
            byte[]? imageFile = default,
            string? imageFilename = default,
            global::Photoroom.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}