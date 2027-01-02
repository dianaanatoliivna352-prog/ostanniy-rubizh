using System.Collections.Generic;
using UnityEngine;

/// <summary>Temporary original Greystone landmarks for the first playable scene.</summary>
public sealed class GreystoneWorldDressing : MonoBehaviour
{
    [SerializeField] int seed = 731204;
    [SerializeField] int treeCount = 110;
    readonly Dictionary<Color, Material> sharedMaterials = new Dictionary<Color, Material>();

    void Start()
    {
        Random.InitState(seed);
        CreateRoad(new Vector3(0f, .18f, 0f), new Vector3(12f, .22f, 250f));
        CreateRoad(new Vector3(0f, .2f, 0f), new Vector3(250f, .24f, 12f));

        CreateCompound("North Outpost", new Vector3(0f, 0f, 82f), 4);
        CreateCompound("East Village", new Vector3(88f, 0f, 8f), 5);
        CreateCompound("South Depot", new Vector3(-12f, 0f, -92f), 3);
        CreateCompound("West Farm", new Vector3(-96f, 0f, -8f), 3);

        for (int i = 0; i < treeCount; i++)
        {
            Vector2 p = Random.insideUnitCircle * 220f;
            if (Mathf.Abs(p.x) < 18f || Mathf.Abs(p.y) < 18f) continue;
            if (NearCompound(new Vector3(p.x, 0f, p.y), 27f)) continue;
            CreateTree(new Vector3(p.x, 0f, p.y));
        }
    }

    void CreateCompound(string label, Vector3 center, int buildings)
    {
        GameObject root = new GameObject(label);
        root.transform.SetParent(transform, false);
        for (int i = 0; i < buildings; i++)
        {
            Vector3 offset = new Vector3((i % 2 == 0 ? -1f : 1f) * (12f + (i / 2) * 7f), 0f,
                (i - (buildings - 1) * .5f) * 9f);
            CreateBuilding(root.transform, center + offset, Random.Range(8f, 12f), Random.Range(7f, 10f));
        }
    }

    void CreateBuilding(Transform parent, Vector3 position, float width, float depth)
    {
        float ground = SampleGround(position);
        position.y = ground;
        GameObject building = new GameObject("Building");
        building.transform.SetParent(parent, false);
        building.transform.position = position;
        Color wall = new Color(.43f, .42f, .37f);
        const float thickness = .35f;
        const float doorWidth = 1.5f;
        float segment = (width - doorWidth) * .5f;
        CreatePart(building.transform, "Back wall", new Vector3(0f, 2f, depth * .5f),
            new Vector3(width, 4f, thickness), wall, true);
        CreatePart(building.transform, "Left wall", new Vector3(-width * .5f, 2f, 0f),
            new Vector3(thickness, 4f, depth), wall, true);
        CreatePart(building.transform, "Right wall", new Vector3(width * .5f, 2f, 0f),
            new Vector3(thickness, 4f, depth), wall, true);
        CreatePart(building.transform, "Front left wall", new Vector3(-(doorWidth + segment) * .5f, 2f, -depth * .5f),
            new Vector3(segment, 4f, thickness), wall, true);
        CreatePart(building.transform, "Front right wall", new Vector3((doorWidth + segment) * .5f, 2f, -depth * .5f),
            new Vector3(segment, 4f, thickness), wall, true);
        CreatePart(building.transform, "Flat roof", new Vector3(0f, 4.12f, 0f),
            new Vector3(width + .5f, .25f, depth + .5f), new Color(.19f, .2f, .19f), true);
        CreatePart(building.transform, "Front door", new Vector3(0f, .95f, -depth * .5f),
            new Vector3(1.25f, 1.9f, .12f), new Color(.17f, .12f, .08f), false);
        for (int side = -1; side <= 1; side += 2)
        {
            CreatePart(building.transform, "Window", new Vector3(side * width * .3f, 2.35f, -depth * .505f),
                new Vector3(1.1f, 1f, .1f), new Color(.12f, .2f, .22f), false);
        }
    }

    void CreateTree(Vector3 position)
    {
        position.y = SampleGround(position);
        GameObject tree = new GameObject("Pine");
        tree.transform.SetParent(transform, false);
        tree.transform.position = position;
        float height = Random.Range(5f, 9f);
        CreatePart(tree.transform, "Trunk", Vector3.up * (height * .24f),
            new Vector3(.65f, height * .48f, .65f), new Color(.25f, .17f, .1f), true, PrimitiveType.Cylinder);
        CreatePart(tree.transform, "Canopy", Vector3.up * (height * .72f),
            new Vector3(Random.Range(3f, 4.5f), height * .75f, Random.Range(3f, 4.5f)),
            new Color(.12f, .24f, .16f), false, PrimitiveType.Sphere);
    }

    void CreateRoad(Vector3 position, Vector3 scale)
    {
        position.y = SampleGround(position) + .12f;
        CreatePart(transform, "Greystone road", position, scale,
            new Color(.22f, .23f, .22f), false);
    }

    void CreatePart(Transform parent, string label, Vector3 localPosition, Vector3 scale,
        Color color, bool collider, PrimitiveType primitive = PrimitiveType.Cube)
    {
        GameObject part = GameObject.CreatePrimitive(primitive);
        part.name = label;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = scale;
        Renderer renderer = part.GetComponent<Renderer>();
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (!shader) shader = Shader.Find("Standard");
        if (!sharedMaterials.TryGetValue(color, out Material material))
        {
            material = new Material(shader);
            material.color = color;
            sharedMaterials.Add(color, material);
        }
        renderer.sharedMaterial = material;
        Collider c = part.GetComponent<Collider>();
        if (c) c.enabled = collider;
    }

    void OnDestroy()
    {
        foreach (Material material in sharedMaterials.Values)
        {
            if (Application.isPlaying) Destroy(material);
            else DestroyImmediate(material);
        }
        sharedMaterials.Clear();
    }

    float SampleGround(Vector3 world)
    {
        Terrain terrain = Terrain.activeTerrain;
        if (terrain) return terrain.SampleHeight(world) + terrain.transform.position.y;
        return 0f;
    }

    bool NearCompound(Vector3 point, float radius)
    {
        Vector3[] centers = { new Vector3(0,0,82), new Vector3(88,0,8),
            new Vector3(-12,0,-92), new Vector3(-96,0,-8) };
        foreach (Vector3 center in centers)
            if (Vector2.Distance(new Vector2(point.x, point.z), new Vector2(center.x, center.z)) < radius)
                return true;
        return false;
    }
}
