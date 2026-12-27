using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

// Membangun dunia pulau langit untuk Level 1 dan Level 2.
// Aman dijalankan ulang: dunia lama dihapus lalu dibuat lagi dari file JSON di folder ini.
public static partial class SkyIslandBuilder
{
    private const string Root = "Assets/SkyIsland";
    private const string Generated = Root + "/Generated";
    private const string MeshFolder = Generated + "/Meshes";
    private const string Level1DataPath = Root + "/Editor/sky_island_level1.json";
    private const string Level2DataPath = Root + "/Editor/sky_island_data.json";
    private const string BigIslandPath = Root + "/Models/floating_island.glb";
    private const string Level1ScenePath = "Assets/Scenes/Level1Scene.unity";
    private const string Level2ScenePath = "Assets/Scenes/Level2Scene.unity";
    private const string TilePrefabPath = "Assets/Prefabs/Grounds/Disco_Floor.prefab";
    private const string BallPrefabPath = "Assets/Prefabs/Obstacles/StoneBall.prefab";
    private const string SignPrefabPath = "Assets/Prefabs/Sign/ArrowSign.prefab";
    private const string WorldName = "SkyIslandWorld";
    private const int PaletteSize = 8;

    [Serializable]
    private class MeshData
    {
        public string name;
        public float[] v;
        public int[] c;
    }

    [Serializable]
    private class ItemData
    {
        public string mesh, grup, collider, tag;
        public float x, y, z, ry, s, sy;
        public int shadow;
    }

    [Serializable]
    private class BigIslandData
    {
        public float x, y, z, ry, s;
    }

    [Serializable]
    private class WorldData
    {
        public int[] palette;
        public MeshData[] meshes;
        public ItemData[] items;
        public BigIslandData[] pulauBesar;
    }

    [MenuItem("Nadanime/Pasang Sky Island (Level 1)")]
    public static void BuildLevel1()
    {
        Build(Level1ScenePath, Level1DataPath, (meshes, worldMaterial) =>
        {
            UpdatePrefabVisual(BallPrefabPath, meshes["L1_Bola"], worldMaterial);
            UpdateSignPrefab();
        });
    }

    [MenuItem("Nadanime/Pasang Sky Island (Level 2)")]
    public static void BuildLevel2()
    {
        Build(Level2ScenePath, Level2DataPath, (meshes, worldMaterial) =>
            UpdatePrefabVisual(TilePrefabPath, meshes["Tile_Langit"], worldMaterial));
    }

    private static bool CanBuild()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("Sky Island", "Hentikan Play Mode dulu, lalu coba lagi.", "OK");
            return false;
        }
        return EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();
    }

    private static void Build(string scenePath, string dataPath, Action<Dictionary<string, Mesh>, Material> updatePrefabs)
    {
        if (!CanBuild())
            return;

        Scene scene = PlaceWorld(scenePath, dataPath, out Dictionary<string, Mesh> meshes, out Material worldMaterial);
        updatePrefabs(meshes, worldMaterial);

        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Selection.activeGameObject = null;
        Debug.Log("Sky Island selesai dipasang di " + scene.name + ".");
    }

    private static Scene PlaceWorld(string scenePath, string dataPath,
        out Dictionary<string, Mesh> meshes, out Material worldMaterial)
    {
        Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        WorldData data = JsonUtility.FromJson<WorldData>(File.ReadAllText(dataPath));

        EnsureFolder(Root, "Generated");
        EnsureFolder(Generated, "Meshes");

        worldMaterial = CreateWorldMaterial(CreatePalette(data.palette));
        Material cloudMaterial = CreateCloudMaterial();
        Material finishMaterial = CreateFinishMaterial();

        // Pohon, batu, awan, dan dekorasi umum lain berasal dari data Level 2.
        meshes = new Dictionary<string, Mesh>();
        if (dataPath != Level2DataPath)
        {
            WorldData shared = JsonUtility.FromJson<WorldData>(File.ReadAllText(Level2DataPath));
            foreach (MeshData meshData in shared.meshes)
                meshes[meshData.name] = CreateMesh(meshData);
        }
        foreach (MeshData meshData in data.meshes)
            meshes[meshData.name] = CreateMesh(meshData);

        foreach (GameObject rootObject in scene.GetRootGameObjects())
        {
            if (rootObject.name == WorldName)
                UnityEngine.Object.DestroyImmediate(rootObject);
        }

        GameObject world = new GameObject(WorldName);
        SceneManager.MoveGameObjectToScene(world, scene);
        PlaceItems(data.items, meshes, worldMaterial, cloudMaterial, world.transform);
        PlaceBigIslands(data.pulauBesar, world.transform);

        UpdateSceneObjects(scene, finishMaterial);
        UpdateSky();
        return scene;
    }

    private static void EnsureFolder(string parent, string child)
    {
        if (!AssetDatabase.IsValidFolder(parent + "/" + child))
            AssetDatabase.CreateFolder(parent, child);
    }

    private static T SaveAsset<T>(T fresh, string path) where T : UnityEngine.Object
    {
        T existing = AssetDatabase.LoadAssetAtPath<T>(path);
        if (existing == null)
        {
            AssetDatabase.CreateAsset(fresh, path);
            return fresh;
        }

        // Isi aset lama ditimpa supaya referensi di scene dan prefab tidak putus.
        fresh.name = existing.name;
        EditorUtility.CopySerialized(fresh, existing);
        EditorUtility.SetDirty(existing);
        UnityEngine.Object.DestroyImmediate(fresh);
        return existing;
    }

    private static Mesh CreateMesh(MeshData data)
    {
        int vertexCount = data.v.Length / 3;
        var vertices = new Vector3[vertexCount];
        var normals = new Vector3[vertexCount];
        var uvs = new Vector2[vertexCount];
        var triangles = new int[vertexCount];

        for (int i = 0; i < vertexCount; i++)
        {
            vertices[i] = new Vector3(data.v[i * 3], data.v[i * 3 + 1], data.v[i * 3 + 2]);
            triangles[i] = i;
        }

        for (int t = 0; t < data.c.Length; t++)
        {
            int a = t * 3;
            Vector3 normal = Vector3.Cross(vertices[a + 1] - vertices[a], vertices[a + 2] - vertices[a]).normalized;
            int color = data.c[t];
            Vector2 uv = new Vector2(
                (color % PaletteSize + 0.5f) / PaletteSize,
                (color / PaletteSize + 0.5f) / PaletteSize);

            for (int k = 0; k < 3; k++)
            {
                normals[a + k] = normal;
                uvs[a + k] = uv;
            }
        }

        Mesh mesh = new Mesh { name = data.name };
        mesh.vertices = vertices;
        mesh.normals = normals;
        mesh.uv = uvs;
        mesh.triangles = triangles;
        mesh.RecalculateBounds();
        return SaveAsset(mesh, MeshFolder + "/" + data.name + ".asset");
    }

    private static Texture2D CreatePalette(int[] rgb)
    {
        var pixels = new Color32[PaletteSize * PaletteSize];
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = i * 3 + 2 < rgb.Length
                ? new Color32((byte)rgb[i * 3], (byte)rgb[i * 3 + 1], (byte)rgb[i * 3 + 2], 255)
                : new Color32(255, 255, 255, 255);
        }
        return CreateTexture(Generated + "/Palette.png", PaletteSize, pixels, TextureWrapMode.Clamp);
    }

    private static Texture2D CreateTexture(string path, int size, Color32[] pixels, TextureWrapMode wrap)
    {
        Texture2D temporary = new Texture2D(size, size, TextureFormat.RGBA32, false);
        temporary.SetPixels32(pixels);
        temporary.Apply();
        File.WriteAllBytes(path, temporary.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(temporary);

        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Default;
        importer.filterMode = FilterMode.Point;
        importer.wrapMode = wrap;
        importer.mipmapEnabled = false;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    private static Material NewMatteMaterial()
    {
        Material material = new Material(Shader.Find("Standard"));
        material.SetFloat("_Glossiness", 0f);
        material.SetFloat("_Metallic", 0f);
        material.SetFloat("_SpecularHighlights", 0f);
        material.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");
        material.SetFloat("_GlossyReflections", 0f);
        material.EnableKeyword("_GLOSSYREFLECTIONS_OFF");
        material.enableInstancing = true;
        return material;
    }

    private static Material CreateWorldMaterial(Texture2D palette)
    {
        Material material = NewMatteMaterial();
        material.mainTexture = palette;
        return SaveAsset(material, Generated + "/M_SkyIsland.mat");
    }

    private static Material CreateCloudMaterial()
    {
        Material material = NewMatteMaterial();
        material.color = new Color(0.95f, 0.97f, 1f);
        material.EnableKeyword("_EMISSION");
        material.SetColor("_EmissionColor", new Color(0.32f, 0.36f, 0.44f));
        material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
        return SaveAsset(material, Generated + "/M_Awan.mat");
    }

    private static Material CreateFinishMaterial()
    {
        Color32 white = new Color32(255, 252, 246, 255);
        Color32 dark = new Color32(58, 50, 62, 255);
        Texture2D checker = CreateTexture(Generated + "/Finish_Checker.png", 2,
            new[] { white, dark, dark, white }, TextureWrapMode.Repeat);

        Material material = NewMatteMaterial();
        material.mainTexture = checker;
        material.mainTextureScale = new Vector2(1f, 10f);
        return SaveAsset(material, Generated + "/M_Finish.mat");
    }

    private static void PlaceItems(ItemData[] items, Dictionary<string, Mesh> meshes,
        Material worldMaterial, Material cloudMaterial, Transform world)
    {
        var groups = new Dictionary<string, Transform>();

        foreach (ItemData item in items)
        {
            if (!groups.TryGetValue(item.grup, out Transform group))
            {
                group = new GameObject(item.grup).transform;
                group.SetParent(world, false);
                groups[item.grup] = group;
            }

            GameObject instance = new GameObject(item.mesh);
            instance.transform.SetParent(group, false);
            instance.transform.localPosition = new Vector3(item.x, item.y, item.z);
            instance.transform.localRotation = Quaternion.Euler(0f, item.ry, 0f);
            instance.transform.localScale = new Vector3(item.s, item.sy, item.s);

            Mesh mesh = meshes[item.mesh];
            instance.AddComponent<MeshFilter>().sharedMesh = mesh;

            bool isCloud = item.mesh.StartsWith("Awan");
            MeshRenderer renderer = instance.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = isCloud ? cloudMaterial : worldMaterial;
            renderer.shadowCastingMode = item.shadow == 1 ? ShadowCastingMode.On : ShadowCastingMode.Off;
            renderer.receiveShadows = !isCloud;

            AddCollider(instance, item.collider, mesh);
            if (!string.IsNullOrEmpty(item.tag))
                instance.tag = item.tag;

            GameObjectUtility.SetStaticEditorFlags(instance, StaticEditorFlags.BatchingStatic);
        }
    }

    private static void AddCollider(GameObject target, string type, Mesh mesh)
    {
        if (type == "mesh")
        {
            target.AddComponent<MeshCollider>().sharedMesh = mesh;
        }
        else if (type == "trunk")
        {
            AddCapsule(target, new Vector3(0f, 1.5f, 0f), 0.4f, 3f);
        }
        else if (type == "torii")
        {
            AddCapsule(target, new Vector3(-5.6f, 3f, 0f), 0.45f, 6.5f);
            AddCapsule(target, new Vector3(5.6f, 3f, 0f), 0.45f, 6.5f);
        }
    }

    private static void AddCapsule(GameObject target, Vector3 center, float radius, float height)
    {
        CapsuleCollider capsule = target.AddComponent<CapsuleCollider>();
        capsule.center = center;
        capsule.radius = radius;
        capsule.height = height;
    }

    private static void PlaceBigIslands(BigIslandData[] islands, Transform world)
    {
        GameObject model = AssetDatabase.LoadAssetAtPath<GameObject>(BigIslandPath);
        if (model == null)
        {
            Debug.LogWarning("Model " + BigIslandPath + " tidak ditemukan, pulau besar di latar dilewati.");
            return;
        }

        Transform group = new GameObject("Pulau_Besar").transform;
        group.SetParent(world, false);

        foreach (BigIslandData island in islands)
        {
            Transform holder = new GameObject("Floating_Island").transform;
            holder.SetParent(group, false);
            holder.localPosition = new Vector3(island.x, island.y, island.z);
            holder.localRotation = Quaternion.Euler(0f, island.ry, 0f);
            holder.localScale = Vector3.one * island.s;

            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(model, holder);
            foreach (Renderer renderer in instance.GetComponentsInChildren<Renderer>())
                renderer.shadowCastingMode = ShadowCastingMode.Off;
        }
    }

    // Collider, tag, dan script prefab tidak disentuh. Hanya mesh dan materialnya yang diganti.
    private static void UpdatePrefabVisual(string prefabPath, Mesh mesh, Material material)
    {
        GameObject prefab = PrefabUtility.LoadPrefabContents(prefabPath);
        prefab.GetComponent<MeshFilter>().sharedMesh = mesh;
        prefab.GetComponent<MeshRenderer>().sharedMaterial = material;
        PrefabUtility.SaveAsPrefabAsset(prefab, prefabPath);
        PrefabUtility.UnloadPrefabContents(prefab);
    }

    private static void UpdateSignPrefab()
    {
        Material wood = NewMatteMaterial();
        wood.color = new Color(0.44f, 0.29f, 0.22f);
        wood = SaveAsset(wood, Generated + "/M_Kayu.mat");

        GameObject prefab = PrefabUtility.LoadPrefabContents(SignPrefabPath);
        prefab.transform.Find("Lower").GetComponent<MeshRenderer>().sharedMaterial = wood;
        PrefabUtility.SaveAsPrefabAsset(prefab, SignPrefabPath);
        PrefabUtility.UnloadPrefabContents(prefab);
    }

    private static void UpdateSceneObjects(Scene scene, Material finishMaterial)
    {
        foreach (GameObject rootObject in scene.GetRootGameObjects())
        {
            if (rootObject.name == WorldName)
                continue;

            MeshRenderer renderer = rootObject.GetComponent<MeshRenderer>();
            Light light = rootObject.GetComponent<Light>();

            if ((rootObject.CompareTag("Ground") || rootObject.name.StartsWith("Wall")) && renderer != null)
            {
                // BoxCollider tetap aktif, tampilannya digantikan pulau dan tembok baru.
                renderer.enabled = false;
                PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
            }
            else if (rootObject.CompareTag("Finish") && renderer != null)
            {
                renderer.sharedMaterial = finishMaterial;
                PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
            }
            else if (light != null && light.type == LightType.Directional)
            {
                light.color = new Color(1f, 0.95f, 0.85f);
                light.intensity = 0.95f;
                light.shadows = LightShadows.Soft;
                light.shadowStrength = 0.6f;
                RenderSettings.sun = light;
            }
        }
    }

    private static void UpdateSky()
    {
        Color horizon = new Color(0.77f, 0.88f, 0.97f);

        Material sky = new Material(Shader.Find("Skybox/Procedural"));
        sky.SetFloat("_SunSize", 0.04f);
        sky.SetFloat("_AtmosphereThickness", 0.75f);
        sky.SetColor("_SkyTint", new Color(0.42f, 0.55f, 0.72f));
        sky.SetColor("_GroundColor", horizon);
        sky.SetFloat("_Exposure", 1.25f);

        RenderSettings.skybox = SaveAsset(sky, Generated + "/M_Langit.mat");
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.60f, 0.66f, 0.76f);
        RenderSettings.ambientEquatorColor = new Color(0.58f, 0.60f, 0.68f);
        RenderSettings.ambientGroundColor = new Color(0.52f, 0.50f, 0.58f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = horizon;
        RenderSettings.fogStartDistance = 70f;
        RenderSettings.fogEndDistance = 290f;
    }
}
