using System.Collections.Generic;
using UnityEngine;

namespace GorrilaGore.Monsters
{
    public sealed class MonsterCatalogService : MonoBehaviour
    {
        [SerializeField] private MonsterDefinition[] catalog;

        public IReadOnlyList<MonsterDefinition> Catalog => catalog;

        public MonsterDefinition Find(string monsterId)
        {
            if (catalog == null)
            {
                return null;
            }
            foreach (var monster in catalog)
            {
                if (monster != null
                    && string.Equals(monster.MonsterId, monsterId, System.StringComparison.OrdinalIgnoreCase))
                {
                    return monster;
                }
            }
            return null;
        }
    }
}
