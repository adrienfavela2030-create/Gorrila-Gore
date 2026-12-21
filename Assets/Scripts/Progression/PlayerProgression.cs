using System;
using GorrilaGore.Backend;

namespace GorrilaGore.Progression
{
    public sealed class PlayerProgression
    {
        private readonly IPlayerBackend backend;

        public PlayerProfile Profile { get; private set; }
        public bool IsLoaded => Profile != null;

        public PlayerProgression(IPlayerBackend backend)
        {
            this.backend = backend ?? throw new ArgumentNullException(nameof(backend));
        }

        public System.Threading.Tasks.Task<PlayerProfile> LoadAsync(string verifiedSessionTicket)
        {
            if (!backend.IsConfigured)
            {
                throw new InvalidOperationException(
                    "Progression cannot load until a persistent, authoritative backend is configured.");
            }
            return backend.LoadProfileAsync(verifiedSessionTicket);
        }

        public System.Threading.Tasks.Task<ServerActionResult> RequestRewardAsync(
            string verifiedSessionTicket, string rewardAction, string payload)
        {
            if (!backend.IsConfigured)
            {
                return System.Threading.Tasks.Task.FromResult(new ServerActionResult
                {
                    Success = false,
                    Error = "Server-validated rewards are unavailable until the backend is configured."
                });
            }
            return backend.SubmitServerActionAsync(
                verifiedSessionTicket, rewardAction, payload);
        }

        public void ApplyServerProfile(PlayerProfile profile)
        {
            Profile = profile ?? throw new ArgumentException("The server returned an invalid profile.");
        }
    }
}
