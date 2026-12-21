using System;
using UnityEngine;

namespace GorrilaGore.Cosmetics
{
    public enum CosmeticSlot
    {
        Hat,
        Glasses,
        Face,
        Back,
        Badge,
        Hand,
        Trail,
        Effect
    }

    [Serializable]
    [CreateAssetMenu(fileName = "Cosmetic", menuName = "GORRILA GORE/Cosmetic")]
    public sealed class CosmeticDefinition : ScriptableObject
    {
        [SerializeField] private string cosmeticId;
        [SerializeField] private string displayName;
        [SerializeField] private CosmeticSlot slot;
        [SerializeField, Min(0)] private int voltsPrice;
        [SerializeField, Min(1)] private int unlockLevel = 1;
        [SerializeField] private GameObject previewPrefab;

        public string CosmeticId => cosmeticId;
        public string DisplayName => displayName;
        public CosmeticSlot Slot => slot;
        public int VoltsPrice => voltsPrice;
        public int UnlockLevel => unlockLevel;
        public GameObject PreviewPrefab => previewPrefab;
    }
}
