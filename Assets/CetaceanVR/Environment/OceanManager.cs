using UnityEngine;

namespace CetaceanVR.Environment
{
    [ExecuteAlways]
    public class OceanManager : MonoBehaviour
    {
        public OceanSettings settings;
        public Light sun;

        private void OnEnable()
        {
            ApplySettings();
        }

        private void Update()
        {
            ApplySettings();
        }

        public void ApplySettings()
        {
            if (settings == null)
                return;

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogColor = settings.fogColor;
            RenderSettings.fogDensity = settings.fogDensity;

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight =
                settings.ambientColor * settings.ambientIntensity;

            if (sun != null)
            {
                sun.color = settings.sunColor;
                sun.intensity = settings.sunIntensity;
                sun.shadows = LightShadows.Soft;
            }
        }
    }
}