using UnityEngine;

namespace CetaceanVR.Environment
{
    [ExecuteAlways]
    [RequireComponent(typeof(ParticleSystem))]
    public class SuspendedParticles : MonoBehaviour
    {
        public Transform viewer;

        [Header("Particles")]
        public int maxParticles = 1200;
        public float radius = 18f;
        public float verticalRange = 10f;

        public float startSize = 0.025f;
        public float speed = 0.015f;
        public Color color = new Color(0.78f, 0.9f, 1f, 0.18f);

        ParticleSystem ps;

        void OnEnable()
        {
            ps = GetComponent<ParticleSystem>();
            Configure();
        }

        void Update()
        {
            if (viewer != null)
                transform.position = viewer.position;

            Configure();
        }

        void Configure()
        {
            if (ps == null) return;

            var main = ps.main;
            main.maxParticles = maxParticles;
            main.startLifetime = 90f;
            main.startSpeed = speed;
            main.startSize = startSize;
            main.startColor = color;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.playOnAwake = true;
            main.loop = true;

            var emission = ps.emission;
            emission.rateOverTime = maxParticles / 90f;

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(radius * 2f, verticalRange, radius * 2f);

            var velocity = ps.velocityOverLifetime;
            velocity.enabled = true;
            velocity.space = ParticleSystemSimulationSpace.World;
            velocity.x = new ParticleSystem.MinMaxCurve(-0.01f, 0.01f);
            velocity.y = new ParticleSystem.MinMaxCurve(-0.005f, 0.008f);
            velocity.z = new ParticleSystem.MinMaxCurve(-0.01f, 0.01f);

            if (!ps.isPlaying)
                ps.Play();
        }
    }
}