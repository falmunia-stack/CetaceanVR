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
        public float orbitRadius = 20f;
        public float orbitHeight = -2f;
        public bool orbitViewer = true;

        [Header("Organic path")]
        public float radiusVariation = 4f;
        public float depthVariation = 1f;

        [Header("Steering")]
        public float turnSpeed = 0.28f;
        public float waypointReachDistance = 5f;
        public float angleStep = 0.55f;
        public float minimumTargetDistance = 8f;

        [Header("Body motion")]
        public float rollAmount = 0.7f;
        public float pitchAmount = 0.35f;

        float angle;
        float noiseSeed;
        Vector3 currentTarget;

        void Start()
        {
            noiseSeed = Random.value * 100f;

            if (viewer == null)
                return;

            angle = Random.value * Mathf.PI * 2f;
            currentTarget = GetPoint(angle);

            transform.position = GetPoint(angle - 0.35f);
            transform.rotation = Quaternion.LookRotation(
                (currentTarget - transform.position).normalized,
                Vector3.up
            );
        }

        void Update()
        {
            if (profile == null || viewer == null || !orbitViewer)
                return;

            MoveForwardNaturally();
        }

        void MoveForwardNaturally()
        {
            float distanceToTarget = Vector3.Distance(transform.position, currentTarget);

            if (distanceToTarget < waypointReachDistance ||
                Vector3.Dot(transform.forward, (currentTarget - transform.position).normalized) < 0.15f)
            {
                AdvanceTarget();
            }

            Vector3 desiredDirection = (currentTarget - transform.position).normalized;

            Quaternion desiredRotation = Quaternion.LookRotation(desiredDirection, Vector3.up);

            float roll = Mathf.Sin(Time.time * 0.22f) * rollAmount;
            float pitch = Mathf.Sin(Time.time * 0.16f) * pitchAmount;

            desiredRotation *= Quaternion.Euler(pitch, 0f, roll);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                desiredRotation,
                Time.deltaTime * turnSpeed
            );

            transform.position += transform.forward * profile.swimSpeed * Time.deltaTime;
        }

        void AdvanceTarget()
        {
            int safety = 0;

            do
            {
                angle += angleStep;
                currentTarget = GetPoint(angle);
                safety++;
            }
            while (
                Vector3.Distance(transform.position, currentTarget) < minimumTargetDistance &&
                safety < 8
            );
        }

        Vector3 GetPoint(float a)
        {
            float radiusNoise = Mathf.PerlinNoise(noiseSeed, a * 0.35f);
            float depthNoise = Mathf.PerlinNoise(noiseSeed + 50f, a * 0.45f);

            float radius = orbitRadius + (radiusNoise - 0.5f) * radiusVariation;
            float y = viewer.position.y + orbitHeight + (depthNoise - 0.5f) * depthVariation;

            return viewer.position + new Vector3(
                Mathf.Cos(a) * radius,
                y,
                Mathf.Sin(a * 0.92f) * radius
            );
        }
    }
}