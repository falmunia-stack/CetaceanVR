using UnityEngine;

namespace CetaceanVR.Audio
{
    [RequireComponent(typeof(AudioSource))]
    public class AnimalSpatialAudioController : MonoBehaviour
    {
        [Header("Audio Clips")]
        public AudioClip[] clips;

        [Header("Playback")]
        public Vector2 intervalRange = new Vector2(3f, 8f);

        [Range(0f, 1f)]
        public float baseVolume = 0.8f;

        [Range(1f, 5f)]
        public float gain = 2f;

        [Range(0f, 0.3f)]
        public float volumeVariation = 0.15f;

        [Range(0f, 0.2f)]
        public float pitchVariation = 0.03f;

        AudioSource source;
        float nextPlayTime;

        void Awake()
        {
            source = GetComponent<AudioSource>();
            ConfigureSource();
            ScheduleNext();
        }

        void Update()
        {
            if (clips == null || clips.Length == 0)
                return;

            if (Time.time >= nextPlayTime && !source.isPlaying)
            {
                PlayRandomClip();
                ScheduleNext();
            }
        }

        void ConfigureSource()
        {
            source.playOnAwake = false;
            source.loop = false;

            source.spatialBlend = 1f;
            source.rolloffMode = AudioRolloffMode.Logarithmic;

            source.minDistance = 3f;
            source.maxDistance = 60f;

            source.dopplerLevel = 0.15f;
            source.spread = 20f;
        }

        void PlayRandomClip()
        {
            AudioClip clip = clips[Random.Range(0, clips.Length)];

            source.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);

            float volume = baseVolume *
                           gain *
                           Random.Range(1f - volumeVariation,
                                        1f + volumeVariation);

            source.PlayOneShot(clip, volume);
        }

        void ScheduleNext()
        {
            nextPlayTime = Time.time +
                           Random.Range(intervalRange.x,
                                        intervalRange.y);
        }
    }
}