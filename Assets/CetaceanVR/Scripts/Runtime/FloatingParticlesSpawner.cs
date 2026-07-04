using UnityEngine;

namespace CetaceanVR.Runtime
{
    public class FloatingParticlesSpawner : MonoBehaviour
    {
        public int maxParticles = 250;
        public float radius = 25f;

        private void Start()
        {
            ParticleSystem ps = gameObject.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.maxParticles = maxParticles;
            main.startLifetime = 35f;
            main.startSpeed = 0.03f;
            main.startSize = 0.035f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.loop = true;

            var emission = ps.emission;
            emission.rateOverTime = 8f;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = radius;

            var color = ps.colorOverLifetime;
            color.enabled = true;
            Gradient gradient = new Gradient();
            gradient.SetKeys(
                new[] { new GradientColorKey(new Color(0.65f, 0.9f, 1f), 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0.0f, 0f), new GradientAlphaKey(0.18f, 0.25f), new GradientAlphaKey(0.0f, 1f) }
            );
            color.color = gradient;
        }
    }
}
