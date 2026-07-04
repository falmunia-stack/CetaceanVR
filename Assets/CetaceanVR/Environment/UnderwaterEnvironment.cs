using UnityEngine;

namespace CetaceanVR.Environment
{
    [ExecuteAlways]
    public class UnderwaterEnvironment : MonoBehaviour
    {
        [Header("Fog")]
        public Color fogColor = new Color(0.025f, 0.16f, 0.28f);
        [Range(0.001f, 0.05f)]
        public float fogDensity = 0.018f;

        [Header("Ambient light")]
        public Color ambientColor = new Color(0.10f, 0.22f, 0.30f);
        [Range(0f, 1f)]
        public float reflectionIntensity = 0.12f;

        [Header("Sun")]
        public Light underwaterSun;
        public Color sunColor = new Color(0.72f, 0.92f, 1f);
        [Range(0f, 3f)]
        public float sunIntensity = 1.25f;
        [Range(0f, 1f)]
        public float shadowStrength = 0.55f;

        [Header("Slow light movement")]
        public bool animateLight = true;
        public float movementSpeed = 0.15f;
        public float movementAmplitude = 3f;

        private Quaternion initialSunRotation;

        private void OnEnable()
        {
            if (underwaterSun != null)
                initialSunRotation = underwaterSun.transform.rotation;

            ApplySettings();
        }

        private void Update()
        {
            ApplySettings();

            if (animateLight && underwaterSun != null)
            {
                float sway = Mathf.Sin(Time.time * movementSpeed) * movementAmplitude;
                underwaterSun.transform.rotation = initialSunRotation * Quaternion.Euler(sway, sway * 0.5f, 0f);
            }
        }

        private void ApplySettings()
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogColor = fogColor;
            RenderSettings.fogDensity = fogDensity;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = ambientColor;
            RenderSettings.reflectionIntensity = reflectionIntensity;

            if (underwaterSun != null)
            {
                underwaterSun.color = sunColor;
                underwaterSun.intensity = sunIntensity;
                underwaterSun.shadows = LightShadows.Soft;
                underwaterSun.shadowStrength = shadowStrength;
            }
        }
    }
}