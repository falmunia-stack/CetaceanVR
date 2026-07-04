#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace CetaceanVR.EditorTools
{
    public static class CetaceanVROceanBuilder
    {
        [MenuItem("CetaceanVR/Create Ocean Environment")]
        public static void CreateOceanEnvironment()
        {
            GameObject root = new GameObject("CetaceanVR_OceanEnvironment");

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogColor = new Color(0.03f, 0.16f, 0.28f);
            RenderSettings.fogDensity = 0.018f;
            RenderSettings.ambientLight = new Color(0.12f, 0.22f, 0.30f);

            GameObject dome = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            dome.name = "Ocean_Dome";
            dome.transform.SetParent(root.transform);
            dome.transform.position = Vector3.zero;
            dome.transform.localScale = new Vector3(-180f, 180f, 180f);

            Material domeMat = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            domeMat.color = new Color(0.02f, 0.18f, 0.32f);
            dome.GetComponent<Renderer>().sharedMaterial = domeMat;
            Object.DestroyImmediate(dome.GetComponent<Collider>());

            GameObject sun = new GameObject("Underwater_Sun");
            sun.transform.SetParent(root.transform);
            sun.transform.rotation = Quaternion.Euler(55f, -20f, 0f);

            Light light = sun.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.3f;
            light.color = new Color(0.75f, 0.92f, 1f);
            light.shadows = LightShadows.Soft;
            light.shadowStrength = 0.55f;

            GameObject water = GameObject.CreatePrimitive(PrimitiveType.Plane);
            water.name = "Water_Surface_Ceiling";
            water.transform.SetParent(root.transform);
            water.transform.position = new Vector3(0f, 22f, 0f);
            water.transform.rotation = Quaternion.Euler(180f, 0f, 0f);
            water.transform.localScale = new Vector3(150f, 1f, 150f);

            Material waterMat = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            waterMat.color = new Color(0.25f, 0.75f, 1f, 1f);
            water.GetComponent<Renderer>().sharedMaterial = waterMat;
            Object.DestroyImmediate(water.GetComponent<Collider>());

            Debug.Log("CetaceanVR ocean environment created.");
        }
    }
}
#endif