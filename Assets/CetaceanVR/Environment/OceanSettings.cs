using UnityEngine;

namespace CetaceanVR.Environment
{
    [CreateAssetMenu(
        fileName = "OceanSettings",
        menuName = "CetaceanVR/Settings/Ocean Settings")]
    public class OceanSettings : ScriptableObject
    {
        [Header("Fog")]
        public Color fogColor = new Color(0.015f, 0.12f, 0.22f);
        [Range(0.001f, 0.05f)] public float fogDensity = 0.018f;

        [Header("Ambient")]
        public Color ambientColor = new Color(0.06f, 0.16f, 0.22f);
        [Range(0f, 2f)] public float ambientIntensity = 0.75f;

        [Header("Sun")]
        public Color sunColor = new Color(0.70f, 0.92f, 1f);
        [Range(0f, 5f)] public float sunIntensity = 1.4f;
        public Vector3 sunRotation = new Vector3(50f, -30f, 0f);

        [Header("Surface")]
        public Color surfaceColor = new Color(0.18f, 0.55f, 0.72f, 0.55f);
        public float surfaceWaveSpeed = 0.12f;
        public float surfaceWaveScale = 0.08f;

        [Header("Caustics")]
        public float causticsSpeed = 0.06f;
        public float causticsStrength = 0.22f;
        public Vector2 causticsTiling = new Vector2(8f, 8f);

        [Header("Light shafts")]
        public float shaftRotationSpeed = 1.5f;
        public float shaftAlpha = 0.18f;
        public Color shaftColor = new Color(0.65f, 0.9f, 1f, 0.18f);
    }
}