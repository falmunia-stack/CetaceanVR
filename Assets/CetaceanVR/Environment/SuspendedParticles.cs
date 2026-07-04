using UnityEngine;

namespace CetaceanVR.Environment
{
    [ExecuteAlways]
    public class SuspendedParticles : MonoBehaviour
    {
        public int particleCount = 350;
        public float areaSize = 35f;
        public float areaHeight = 18f;
        public float particleSize = 0.035f;
        public Color particleColor = new Color(0.75f, 0.95f, 1f, 0.18f);

        private ParticleSystem ps;
        private Material particleMaterial;

        private void OnEnable()
        {
            Setup();
        }

        private void Setup()
        {
            ps = GetComponent<ParticleSystem>();
            if (ps == null) ps = gameObject.AddComponent<ParticleSystem>();

            var main = ps.main;
            main.loop = true;
            main.startLifetime = 60f;
            main.startSpeed = 0.015f;
            main.startSize = particleSize;
            main.startColor = particleColor;
            main.maxParticles = particleCount;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = ps.emission;
            emission.rateOverTime = particleCount / 20f;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(areaSize, areaHeight, areaSize);

            var renderer = ps.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Billboard;

            if (particleMaterial == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
                if (shader == null)
                    shader = Shader.Find("Universal Render Pipeline/Unlit");

                particleMaterial = new Material(shader);
                particleMaterial.name = "M_SuspendedParticles_Runtime";
                particleMaterial.color = particleColor;
            }

            renderer.sharedMaterial = particleMaterial;
        }
    }
}