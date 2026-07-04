using UnityEngine;

namespace CetaceanVR.Core
{
    [CreateAssetMenu(
        fileName = "CetaceanSettings",
        menuName = "CetaceanVR/Settings/Cetacean Settings")]
    public class CetaceanSettings : ScriptableObject
    {
        [Header("General")]

        public string projectName = "CetaceanVR";

        public string version = "0.1";

        [Header("XR")]

        public bool targetQuest3 = true;

        public int targetFPS = 90;

        [Header("Environment")]

        public Color waterColor =
            new Color(0.02f,0.17f,0.30f);

        public float fogDensity = 0.02f;

        public float ambientIntensity = 0.2f;
    }
}