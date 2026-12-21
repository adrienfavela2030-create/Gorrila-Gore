using UnityEngine;
using UnityEngine.SceneManagement;

namespace GorrilaGore.Maps
{
    [RequireComponent(typeof(Collider))]
    public sealed class MapPortal : MonoBehaviour
    {
        [SerializeField] private GameMapDefinition map;

        private void Reset()
        {
            GetComponent<Collider>().isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (map == null || string.IsNullOrWhiteSpace(map.SceneName))
            {
                Debug.LogWarning("Map portal has no scene configured.");
                return;
            }
            if (!Application.CanStreamedLevelBeLoaded(map.SceneName))
            {
                Debug.LogWarning($"Map scene '{map.SceneName}' is not enabled in Build Settings.");
                return;
            }
            SceneManager.LoadScene(map.SceneName);
        }
    }
}
