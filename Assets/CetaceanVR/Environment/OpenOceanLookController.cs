using UnityEngine;

namespace CetaceanVR.Environment
{
    [ExecuteAlways]
    public class OpenOceanLookController : MonoBehaviour
    {
        [Header("Camera")]
        public Camera targetCamera;
        public Color cameraBackground = new Color(0.015f, 0.10f, 0.18f, 1f);

        [Header("Fog")]
        public Color fogColor = new Color(0.02f, 0.14f, 0.25f, 1f);
        [Range(0.001f, 0.08f)]
        public float fogDensity = 0.032f;

        [Header("Ambient")]
        public Color ambientColor = new Color(0.035f, 0.11f, 0.18f, 1f);
        [Range(0f, 2f)]
        public float ambientIntensity = 0.75f;

        [Header("Sun")]
        public Light underwaterSun;
        public Color sunColor = new Color(0.70f, 0.86f, 1f, 1f);
        [Range(0f, 3f)]
        public float sunIntensity = 0.55f;
        public Vector3 sunRotation = new Vector3(55f, -25f, 0f);

        [Header("Open Water")]
        public Renderer oceanDomeRenderer;
        public Color domeColor = new Color(0.012f, 0.09f, 0.16f, 1f);

        [Header("Surface Plane")]
        public Renderer waterSurfaceRenderer;
        public bool hideWaterSurfacePlane = true;
        public Color surfaceColor = new Color(0.18f, 0.55f, 0.72f, 0.08f);

        void OnEnable()
        {
            ApplyLook();
        }

        void Update()
        {
            ApplyLook();
        }

        void ApplyLook()
        {
            ApplyCamera();
            ApplyFog();
            ApplyAmbient();
            ApplySun();
            ApplyOceanDome();
            ApplySurface();
        }

        void ApplyCamera()
        {
            if (targetCamera == null)
                return;

            targetCamera.clearFlags = CameraClearFlags.SolidColor;
            targetCamera.backgroundColor = cameraBackground;
        }

        void ApplyFog()
        {
            RenderSettings.skybox = null;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogColor = fogColor;
            RenderSettings.fogDensity = fogDensity;
        }

        void ApplyAmbient()
        {
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = ambientColor * ambientIntensity;
            RenderSettings.reflectionIntensity = 0.03f;
        }

        void ApplySun()
        {
            if (underwaterSun == null)
                return;

            underwaterSun.color = sunColor;
            underwaterSun.intensity = sunIntensity;
            underwaterSun.transform.rotation = Quaternion.Euler(sunRotation);
            underwaterSun.shadows = LightShadows.Soft;
            underwaterSun.shadowStrength = 0.25f;
        }

        void ApplyOceanDome()
        {
            if (oceanDomeRenderer == null || oceanDomeRenderer.sharedMaterial == null)
                return;

            oceanDomeRenderer.enabled = true;

            Material mat = oceanDomeRenderer.sharedMaterial;
            mat.color = domeColor;

            if (mat.HasProperty("_BaseColor"))
                mat.SetColor("_BaseColor", domeColor);
        }

        void ApplySurface()
        {
            if (waterSurfaceRenderer == null)
                return;

            waterSurfaceRenderer.enabled = !hideWaterSurfacePlane;

            if (hideWaterSurfacePlane || waterSurfaceRenderer.sharedMaterial == null)
                return;

            Material mat = waterSurfaceRenderer.sharedMaterial;
            mat.color = surfaceColor;

            if (mat.HasProperty("_BaseColor"))
                mat.SetColor("_BaseColor", surfaceColor);
        }
    }
}