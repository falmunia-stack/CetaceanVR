using UnityEngine;

namespace CetaceanVR.Animals
{
    [CreateAssetMenu(
        fileName = "AnimalProfile",
        menuName = "CetaceanVR/Animals/Animal Profile")]
    public class AnimalProfile : ScriptableObject
    {
        [Header("Taxonomy")]
        public string commonName = "Sperm Whale";
        public string scientificName = "Physeter macrocephalus";

        [Header("Scale")]
        public float expectedAdultLengthMeters = 16f;

        [Header("Movement")]
        public float swimSpeed = 0.6f;
        public float turnSpeed = 0.25f;
        public float verticalAmplitude = 0.35f;
        public float verticalFrequency = 0.25f;

        [Header("Procedural material")]
        public Color backColor = new Color(0.02f, 0.03f, 0.035f);
        public Color bellyColor = new Color(0.22f, 0.25f, 0.26f);
        public float skinNoiseStrength = 0.08f;
        public float smoothness = 0.08f;

        [Header("Audio")]
        public AudioClip[] vocalizations;
        public float minVocalizationInterval = 4f;
        public float maxVocalizationInterval = 6f;

        [Header("Metadata")]
        [TextArea(3, 8)]
        public string educationalDescription;
    }
}