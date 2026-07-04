using UnityEngine;
using System.Collections;

namespace CetaceanVR.Runtime
{
    [RequireComponent(typeof(AudioSource))]
    public class RandomCodaPlayer : MonoBehaviour
    {
        public float minInterval = 4f;
        public float maxInterval = 5f;
        public AudioClip[] clips;

        private AudioSource source;

        private void Awake()
        {
            source = GetComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = false;
            source.spatialBlend = 1f;
        }

        private void Start()
        {
            StartCoroutine(Loop());
        }

        private IEnumerator Loop()
        {
            while (true)
            {
                yield return new WaitForSeconds(Random.Range(minInterval, maxInterval));
                if (clips != null && clips.Length > 0)
                {
                    source.clip = clips[Random.Range(0, clips.Length)];
                }
                if (source.clip != null) source.Play();
            }
        }
    }
}
