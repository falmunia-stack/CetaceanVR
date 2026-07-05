using UnityEngine;

namespace CetaceanVR.Environment
{
    [ExecuteAlways]
    public class OceanManager : MonoBehaviour
    {
        public OceanSettings settings;
        public Light sun;

        void OnEnable() => ApplySettings();
        void Update() => ApplySettings();

        void ApplySettings()
        {
            if (settings == null) return;

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogColor = settings.fogColor;
            RenderSettings.fogDensity = settings.fogDensity;

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = settings.ambientColor * settings.ambientIntensity;
            RenderSettings.reflectionIntensity = 0.08f;

            if (sun != null)
            {
                sun.color = settings.sunColor;
                sun.intensity = settings.sunIntensity;
                sun.shadows = LightShadows.Soft;
                sun.shadowStrength = 0.45f;
                sun.transform.rotation = Quaternion.Euler(settings.sunRotation);
            }
        }
    }
}