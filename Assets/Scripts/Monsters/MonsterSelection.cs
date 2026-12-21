using GorrilaGore.Backend;
using UnityEngine;

namespace GorrilaGore.Monsters
{
    public sealed class MonsterSelection : MonoBehaviour
    {
        [SerializeField] private MonsterDefinition[] monsters;
        [SerializeField] private Transform spawnPoint;

        private MonsterDefinition activeMonster;

        public MonsterDefinition ActiveMonster => activeMonster;

        public bool TrySelect(MonsterDefinition monster, PlayerProfile profile)
        {
            if (monster == null || profile == null)
            {
                Debug.LogWarning("Monster and server profile are required.");
                return false;
            }

            if (profile.Level < monster.UnlockLevel)
            {
                Debug.LogWarning($"{monster.DisplayName} unlocks at level {monster.UnlockLevel}.");
                return false;
            }

            activeMonster = monster;
            return true;
        }

        public GameObject SpawnSelected(MonsterDefinition monster)
        {
            if (monster?.MonsterPrefab == null)
            {
                return null;
            }
            Vector3 position = spawnPoint == null ? transform.position : spawnPoint.position;
            Quaternion rotation = spawnPoint == null ? transform.rotation : spawnPoint.rotation;
            return Instantiate(monster.MonsterPrefab, position, rotation);
        }
    }
}
