using UnityEngine;
using CetaceanVR.Animals;
using CetaceanVR.Environment;

namespace CetaceanVR.Core
{
    [CreateAssetMenu(
        fileName = "EncounterProfile",
        menuName = "CetaceanVR/Encounter/Encounter Profile")]
    public class EncounterProfile : ScriptableObject
    {
        [Header("Profiles")]
        public AnimalProfile animalProfile;
        public OceanSettings oceanSettings;

        [Header("Viewer")]
        public Vector3 viewerPosition = Vector3.zero;
        public float viewerHeight = 1.6f;

        [Header("Animal placement")]
        public Vector3 animalStartPosition = new Vector3(0f, 0f, 12f);
        public Vector3 animalStartRotation = new Vector3(0f, 180f, 0f);

        [Header("Encounter feeling")]
        public float initialDistance = 12f;
        public float visibilityDistance = 20f;
        public float encounterDuration = 60f;

        [Header("Environment tuning")]
        public float fogMultiplier = 1f;
        public float causticsMultiplier = 1f;
        public float particleMultiplier = 1f;

        [Header("Audio")]
        public bool enableAnimalAudio = true;
        public bool enableAmbientAudio = true;
    }
}