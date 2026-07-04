using UnityEngine;

namespace CetaceanVR.Environment
{
    [ExecuteAlways]
    public class CausticsController : MonoBehaviour
    {
        public Renderer targetRenderer;
        public Material causticsMaterial;

        [Header("Motion")]
        public Vector2 scrollSpeed = new Vector2(0.015f, 0.01f);
        public Vector2 tiling = new Vector2(20f, 20f);

        [Header("Visibility")]
        [Range(0f, 1f)]
        public float alpha = 0.12f;

        private Vector2 offset;

        private void OnEnable()
        {
            Apply();
        }

        private void Update()
        {
            if (causticsMaterial == null) return;

            offset += scrollSpeed * Time.deltaTime;
            Apply();
        }

        private void Apply()
        {
            if (targetRenderer != null && causticsMaterial != null)
                targetRenderer.sharedMaterial = causticsMaterial;

            if (causticsMaterial == null) return;

            causticsMaterial.mainTextureScale = tiling;
            causticsMaterial.mainTextureOffset = offset;

            Color c = causticsMaterial.color;
            c.a = alpha;
            causticsMaterial.color = c;
        }
    }
}