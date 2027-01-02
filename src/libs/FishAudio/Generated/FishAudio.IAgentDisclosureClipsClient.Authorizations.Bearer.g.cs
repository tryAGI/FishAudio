
#nullable enable

namespace FishAudio
{
    public partial interface IAgentDisclosureClipsClient
    {
        /// <summary>
        /// Authorize using bearer authentication.
        /// </summary>
        /// <param name="apiKey"></param>

        public void AuthorizeUsingBearer(
            string apiKey);
    }
}