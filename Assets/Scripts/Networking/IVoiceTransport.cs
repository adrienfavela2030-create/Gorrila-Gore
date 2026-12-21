using System.Threading.Tasks;

namespace GorrilaGore.Networking
{
    public interface IVoiceTransport
    {
        bool IsConfigured { get; }
        bool IsConnected { get; }
        Task ConnectAsync(string roomCode, string verifiedSessionTicket);
        Task DisconnectAsync();
        void SetMicrophoneMuted(bool muted);
    }

    public sealed class UnconfiguredVoiceTransport : IVoiceTransport
    {
        public bool IsConfigured => false;
        public bool IsConnected => false;
        public Task ConnectAsync(string roomCode, string verifiedSessionTicket)
        {
            return Task.CompletedTask;
        }
        public Task DisconnectAsync()
        {
            return Task.CompletedTask;
        }
        public void SetMicrophoneMuted(bool muted)
        {
        }
    }
}
