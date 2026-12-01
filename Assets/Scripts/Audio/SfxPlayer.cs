using UnityEngine;

namespace Audio
{
    public class SfxPlayer : MonoBehaviour
    {
        [SerializeField] private int sourceCount = 8;
        [SerializeField, Range(0f, 1f)] private float masterVolume = 0.7f;
        [SerializeField, Range(0f, 0.3f)] private float pitchVariation = 0.08f; // Makes repeated hits less monotonous

        private static SfxPlayer instance;

        private AudioSource[] sources;
        private int nextSource;

        private void Awake()
        {
            instance = this;

            // Each source has its own pitch, so a new sound doesn't bend the ones still playing
            sources = new AudioSource[sourceCount];
            for (int i = 0; i < sourceCount; ++i)
            {
                sources[i] = gameObject.AddComponent<AudioSource>();
                sources[i].playOnAwake = false;
                sources[i].spatialBlend = 0f;
            }
        }

        private void OnDestroy()
        {
            if (instance == this) instance = null;
        }

        public static void Play(AudioClip clip, float volume = 1f)
        {
            if (instance == null || clip == null) return;
            instance.PlayClip(clip, volume);
        }

        // Plays one random clip from the list
        public static void PlayRandom(AudioClip[] clips, float volume = 1f)
        {
            if (clips == null || clips.Length == 0) return;
            Play(clips[Random.Range(0, clips.Length)], volume);
        }

        private void PlayClip(AudioClip clip, float volume)
        {
            AudioSource source = sources[nextSource];
            nextSource = (nextSource + 1) % sources.Length;

            source.clip = clip;
            source.volume = volume * masterVolume;
            source.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
            source.Play();
        }
    }
}
