using System;
using UnityEngine;

namespace GorrilaGore.Maps
{
    public enum MapId
    {
        MainLobby,
        Forest,
        Caves,
        City,
        Backrooms,
        TrainingArea,
        MonsterArea
    }

    [Serializable]
    [CreateAssetMenu(fileName = "GameMap", menuName = "GORRILA GORE/Map")]
    public sealed class GameMapDefinition : ScriptableObject
    {
        [SerializeField] private MapId mapId;
        [SerializeField] private string displayName;
        [SerializeField] private string sceneName;
        [SerializeField] private bool hasSafeZone;
        [SerializeField] private Vector3 spawnPosition;
        [SerializeField] private Vector3 spawnForward = Vector3.forward;
        [SerializeField] private string environmentDescription;

        public MapId MapId => mapId;
        public string DisplayName => displayName;
        public string SceneName => sceneName;
        public bool HasSafeZone => hasSafeZone;
        public Vector3 SpawnPosition => spawnPosition;
        public Vector3 SpawnForward => spawnForward;
    }
}
