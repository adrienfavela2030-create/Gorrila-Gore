using System.Threading.Tasks;

namespace GorrilaGore.Networking
{
    public sealed class UnconfiguredNetworkTransport : INetworkTransport
    {
        public bool IsConfigured => false;
        public bool IsConnected => false;
        public string RoomCode => null;
        public string ProviderName => "No provider configured";

        public Task<RoomJoinResult> CreateRoomAsync(RoomVisibility visibility, int capacity)
        {
            return Task.FromResult(new RoomJoinResult
            {
                Success = false,
                Error = "Multiplayer provider is not configured. Set a dedicated-server or supported hosting provider through secure project configuration."
            });
        }

        public Task<RoomJoinResult> JoinRoomAsync(string roomCode)
        {
            return Task.FromResult(new RoomJoinResult
            {
                Success = false,
                Error = "Cannot join a room because no multiplayer provider is configured."
            });
        }

        public Task LeaveRoomAsync()
        {
            return Task.CompletedTask;
        }

        public Task SendPlayerStateAsync(NetworkPlayerState state)
        {
            return Task.CompletedTask;
        }

        public Task SendServerActionAsync(string actionName, string jsonPayload)
        {
            return Task.CompletedTask;
        }
    }
}
