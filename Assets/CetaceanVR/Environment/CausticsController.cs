using UnityEngine;

namespace CetaceanVR.Environment
{
    [ExecuteAlways]
    public class CausticsController : MonoBehaviour
    {
        public OceanSettings settings;
        public Renderer targetRenderer;
        public Material causticsMaterial;

        Vector2 offset;

        void OnEnable() => Apply();

        void Update()
        {
            if (settings == null || causticsMaterial == null) return;

            offset += Vector2.one * settings.causticsSpeed * Time.deltaTime;
            Apply();
        }

        void Apply()
        {
            if (targetRenderer != null && causticsMaterial != null)
                targetRenderer.sharedMaterial = causticsMaterial;

            if (settings == null || causticsMaterial == null) return;

            causticsMaterial.mainTextureScale = settings.causticsTiling;
            causticsMaterial.mainTextureOffset = offset;

            Color c = causticsMaterial.color;
            c.a = settings.causticsStrength;
            causticsMaterial.color = c;
        }
    }
}