using System;
using System.Threading.Tasks;
using UnityEngine;

namespace GorrilaGore.Networking
{
    public sealed class RoomManager : MonoBehaviour
    {
        [SerializeField, Min(2)] private int publicCapacity = 16;
        [SerializeField, Min(2)] private int privateCapacity = 8;

        public INetworkTransport Transport { get; private set; }
        public RoomJoinResult LastJoinResult { get; private set; }

        private void Awake()
        {
            Transport = new UnconfiguredNetworkTransport();
        }

        public void InstallTransport(INetworkTransport transport)
        {
            Transport = transport ?? throw new ArgumentNullException(nameof(transport));
        }

        public async Task<RoomJoinResult> CreatePublicRoomAsync()
        {
            LastJoinResult = await Transport.CreateRoomAsync(RoomVisibility.Public, publicCapacity);
            return LastJoinResult;
        }

        public async Task<RoomJoinResult> CreatePrivateRoomAsync()
        {
            LastJoinResult = await Transport.CreatePrivateAsync(privateCapacity);
            return LastJoinResult;
        }

        public async Task<RoomJoinResult> JoinAsync(string roomCode)
        {
            if (string.IsNullOrWhiteSpace(roomCode))
            {
                return new RoomJoinResult { Success = false, Error = "Enter a room code." };
            }
            LastJoinResult = await Transport.JoinRoomAsync(roomCode.Trim().ToUpperInvariant());
            return LastJoinResult;
        }

        public Task LeaveAsync()
        {
            return Transport?.LeaveRoomAsync() ?? Task.CompletedTask;
        }
    }

    public static class RoomTransportExtensions
    {
        public static Task<RoomJoinResult> CreatePrivateAsync(
            this INetworkTransport transport, int capacity)
        {
            return transport.CreateRoomAsync(RoomVisibility.Private, capacity);
        }
    }
}
