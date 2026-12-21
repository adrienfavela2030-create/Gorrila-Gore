using System;
using System.Threading.Tasks;

namespace GorrilaGore.Networking
{
    public enum RoomVisibility
    {
        Public,
        Private
    }

    [Serializable]
    public struct NetworkPlayerState
    {
        public string PlayerId;
        public string DisplayName;
        public float[] Position;
        public float[] Rotation;
        public float[] LeftHandPosition;
        public float[] LeftHandRotation;
        public float[] RightHandPosition;
        public float[] RightHandRotation;
    }

    public interface INetworkTransport
    {
        bool IsConfigured { get; }
        bool IsConnected { get; }
        string RoomCode { get; }
        string ProviderName { get; }

        Task<RoomJoinResult> CreateRoomAsync(RoomVisibility visibility, int capacity);
        Task<RoomJoinResult> JoinRoomAsync(string roomCode);
        Task LeaveRoomAsync();
        Task SendPlayerStateAsync(NetworkPlayerState state);
        Task SendServerActionAsync(string actionName, string jsonPayload);
    }

    [Serializable]
    public sealed class RoomJoinResult
    {
        public bool Success;
        public string RoomCode;
        public string Error;
    }
}
