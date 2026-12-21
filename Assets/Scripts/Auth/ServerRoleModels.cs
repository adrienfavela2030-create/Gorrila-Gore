using System;

namespace GorrilaGore.Auth
{
    [Serializable]
    public enum PlayerRole
    {
        Player = 0,
        Moderator = 1,
        Administrator = 2,
        Owner = 3
    }

    [Serializable]
    public sealed class VerifiedServerIdentity
    {
        public string SubjectId;
        public string SessionTicket;
        public string DisplayName;
        public PlayerRole Role;
        public bool Verified;
        public long IssuedAtUnixSeconds;
        public long ExpiresAtUnixSeconds;
    }

    public sealed class OwnerPolicy
    {
        public const string FirstOfficialAccount = "vxfs";
        public const string SecondOfficialAccount = "nicktheboss567";

        public static bool IsOwnerCandidateDisplayName(string displayName)
        {
            return string.Equals(displayName, FirstOfficialAccount, StringComparison.OrdinalIgnoreCase)
                || string.Equals(displayName, SecondOfficialAccount, StringComparison.OrdinalIgnoreCase);
        }

        public static bool AuthorizeServerAction(VerifiedServerIdentity identity, PlayerRole minimumRole)
        {
            return identity != null
                && identity.Verified
                && identity.Role >= minimumRole
                && identity.ExpiresAtUnixSeconds >
                   DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        }
    }
}
