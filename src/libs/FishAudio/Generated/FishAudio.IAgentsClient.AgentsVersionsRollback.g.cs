#nullable enable

namespace FishAudio
{
    public partial interface IAgentsClient
    {
        /// <summary>
        /// Roll Back To Version<br/>
        /// Make a published version the live one: the version new sessions run. The<br/>
        /// target can be older or newer than the current live version, so the same<br/>
        /// call switches back to the latest version after a rollback.<br/>
        /// Nothing is created and the draft is not touched: it keeps its current<br/>
        /// content, including unpublished edits (`GET /config` shows a `config_hash`<br/>
        /// different from the live version's if they differ). Sessions in progress<br/>
        /// keep the version they started on; new sessions and incoming calls use the<br/>
        /// target at once. Agent-level settings (name, description, public access,<br/>
        /// allowed origins, overridable fields) and data retention are not part of a<br/>
        /// version and do not move.<br/>
        /// Publishing after a rollback publishes the draft: if it differs from the<br/>
        /// live version, a new version is created with the next version_number.<br/>
        /// The response is `version` (the live version, `is_live: true`),<br/>
        /// `previous_version_number` and `changed`. If the target is already live,<br/>
        /// nothing is written and `changed` is `false`. Every change is recorded: see<br/>
        /// List Deployments.<br/>
        /// The body is optional:<br/>
        /// - `expected_live_version` switches only while that is the live version<br/>
        ///   number. Take it from List Agent Versions. Otherwise the call returns 409<br/>
        ///   with `reason: "live_changed"` and `live_version_number`. Nothing is<br/>
        ///   written.<br/>
        /// - `reason` is stored on the deployment record.<br/>
        /// 409 with `reason: "missing_references"` means the target version uses<br/>
        /// something that no longer exists: a knowledge source's pinned revision or<br/>
        /// an integration connection (deleted). A deleted knowledge source does not<br/>
        /// block the rollback: the version keeps using it until the next publish.<br/>
        /// `missing` lists each as `{type, id}`. Restore it or choose another<br/>
        /// version; the live version stays.<br/>
        /// 422 with `reason: "live3_setup_unsupported"` means the target version's<br/>
        /// `voice.engine` is `live3` with `voice.live3_fallback` `none` and live3<br/>
        /// cannot run it: a language live3 does not speak, one of live3's own<br/>
        /// voices with a language other than English, or a voice that is no longer<br/>
        /// a Voice Library voice or clone of the workspace. `mismatches` lists each<br/>
        /// one as `{reason, detail, message}`. The live version stays.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="versionNumber"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///   --url https://api.fish.audio/v1/agent/agents/&lt;agent-id&gt;/versions/2/rollback \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'Content-Type: application/json' \<br/>
        ///   --data '{<br/>
        ///     "expected_live_version": 3,<br/>
        ///     "reason": "The new booking tool returns 404 until the backend ships"<br/>
        ///   }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsVersionsRollbackResponse> AgentsVersionsRollbackAsync(
            string agentId,
            int versionNumber,

            global::FishAudio.AgentsVersionsRollbackRequest request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Roll Back To Version<br/>
        /// Make a published version the live one: the version new sessions run. The<br/>
        /// target can be older or newer than the current live version, so the same<br/>
        /// call switches back to the latest version after a rollback.<br/>
        /// Nothing is created and the draft is not touched: it keeps its current<br/>
        /// content, including unpublished edits (`GET /config` shows a `config_hash`<br/>
        /// different from the live version's if they differ). Sessions in progress<br/>
        /// keep the version they started on; new sessions and incoming calls use the<br/>
        /// target at once. Agent-level settings (name, description, public access,<br/>
        /// allowed origins, overridable fields) and data retention are not part of a<br/>
        /// version and do not move.<br/>
        /// Publishing after a rollback publishes the draft: if it differs from the<br/>
        /// live version, a new version is created with the next version_number.<br/>
        /// The response is `version` (the live version, `is_live: true`),<br/>
        /// `previous_version_number` and `changed`. If the target is already live,<br/>
        /// nothing is written and `changed` is `false`. Every change is recorded: see<br/>
        /// List Deployments.<br/>
        /// The body is optional:<br/>
        /// - `expected_live_version` switches only while that is the live version<br/>
        ///   number. Take it from List Agent Versions. Otherwise the call returns 409<br/>
        ///   with `reason: "live_changed"` and `live_version_number`. Nothing is<br/>
        ///   written.<br/>
        /// - `reason` is stored on the deployment record.<br/>
        /// 409 with `reason: "missing_references"` means the target version uses<br/>
        /// something that no longer exists: a knowledge source's pinned revision or<br/>
        /// an integration connection (deleted). A deleted knowledge source does not<br/>
        /// block the rollback: the version keeps using it until the next publish.<br/>
        /// `missing` lists each as `{type, id}`. Restore it or choose another<br/>
        /// version; the live version stays.<br/>
        /// 422 with `reason: "live3_setup_unsupported"` means the target version's<br/>
        /// `voice.engine` is `live3` with `voice.live3_fallback` `none` and live3<br/>
        /// cannot run it: a language live3 does not speak, one of live3's own<br/>
        /// voices with a language other than English, or a voice that is no longer<br/>
        /// a Voice Library voice or clone of the workspace. `mismatches` lists each<br/>
        /// one as `{reason, detail, message}`. The live version stays.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="versionNumber"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///   --url https://api.fish.audio/v1/agent/agents/&lt;agent-id&gt;/versions/2/rollback \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'Content-Type: application/json' \<br/>
        ///   --data '{<br/>
        ///     "expected_live_version": 3,<br/>
        ///     "reason": "The new booking tool returns 404 until the backend ships"<br/>
        ///   }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.AgentsVersionsRollbackResponse>> AgentsVersionsRollbackAsResponseAsync(
            string agentId,
            int versionNumber,

            global::FishAudio.AgentsVersionsRollbackRequest request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Roll Back To Version<br/>
        /// Make a published version the live one: the version new sessions run. The<br/>
        /// target can be older or newer than the current live version, so the same<br/>
        /// call switches back to the latest version after a rollback.<br/>
        /// Nothing is created and the draft is not touched: it keeps its current<br/>
        /// content, including unpublished edits (`GET /config` shows a `config_hash`<br/>
        /// different from the live version's if they differ). Sessions in progress<br/>
        /// keep the version they started on; new sessions and incoming calls use the<br/>
        /// target at once. Agent-level settings (name, description, public access,<br/>
        /// allowed origins, overridable fields) and data retention are not part of a<br/>
        /// version and do not move.<br/>
        /// Publishing after a rollback publishes the draft: if it differs from the<br/>
        /// live version, a new version is created with the next version_number.<br/>
        /// The response is `version` (the live version, `is_live: true`),<br/>
        /// `previous_version_number` and `changed`. If the target is already live,<br/>
        /// nothing is written and `changed` is `false`. Every change is recorded: see<br/>
        /// List Deployments.<br/>
        /// The body is optional:<br/>
        /// - `expected_live_version` switches only while that is the live version<br/>
        ///   number. Take it from List Agent Versions. Otherwise the call returns 409<br/>
        ///   with `reason: "live_changed"` and `live_version_number`. Nothing is<br/>
        ///   written.<br/>
        /// - `reason` is stored on the deployment record.<br/>
        /// 409 with `reason: "missing_references"` means the target version uses<br/>
        /// something that no longer exists: a knowledge source's pinned revision or<br/>
        /// an integration connection (deleted). A deleted knowledge source does not<br/>
        /// block the rollback: the version keeps using it until the next publish.<br/>
        /// `missing` lists each as `{type, id}`. Restore it or choose another<br/>
        /// version; the live version stays.<br/>
        /// 422 with `reason: "live3_setup_unsupported"` means the target version's<br/>
        /// `voice.engine` is `live3` with `voice.live3_fallback` `none` and live3<br/>
        /// cannot run it: a language live3 does not speak, one of live3's own<br/>
        /// voices with a language other than English, or a voice that is no longer<br/>
        /// a Voice Library voice or clone of the workspace. `mismatches` lists each<br/>
        /// one as `{reason, detail, message}`. The live version stays.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="versionNumber"></param>
        /// <param name="expectedLiveVersion">
        /// Switch only while this is the live version number. Otherwise 409 with reason `live_changed` and nothing is written.
        /// </param>
        /// <param name="reason">
        /// Why the live version is moving. Kept on the deployment record.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsVersionsRollbackResponse> AgentsVersionsRollbackAsync(
            string agentId,
            int versionNumber,
            int? expectedLiveVersion = default,
            string? reason = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}