using UnityEngine;

namespace CetaceanVR.Runtime
{
    public class UnderwaterLightAnimator : MonoBehaviour
    {
        public Light targetLight;
        public float baseIntensity = 1.25f;
        public float variation = 0.15f;
        public float speed = 0.25f;
        public float rotationVariation = 2f;

        private Quaternion baseRotation;

        private void Start()
        {
            if (targetLight == null) targetLight = GetComponent<Light>();
            baseRotation = transform.rotation;
        }

        private void Update()
        {
            float wave = Mathf.Sin(Time.time * speed);
            if (targetLight != null) targetLight.intensity = baseIntensity + wave * variation;
            transform.rotation = baseRotation * Quaternion.Euler(wave * rotationVariation, 0f, 0f);
        }
    }
}
