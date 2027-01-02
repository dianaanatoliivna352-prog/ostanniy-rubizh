using UnityEngine;

public sealed class GreystoneTerrainBootstrap : MonoBehaviour
{
    [SerializeField] int terrainSize = 512, heightmapResolution = 257;
    [SerializeField] float terrainHeight = 34f;
    [SerializeField] int seed = 731204;

    void Start()
    {
        if (FindObjectOfType<Terrain>()) return;
        Random.InitState(seed);
        TerrainData data = new TerrainData();
        data.heightmapResolution = heightmapResolution;
        data.size = new Vector3(terrainSize, terrainHeight, terrainSize);
        float[,] heights = new float[heightmapResolution, heightmapResolution];
        for (int z = 0; z < heightmapResolution; z++)
        for (int x = 0; x < heightmapResolution; x++)
        {
            float nx = (float)x / (heightmapResolution - 1) - .5f;
            float nz = (float)z / (heightmapResolution - 1) - .5f;
            float radius = new Vector2(nx, nz).magnitude;
            float shore = Mathf.Clamp01((.48f - radius) * 12f);
            float hills = Mathf.PerlinNoise(nx * 5f + 17f, nz * 5f + 29f) * .035f;
            float detail = Mathf.PerlinNoise(nx * 22f + 3f, nz * 22f + 11f) * .008f;
            heights[z, x] = shore * (.018f + hills + detail);
        }
        data.SetHeights(0, 0, heights);
        Terrain terrain = Terrain.CreateTerrainGameObject(data).GetComponent<Terrain>();
        terrain.name = "Greystone_Island_Terrain";
        terrain.transform.position = new Vector3(-terrainSize * .5f, 0, -terrainSize * .5f);
        terrain.drawInstanced = true;
        terrain.heightmapPixelError = 8f;
    }
}