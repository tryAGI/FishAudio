#nullable enable

namespace FishAudio
{
    public partial interface IAgentTestsClient
    {
        /// <summary>
        /// Delete Test Folder<br/>
        /// Delete a folder, empty or not. The tests inside it are not deleted. They<br/>
        /// are taken out of the folder (`folder_id` becomes null) and stay attached<br/>
        /// to their agents.
        /// </summary>
        /// <param name="folderId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task DeleteAgentTestFoldersByFolderIdAsync(
            string folderId,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete Test Folder<br/>
        /// Delete a folder, empty or not. The tests inside it are not deleted. They<br/>
        /// are taken out of the folder (`folder_id` becomes null) and stay attached<br/>
        /// to their agents.
        /// </summary>
        /// <param name="folderId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse> DeleteAgentTestFoldersByFolderIdAsResponseAsync(
            string folderId,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}