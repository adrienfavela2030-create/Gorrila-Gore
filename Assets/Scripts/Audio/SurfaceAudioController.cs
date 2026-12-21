using UnityEngine;

namespace GorrilaGore.Audio
{
    [RequireComponent(typeof(AudioSource))]
    public sealed class SurfaceAudioController : MonoBehaviour
    {
        [SerializeField] private AudioClip climbClip;
        [SerializeField] private AudioClip jumpClip;
        [SerializeField] private AudioClip[] handContactClips;

        private AudioSource source;

        private void Awake()
        {
            source = GetComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 1f;
        }

        public void PlayHandContact()
        {
            PlayRandom(handContactClips);
        }

        public void PlayClimb()
        {
            PlayOne(climbClip);
        }

        public void PlayJump()
        {
            PlayOne(jumpClip);
        }

        private void PlayRandom(AudioClip[] clips)
        {
            if (clips == null || clips.Length == 0)
            {
                return;
            }
            PlayOne(clips[Random.Range(0, clips.Length)]);
        }

        private void PlayOne(AudioClip clip)
        {
            if (clip != null)
            {
                source.PlayOneShot(clip);
            }
        }
    }
}
