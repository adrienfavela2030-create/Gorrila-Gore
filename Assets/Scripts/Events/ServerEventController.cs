using System;
using UnityEngine;

namespace GorrilaGore.Events
{
    public sealed class ServerEventController : MonoBehaviour
    {
        [SerializeField] private Light environmentLight;
        [SerializeField] private AudioSource ambienceSource;
        [SerializeField] private ParticleSystem particles;

        public ActiveEventState ActiveEvent { get; private set; }

        public bool ApplyServerEventState(ActiveEventState state)
        {
            if (state == null)
            {
                return false;
            }
            long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            if (state.EndsAtUnixSeconds <= now)
            {
                ClearEvent();
                return false;
            }

            ActiveEvent = state;
            if (environmentLight != null)
            {
                environmentLight.intensity = 0.75f;
            }
            if (particles != null)
            {
                particles.Play();
            }
            if (ambienceSource != null)
            {
                ambienceSource.Play();
            }
            return true;
        }

        public void ClearEvent()
        {
            ActiveEvent = null;
            if (particles != null)
            {
                particles.Stop();
            }
            if (ambienceSource != null)
            {
                ambienceSource.Stop();
            }
        }
    }
}
