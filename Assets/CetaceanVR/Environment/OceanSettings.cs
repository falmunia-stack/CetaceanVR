using UnityEngine;

namespace CetaceanVR.Environment
{
    [CreateAssetMenu(
        fileName = "OceanSettings",
        menuName = "CetaceanVR/Settings/Ocean Settings")]
    public class OceanSettings : ScriptableObject
    {
        [Header("Fog")]
        public Color fogColor = new Color(0.03f, 0.17f, 0.30f);

        [Range(0.001f,0.05f)]
        public float fogDensity = 0.02f;

        [Header("Ambient")]

        public Color ambientColor =
            new Color(0.12f,0.24f,0.34f);

        [Range(0,3)]
        public float ambientIntensity = 1.0f;

        [Header("Sun")]

        public Color sunColor =
            new Color(0.72f,0.92f,1f);

        [Range(0,5)]
        public float sunIntensity = 1.5f;

        [Header("Caustics")]

        public float causticsSpeed = 0.03f;

        public float causticsStrength = 0.3f;

        public Vector2 causticsTiling =
            new Vector2(20,20);

        [Header("Particles")]

        public int particleCount = 800;
    }
}