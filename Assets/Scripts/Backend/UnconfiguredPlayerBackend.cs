using System.Threading.Tasks;

namespace GorrilaGore.Backend
{
    public sealed class UnconfiguredPlayerBackend : IPlayerBackend
    {
        public bool IsConfigured => false;
        public string StatusMessage => "Persistent backend is not configured.";

        public Task<PlayerProfile> LoadProfileAsync(string verifiedSessionTicket)
        {
            return Task.FromResult<PlayerProfile>(null);
        }

        public Task<bool> SaveProfileAsync(string verifiedSessionTicket, PlayerProfile profile)
        {
            return Task.FromResult(false);
        }

        public Task<ServerActionResult> SubmitServerActionAsync(
            string verifiedSessionTicket, string actionName, string jsonPayload)
        {
            return Task.FromResult(new ServerActionResult
            {
                Success = false,
                Error = "The authoritative game backend is not configured."
            });
        }
    }
}
