using UnityEngine;

namespace CetaceanVR.Animals
{
    [DisallowMultipleComponent]
    public class AnimalSwimController : MonoBehaviour
    {
        public AnimalProfile profile;

        [Header("Encounter")]
        public Transform viewer;

        [Header("Orbit")]
        public float orbitRadius = 18f;
        public float orbitHeight = -1.5f;
        public bool orbitViewer = true;

        [Header("Organic path")]
        public float radiusVariation = 4f;
        public float depthVariation = 1.2f;

        [Header("Steering")]
        public float turnSpeed = 0.45f;
        public float waypointReachDistance = 2.5f;
        public float lookAheadAngle = 0.35f;

        [Header("Body motion")]
        public float rollAmount = 1.2f;
        public float pitchAmount = 0.6f;

        float angle;
        float noiseSeed;
        Vector3 currentTarget;

        void Start()
        {
            noiseSeed = Random.value * 100f;

            if (viewer != null)
            {
                angle = Random.value * Mathf.PI * 2f;
                currentTarget = GetPoint(angle);
                transform.position = GetPoint(angle - 0.25f);
                transform.LookAt(currentTarget, Vector3.up);
            }
        }

        void Update()
        {
            if (profile == null || viewer == null || !orbitViewer)
                return;

            MoveForwardNaturally();
        }

        void MoveForwardNaturally()
        {
            if (Vector3.Distance(transform.position, currentTarget) < waypointReachDistance)
            {
                angle += lookAheadAngle;
                currentTarget = GetPoint(angle);
            }

            Vector3 desiredDirection = (currentTarget - transform.position).normalized;

            if (desiredDirection.sqrMagnitude > 0.01f)
            {
                Quaternion desiredRotation = Quaternion.LookRotation(desiredDirection, Vector3.up);

                float roll = Mathf.Sin(Time.time * 0.25f) * rollAmount;
                float pitch = Mathf.Sin(Time.time * 0.18f) * pitchAmount;

                desiredRotation *= Quaternion.Euler(pitch, 0f, roll);

                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    desiredRotation,
                    Time.deltaTime * turnSpeed
                );
            }

            transform.position += transform.forward * profile.swimSpeed * Time.deltaTime;
        }

        Vector3 GetPoint(float a)
        {
            float radiusNoise = Mathf.PerlinNoise(noiseSeed, a * 0.35f);
            float depthNoise = Mathf.PerlinNoise(noiseSeed + 50f, a * 0.5f);

            float radius = orbitRadius + (radiusNoise - 0.5f) * radiusVariation;
            float y = viewer.position.y + orbitHeight + (depthNoise - 0.5f) * depthVariation;

            return viewer.position + new Vector3(
                Mathf.Cos(a) * radius,
                y,
                Mathf.Sin(a * 0.9f) * radius
            );
        }
    }
}