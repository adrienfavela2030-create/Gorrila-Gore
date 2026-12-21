using UnityEngine;

namespace GorrilaGore.Lobby
{
    [RequireComponent(typeof(Collider))]
    public sealed class SafeZoneController : MonoBehaviour
    {
        [SerializeField] private GameObject combatPanel;
        [SerializeField] private GameObject monsterPortalPanel;

        public bool IsSafeZoneActive { get; private set; }

        private void Reset()
        {
            GetComponent<Collider>().isTrigger = true;
        }

        private void Awake()
        {
            GetComponent<Collider>().isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player"))
            {
                return;
            }
            IsSafeZoneActive = true;
            if (combatPanel != null)
            {
                combatPanel.SetActive(false);
            }
            if (monsterPortalPanel != null)
            {
                monsterPortalPanel.SetActive(false);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (!other.CompareTag("Player"))
            {
                return;
            }
            IsSafeZoneActive = false;
        }
    }
}
