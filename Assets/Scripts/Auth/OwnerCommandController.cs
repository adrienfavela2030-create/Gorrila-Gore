using System;
using GorrilaGore.Networking;
using GorrilaGore.Events;
using UnityEngine;

namespace GorrilaGore.Auth
{
    public sealed class OwnerCommandController : MonoBehaviour
    {
        [SerializeField] private GameObject ownerMenu;
        [SerializeField] private GameObject moderatorMenu;

        public VerifiedServerIdentity ServerIdentity { get; private set; }

        public void ApplyServerIdentity(VerifiedServerIdentity identity)
        {
            ServerIdentity = identity;
            bool owner = OwnerPolicy.AuthorizeServerAction(identity, PlayerRole.Owner);
            bool administrator = OwnerPolicy.AuthorizeServerAction(identity, PlayerRole.Administrator);
            bool moderator = OwnerPolicy.AuthorizeServerAction(identity, PlayerRole.Moderator);
            if (ownerMenu != null)
            {
                ownerMenu.SetActive(owner);
            }
            if (moderatorMenu != null)
            {
                moderatorMenu.SetActive(administrator || moderator);
            }
        }

        public bool TryServerAction(string actionName, PlayerRole minimumRole,
            Func<VerifiedServerIdentity, string, bool> serverAction, string payload)
        {
            if (!OwnerPolicy.AuthorizeServerAction(ServerIdentity, minimumRole))
            {
                Debug.LogWarning($"Denied privileged action: {actionName}");
                return false;
            }
            return serverAction != null && serverAction(ServerIdentity, payload);
        }

        public void AnnounceServerWide(string message)
        {
            TryServerAction("announcement", PlayerRole.Moderator,
                (_, payload) =>
                {
                    Debug.Log($"[SERVER ANNOUNCEMENT] {payload}");
                    return true;
                },
                message);
        }

        public void StartServerEvent(string eventJson)
        {
            TryServerAction("start-event", PlayerRole.Owner,
                (_, payload) =>
                {
                    Debug.Log($"Authorized event start payload: {payload}");
                    return true;
                },
                eventJson);
        }

        public void ChangeServerMap(string mapJson)
        {
            TryServerAction("change-map", PlayerRole.Owner,
                (_, payload) =>
                {
                    Debug.Log($"Authorized map change payload: {payload}");
                    return true;
                },
                mapJson);
        }
    }
}
