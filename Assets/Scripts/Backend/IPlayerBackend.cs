using System;
using System.Threading.Tasks;

namespace GorrilaGore.Backend
{
    [Serializable]
    public sealed class PlayerProfile
    {
        public string SubjectId;
        public string DisplayName;
        public int Level;
        public int Experience;
        public int Volts;
        public string[] OwnedCosmetics;
        public string[] EquippedCosmetics;
        public string[] UnlockedMonsters;
        public string[] DailyQuestProgress;
        public PlayerStatistics Statistics;
    }

    [Serializable]
    public sealed class PlayerStatistics
    {
        public int RoomsJoined;
        public int ChallengesCompleted;
        public int HiddenAreasDiscovered;
        public int MonstersSelected;
    }

    public interface IPlayerBackend
    {
        bool IsConfigured { get; }
        string StatusMessage { get; }
        Task<PlayerProfile> LoadProfileAsync(string verifiedSessionTicket);
        Task<bool> SaveProfileAsync(string verifiedSessionTicket, PlayerProfile profile);
        Task<ServerActionResult> SubmitServerActionAsync(string verifiedSessionTicket, string actionName, string jsonPayload);
    }

    [Serializable]
    public sealed class ServerActionResult
    {
        public bool Success;
        public string Error;
        public PlayerProfile UpdatedProfile;
    }
}
