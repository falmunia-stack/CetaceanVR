using UnityEngine;

namespace CetaceanVR.Animals
{
    [DisallowMultipleComponent]
    public class AnimalManager : MonoBehaviour
    {
        [Header("Configuration")]
        public AnimalProfile profile;

        [Header("References")]
        public Renderer[] renderers;
        public Animator animator;
        public AudioSource audioSource;

        public void ApplyProfile()
        {
            if (profile == null)
            {
                Debug.LogWarning($"{name}: Animal Profile not assigned.");
                return;
            }

            Debug.Log($"Applying profile: {profile.commonName}");

            foreach (Renderer r in renderers)
            {
                if (r == null) continue;

                foreach (Material m in r.sharedMaterials)
                {
                    if (m == null) continue;

                    if (m.HasProperty("_BaseColor"))
                        m.SetColor("_BaseColor", profile.backColor);

                    if (m.HasProperty("_Smoothness"))
                        m.SetFloat("_Smoothness", profile.smoothness);
                }
            }
        }

        private void Awake()
        {
            ApplyProfile();
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (!Application.isPlaying)
                ApplyProfile();
        }
#endif
    }
}