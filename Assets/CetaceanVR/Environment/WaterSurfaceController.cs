using UnityEngine;

namespace CetaceanVR.Environment
{
    [ExecuteAlways]
    [RequireComponent(typeof(Renderer))]
    public class WaterSurfaceController : MonoBehaviour
    {
        public OceanSettings settings;
        public Transform viewer;

        Renderer rend;
        Material mat;
        Vector2 offset;

        void OnEnable()
        {
            rend = GetComponent<Renderer>();
            mat = rend.sharedMaterial;
        }

        void Update()
        {
            if (settings == null || mat == null) return;

            offset += Vector2.one * settings.surfaceWaveSpeed * Time.deltaTime;

            mat.color = settings.surfaceColor;
            mat.mainTextureOffset = offset;
            mat.mainTextureScale = Vector2.one * settings.surfaceWaveScale;

            if (viewer != null)
            {
                Vector3 p = transform.position;
                p.x = viewer.position.x;
                p.z = viewer.position.z;
                transform.position = p;
            }
        }
    }
}