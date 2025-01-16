using System.Security.Claims;

namespace StudentUI.Utils
{
    public class GetUserIdHandler
    {
        private readonly AuthStateProvider _authState;

        public GetUserIdHandler(AuthStateProvider authState)
        {
            _authState = authState;
        }
        public async Task<string?> GetUserIdFromToken()
        {
            var authState = await _authState.GetAuthenticationStateAsync();
            var user = authState.User;

            var rawId = user.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            var cleanedId = rawId?.Replace("\\", "").Trim('"');

            return cleanedId;
        }
    }
}
