using UnityEngine;

namespace CetaceanVR.Environment
{
    [ExecuteAlways]
    [RequireComponent(typeof(Renderer))]
    public class UnderwaterSurfaceFX : MonoBehaviour
    {
        [Header("Follow camera")]
        public Transform viewer;
        public float heightAboveViewer = 8f;

        [Header("Surface visual")]
        public Material surfaceMaterial;
        public Texture2D causticsTexture;

        public Color surfaceColor = new Color(0.75f, 0.95f, 1.0f, 0.45f);
        public Vector2 tiling = new Vector2(6f, 6f);
        public Vector2 scrollA = new Vector2(0.015f, 0.008f);

        [Header("Surface wave")]
        public float waveAmplitude = 0.15f;
        public float waveSpeed = 0.25f;

        [Header("Motion")]
        public float slowRotationSpeed = 0.6f;

        Renderer rend;
        Vector2 offset;

        void OnEnable()
        {
            rend = GetComponent<Renderer>();

            if (surfaceMaterial != null)
                rend.sharedMaterial = surfaceMaterial;
        }

        void Update()
        {
            FollowViewer();
            AnimateMaterial();
        }

        void FollowViewer()
        {
            if (viewer == null)
                return;

            float wave = Mathf.Sin(Time.time * waveSpeed) * waveAmplitude;

            transform.position = new Vector3(
                viewer.position.x,
                viewer.position.y + heightAboveViewer + wave,
                viewer.position.z
            );

            transform.rotation = Quaternion.Euler(180f, 0f, 0f);
            transform.Rotate(Vector3.up, Time.time * slowRotationSpeed, Space.World);
        }

        void AnimateMaterial()
        {
            if (rend == null || rend.sharedMaterial == null)
                return;

            Material mat = rend.sharedMaterial;

            offset += scrollA * Time.deltaTime;

            mat.color = surfaceColor;
            mat.mainTexture = causticsTexture;
            mat.mainTextureScale = tiling;
            mat.mainTextureOffset = offset;

            mat.EnableKeyword("_EMISSION");

            if (mat.HasProperty("_BaseColor"))
                mat.SetColor("_BaseColor", surfaceColor);

            if (mat.HasProperty("_MainTex"))
                mat.SetTexture("_MainTex", causticsTexture);

            if (mat.HasProperty("_EmissionColor"))
                mat.SetColor("_EmissionColor", surfaceColor * 0.35f);
        }
    }
}