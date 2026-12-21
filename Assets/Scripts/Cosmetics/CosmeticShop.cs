using GorrilaGore.Backend;
using UnityEngine;

namespace GorrilaGore.Cosmetics
{
    public sealed class CosmeticShop : MonoBehaviour
    {
        [SerializeField] private CosmeticDefinition[] catalog;
        [SerializeField] private Transform previewRoot;

        private GameObject previewInstance;

        public void Preview(CosmeticDefinition cosmetic)
        {
            if (previewRoot == null)
            {
                return;
            }
            if (previewInstance != null)
            {
                Destroy(previewInstance);
            }
            previewInstance = cosmetic == null
                ? null
                : Instantiate(GetPreviewObject(cosmetic), previewRoot);
        }

        public bool CanPurchase(CosmeticDefinition cosmetic, PlayerProfile profile)
        {
            return cosmetic != null
                && profile != null
                && profile.Level >= cosmetic.UnlockLevel
                && profile.Volts >= cosmetic.VoltsPrice;
        }

        private GameObject GetPreviewObject(CosmeticDefinition cosmetic)
        {
            return cosmetic.PreviewPrefab;
        }

        private void OnDisable()
        {
            if (previewInstance != null)
            {
                Destroy(previewInstance);
            }
        }
    }
}
