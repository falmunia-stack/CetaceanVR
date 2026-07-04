#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using CetaceanVR.Animals;
using System.IO;

namespace CetaceanVR.EditorTools
{
    public static class AnimalMaterialGenerator
    {
        public static Material Generate(AnimalProfile profile, string outputDir, string materialName)
        {
            if (profile == null)
            {
                Debug.LogError("AnimalMaterialGenerator: profile is null.");
                return null;
            }

            if (!AssetDatabase.IsValidFolder(outputDir))
            {
                Directory.CreateDirectory(outputDir);
                AssetDatabase.Refresh();
            }

            string albedoPath = $"{outputDir}/TX_{materialName}_Albedo.png";
            string normalPath = $"{outputDir}/TX_{materialName}_Normal.png";
            string materialPath = $"{outputDir}/M_{materialName}_Procedural.mat";

            Texture2D albedo = new Texture2D(1024, 512, TextureFormat.RGBA32, true);
            Texture2D normal = new Texture2D(1024, 512, TextureFormat.RGBA32, true, true);

            for (int y = 0; y < albedo.height; y++)
            {
                float v = y / (float)(albedo.height - 1);

                for (int x = 0; x < albedo.width; x++)
                {
                    float u = x / (float)(albedo.width - 1);

                    float largeNoise = Mathf.PerlinNoise(u * 12f, v * 5f);
                    float fineNoise = Mathf.PerlinNoise(u * 70f, v * 28f);

                    float noise =
                        (largeNoise - 0.5f) * profile.skinNoiseStrength +
                        (fineNoise - 0.5f) * profile.skinNoiseStrength * 0.35f;

                    float gradient = Mathf.SmoothStep(0.12f, 0.88f, v);

                    Color c = Color.Lerp(
                        profile.bellyColor,
                        profile.backColor,
                        gradient
                    );

                    c.r += noise;
                    c.g += noise;
                    c.b += noise;
                    c.a = 1f;

                    albedo.SetPixel(x, y, c);

                    float bump = noise * 0.6f;
                    normal.SetPixel(
                        x,
                        y,
                        new Color(0.5f + bump, 0.5f + bump, 1f, 1f)
                    );
                }
            }

            albedo.Apply();
            normal.Apply();

            File.WriteAllBytes(albedoPath, albedo.EncodeToPNG());
            File.WriteAllBytes(normalPath, normal.EncodeToPNG());

            AssetDatabase.Refresh();

            TextureImporter normalImporter =
                AssetImporter.GetAtPath(normalPath) as TextureImporter;

            if (normalImporter != null)
            {
                normalImporter.textureType = TextureImporterType.NormalMap;
                normalImporter.SaveAndReimport();
            }

            Texture2D albedoAsset = AssetDatabase.LoadAssetAtPath<Texture2D>(albedoPath);
            Texture2D normalAsset = AssetDatabase.LoadAssetAtPath<Texture2D>(normalPath);

            Material mat = AssetDatabase.LoadAssetAtPath<Material>(materialPath);

            if (mat == null)
            {
                mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(mat, materialPath);
            }

            mat.name = $"M_{materialName}_Procedural";
            mat.SetTexture("_BaseMap", albedoAsset);
            mat.SetTexture("_BumpMap", normalAsset);
            mat.SetFloat("_BumpScale", 0.22f);
            mat.SetFloat("_Metallic", 0f);
            mat.SetFloat("_Smoothness", profile.smoothness);

            EditorUtility.SetDirty(mat);
            AssetDatabase.SaveAssets();

            Debug.Log($"Procedural material generated: {materialPath}");

            return mat;
        }
    }
}
#endif