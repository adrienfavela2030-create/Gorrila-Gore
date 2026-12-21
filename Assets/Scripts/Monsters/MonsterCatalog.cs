using System;
using UnityEngine;

namespace GorrilaGore.Monsters
{
    [Serializable]
    [CreateAssetMenu(fileName = "Monster", menuName = "GORRILA GORE/Monster")]
    public sealed class MonsterDefinition : ScriptableObject
    {
        [SerializeField] private string monsterId;
        [SerializeField] private string displayName;
        [SerializeField, Min(1)] private int unlockLevel = 1;
        [SerializeField, Range(1f, 20f)] private float movementMultiplier = 1f;
        [SerializeField, Range(1f, 20f)] private float jumpMultiplier = 1f;
        [SerializeField] private bool canMoveThroughVents;
        [SerializeField] private bool stealthAbility;
        [SerializeField] private bool grabbingAbility;
        [SerializeField] private bool chainsawHandAnimation;
        [SerializeField] private GameObject monsterPrefab;

        public string MonsterId => monsterId;
        public string DisplayName => displayName;
        public int UnlockLevel => unlockLevel;
        public float MovementMultiplier => movementMultiplier;
        public float JumpMultiplier => jumpMultiplier;
        public bool CanMoveThroughVents => canMoveThroughVents;
        public bool StealthAbility => stealthAbility;
        public bool GrabbingAbility => grabbingAbility;
        public bool ChainsawHandAnimation => chainsawHandAnimation;
        public GameObject MonsterPrefab => monsterPrefab;

        public bool IsUnlocked(int playerLevel)
        {
            return playerLevel >= unlockLevel;
        }
    }
}
