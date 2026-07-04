#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using CetaceanVR.Animals;
using System.IO;

namespace CetaceanVR.EditorTools
{
    public static class AnimalPreparationTool
    {
        [MenuItem("CetaceanVR/Animals/Prepare Selected Animal")]
        public static void PrepareSelectedAnimal()
        {
            GameObject selected = Selection.activeGameObject;

            if (selected == null)
            {
                Debug.LogError("Select an animal GameObject in the Hierarchy first.");
                return;
            }

            string animalName = selected.name.Replace("(Clone)", "").Trim();
            string animalFolder = FindAnimalFolder(selected);

            if (string.IsNullOrEmpty(animalFolder))
            {
                Debug.LogError("Cannot determine animal folder.");
                return;
            }

            AnimalManager manager = selected.GetComponent<AnimalManager>();
            if (manager == null)
                manager = selected.AddComponent<AnimalManager>();

            manager.renderers = selected.GetComponentsInChildren<Renderer>(true);
            manager.animator = selected.GetComponentInChildren<Animator>(true);

            AudioSource audio = selected.GetComponent<AudioSource>();
            if (audio == null)
                audio = selected.AddComponent<AudioSource>();

            audio.spatialBlend = 1f;
            audio.playOnAwake = false;
            audio.loop = false;
            manager.audioSource = audio;

            string profilePath = FindFirstAnimalProfile(animalFolder);

            if (!string.IsNullOrEmpty(profilePath))
            {
                manager.profile = AssetDatabase.LoadAssetAtPath<AnimalProfile>(profilePath);
                manager.ApplyProfile();

                string materialDir = Path.Combine(animalFolder, "Materials").Replace("\\", "/");

                Material generatedMaterial = AnimalMaterialGenerator.Generate(
                    manager.profile,
                    materialDir,
                    animalName
                );

                if (generatedMaterial != null)
                    AssignMaterialToRenderers(manager.renderers, generatedMaterial);

                AnimalSwimController swim = selected.GetComponent<AnimalSwimController>();
                if (swim == null)
                    swim = selected.AddComponent<AnimalSwimController>();

                swim.profile = manager.profile;
                swim.viewer = FindViewerTransform();
                swim.orbitRadius = 12f;
                swim.orbitHeight = 0f;
                swim.orbitViewer = true;
            }
            else
            {
                Debug.LogWarning($"No AnimalProfile found in {animalFolder}/Config.");
            }

            string prefabDir = Path.Combine(animalFolder, "Prefabs").Replace("\\", "/");

            if (!AssetDatabase.IsValidFolder(prefabDir))
                AssetDatabase.CreateFolder(animalFolder, "Prefabs");

            string prefabPath = Path.Combine(prefabDir, animalName + "_Prepared.prefab").Replace("\\", "/");

            PrefabUtility.SaveAsPrefabAssetAndConnect(
                selected,
                prefabPath,
                InteractionMode.UserAction
            );

            Debug.Log($"Animal prepared and prefab saved: {prefabPath}");
        }

        private static Transform FindViewerTransform()
        {
            Camera mainCamera = Camera.main;

            if (mainCamera != null)
                return mainCamera.transform;

            GameObject xrOrigin = GameObject.Find("XR Origin (VR)");

            if (xrOrigin != null)
                return xrOrigin.transform;

            return null;
        }

        private static void AssignMaterialToRenderers(Renderer[] renderers, Material material)
        {
            foreach (Renderer renderer in renderers)
            {
                if (renderer == null)
                    continue;

                Material[] mats = renderer.sharedMaterials;

                for (int i = 0; i < mats.Length; i++)
                    mats[i] = material;

                renderer.sharedMaterials = mats;
            }
        }

        private static string FindFirstAnimalProfile(string animalFolder)
        {
            string configFolder = Path.Combine(animalFolder, "Config").Replace("\\", "/");

            string[] guids = AssetDatabase.FindAssets(
                "t:AnimalProfile",
                new[] { configFolder }
            );

            if (guids.Length == 0)
                return null;

            return AssetDatabase.GUIDToAssetPath(guids[0]);
        }

        private static string FindAnimalFolder(GameObject selected)
        {
            Object source = PrefabUtility.GetCorrespondingObjectFromSource(selected);
            string assetPath = AssetDatabase.GetAssetPath(source);

            if (string.IsNullOrEmpty(assetPath))
            {
                Renderer renderer = selected.GetComponentInChildren<Renderer>(true);

                if (renderer != null && renderer.sharedMaterial != null)
                {
                    string materialPath = AssetDatabase.GetAssetPath(renderer.sharedMaterial);

                    if (!string.IsNullOrEmpty(materialPath))
                    {
                        string materialDir = Path.GetDirectoryName(materialPath).Replace("\\", "/");
                        return FindSpeciesRootFromPath(materialDir);
                    }
                }

                return "Assets/CetaceanVR/Animals/SpermWhale";
            }

            string dir = Path.GetDirectoryName(assetPath).Replace("\\", "/");
            return FindSpeciesRootFromPath(dir);
        }

        private static string FindSpeciesRootFromPath(string path)
        {
            string normalized = path.Replace("\\", "/");

            string marker = "Assets/CetaceanVR/Animals/";
            int index = normalized.IndexOf(marker);

            if (index < 0)
                return "Assets/CetaceanVR/Animals";

            string remainder = normalized.Substring(index + marker.Length);
            string[] parts = remainder.Split('/');

            if (parts.Length == 0 || string.IsNullOrEmpty(parts[0]))
                return "Assets/CetaceanVR/Animals";

            return marker + parts[0];
        }
    }
}
#endif