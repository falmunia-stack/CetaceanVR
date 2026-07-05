using UnityEngine;

namespace CetaceanVR.Environment
{
    [ExecuteAlways]
    public class LightShaftsController : MonoBehaviour
    {
        [Header("Follow camera")]
        public Transform viewer;
        public float heightAboveViewer = 7.5f;

        [Header("Shafts")]
        public int shaftCount = 8;
        public float radius = 12f;
        public float shaftHeight = 14f;
        public float topWidth = 3f;
        public float bottomWidth = 0.5f;

        [Header("Visual")]
        public Color shaftColor = new Color(0.75f, 0.95f, 1f, 0.035f);
        public float fadeSpeed = 0.2f;
        public float driftSpeed = 0.04f;
        public float rotationSpeed = 0.4f;

        Material shaftMaterial;
        Transform[] shafts;
        float[] phase;

        void OnEnable()
        {
            BuildShafts();
        }

        void Update()
        {
            if (shafts == null || shafts.Length != shaftCount)
                BuildShafts();

            FollowViewer();
            AnimateShafts();
        }

        void BuildShafts()
        {
            ClearChildren();

            shafts = new Transform[shaftCount];
            phase = new float[shaftCount];

            shaftMaterial = CreateTransparentMaterial();

            for (int i = 0; i < shaftCount; i++)
            {
                GameObject shaft = new GameObject("LightShaft_" + i.ToString("00"));
                shaft.transform.SetParent(transform, false);

                MeshFilter mf = shaft.AddComponent<MeshFilter>();
                MeshRenderer mr = shaft.AddComponent<MeshRenderer>();

                mf.sharedMesh = CreateShaftMesh();
                mr.sharedMaterial = shaftMaterial;
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                mr.receiveShadows = false;

                float angle = (Mathf.PI * 2f / shaftCount) * i;
                float dist = Random.Range(radius * 0.25f, radius);

                shaft.transform.localPosition = new Vector3(
                    Mathf.Cos(angle) * dist,
                    -shaftHeight * 0.5f,
                    Mathf.Sin(angle) * dist
                );

                shaft.transform.localRotation = Quaternion.Euler(
                    Random.Range(-6f, 6f),
                    Random.Range(0f, 360f),
                    Random.Range(-3f, 3f)
                );

                shafts[i] = shaft.transform;
                phase[i] = Random.Range(0f, 100f);
            }
        }

        Mesh CreateShaftMesh()
        {
            Mesh mesh = new Mesh();
            mesh.name = "LightShaftSoftTriangle";

            Vector3[] vertices =
            {
                new Vector3(-topWidth * 0.5f, 0f, 0f),
                new Vector3( topWidth * 0.5f, 0f, 0f),
                new Vector3( bottomWidth * 0.5f, -shaftHeight, 0f),
                new Vector3(-bottomWidth * 0.5f, -shaftHeight, 0f)
            };

            Color clear = new Color(1f, 1f, 1f, 0f);
            Color visible = Color.white;

            Color[] colors =
            {
                visible,
                visible,
                clear,
                clear
            };

            int[] triangles =
            {
                0, 1, 2,
                0, 2, 3
            };

            Vector2[] uv =
            {
                new Vector2(0f, 1f),
                new Vector2(1f, 1f),
                new Vector2(1f, 0f),
                new Vector2(0f, 0f)
            };

            mesh.vertices = vertices;
            mesh.colors = colors;
            mesh.triangles = triangles;
            mesh.uv = uv;
            mesh.RecalculateBounds();

            return mesh;
        }

        Material CreateTransparentMaterial()
        {
            Material mat = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            mat.name = "M_Runtime_Soft_LightShaft";
            mat.SetColor("_BaseColor", shaftColor);

            mat.SetFloat("_Surface", 1f);
            mat.SetFloat("_Blend", 0f);
            mat.SetFloat("_ZWrite", 0f);
            mat.SetFloat("_Cull", 0f);
            mat.renderQueue = 3000;

            return mat;
        }

        void FollowViewer()
        {
            if (viewer == null)
                return;

            transform.position = new Vector3(
                viewer.position.x,
                viewer.position.y + heightAboveViewer,
                viewer.position.z
            );
        }

        void AnimateShafts()
        {
            for (int i = 0; i < shafts.Length; i++)
            {
                if (shafts[i] == null)
                    continue;

                float pulse = Mathf.Sin(Time.time * fadeSpeed + phase[i]) * 0.5f + 0.5f;
                float alpha = Mathf.Lerp(0.005f, shaftColor.a, pulse);

                Renderer r = shafts[i].GetComponent<Renderer>();
                if (r != null && r.sharedMaterial != null)
                {
                    Color c = shaftColor;
                    c.a = alpha;
                    r.sharedMaterial.SetColor("_BaseColor", c);
                }

                shafts[i].Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);

                shafts[i].position += new Vector3(
                    Mathf.Sin(Time.time * driftSpeed + phase[i]) * 0.001f,
                    0f,
                    Mathf.Cos(Time.time * driftSpeed + phase[i]) * 0.001f
                );
            }
        }

        void ClearChildren()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                if (Application.isPlaying)
                    Destroy(transform.GetChild(i).gameObject);
                else
                    DestroyImmediate(transform.GetChild(i).gameObject);
            }
        }
    }
}