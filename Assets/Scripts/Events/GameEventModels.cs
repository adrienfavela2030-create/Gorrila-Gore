using System;
using UnityEngine;

namespace GorrilaGore.Events
{
    public enum GlobalEventType
    {
        Galactic,
        School,
        Concert,
        Volcano,
        Taco,
        Holiday
    }

    [Serializable]
    [CreateAssetMenu(fileName = "GameEvent", menuName = "GORRILA GORE/Global Event")]
    public sealed class GlobalEventDefinition : ScriptableObject
    {
        [SerializeField] private GlobalEventType eventType;
        [SerializeField] private string displayName;
        [SerializeField, Min(10)] private int durationSeconds = 600;
        [SerializeField] private Color eventLightColor = Color.white;
        [SerializeField] private ParticleSystem particleEffect;
        [SerializeField] private AudioClip ambience;

        public GlobalEventType EventType => eventType;
        public string DisplayName => displayName;
        public int DurationSeconds => durationSeconds;
        public Color EventLightColor => eventLightColor;
        public ParticleSystem ParticleEffect => particleEffect;
        public AudioClip Ambience => ambience;
    }

    [Serializable]
    public sealed class ActiveEventState
    {
        public GlobalEventType EventType;
        public long StartsAtUnixSeconds;
        public long EndsAtUnixSeconds;
        public string Announcement;
    }
}
