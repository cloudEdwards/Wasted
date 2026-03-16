using System.Collections.Generic;
using UnityEngine;

public class TerrainGenerator : MonoBehaviour
{
    public Terrain terrain;
    public int terrainResolution = 512;
    public int controlTextureResolution = 512; // Ensure this matches the alpha map dimensions
    public float scale = 20f;
    [SerializeField] float blendFactor = 1.0f; // Controls the sharpness of biome transitions (higher = sharper)
    public List<Biome> biomes;
    public int seed = 42;
    
    private float[,] heightMap;
    private float[,,] biomeWeights;

    void Start()
    {
        Random.InitState(seed);
        GenerateTerrain();
    }

    void GenerateTerrain()
    {
        heightMap = new float[terrainResolution, terrainResolution];
        biomeWeights = new float[controlTextureResolution, controlTextureResolution, biomes.Count];
        TerrainData terrainData = terrain.terrainData;

        terrainData.heightmapResolution = terrainResolution + 1;
        terrainData.size = new Vector3(terrainResolution, 50, terrainResolution);

        // Set control texture resolution
        // terrainData.alphamapResolution = controlTextureResolution;

        // Generate heightmap with biome blending
        for (int x = 0; x < terrainResolution; x++)
        {
            for (int z = 0; z < terrainResolution; z++)
            {
                float xCoord = (float)x / terrainResolution * scale;
                float zCoord = (float)z / terrainResolution * scale;

                // Determine biome weights
                CalculateBiomeWeights(xCoord, zCoord, x, z);

                // Blend heights based on biome weights
                float blendedHeight = 0;
                for (int i = 0; i < biomes.Count; i++)
                {
                    float biomeHeight = biomes[i].height * Mathf.PerlinNoise(xCoord * biomes[i].jaggedness, zCoord * biomes[i].jaggedness);
                    blendedHeight += biomeHeight * biomeWeights[x, z, i];
                }
                heightMap[x, z] = blendedHeight / 100f;

                // Place objects based on dominant biome
                int dominantBiomeIndex = GetDominantBiomeIndex(x, z);
                PlacePrefabs(biomes[dominantBiomeIndex], x, z, heightMap[x, z]);
            }
        }

        terrainData.SetHeights(0, 0, heightMap);
    }

    void CalculateBiomeWeights(float xCoord, float zCoord, int x, int z)
    {
        float totalWeight = 0;

        // Calculate weights for each biome based on noise
        for (int i = 0; i < biomes.Count; i++)
        {
            float noiseValue = Mathf.PerlinNoise(xCoord * biomes[i].jaggedness, zCoord * biomes[i].jaggedness);
            float weight = Mathf.Pow(noiseValue, blendFactor) * biomes[i].generationChance; // Apply blend factor
            totalWeight += weight;
            biomeWeights[x, z, i] = weight;
        }

        // Normalize weights to ensure they sum to 1
        for (int i = 0; i < biomes.Count; i++)
        {
            biomeWeights[x, z, i] /= totalWeight;
        }
    }

    int GetDominantBiomeIndex(int x, int z)
    {
        int dominantIndex = 0;
        float maxWeight = 0;

        for (int i = 0; i < biomes.Count; i++)
        {
            if (biomeWeights[x, z, i] > maxWeight)
            {
                maxWeight = biomeWeights[x, z, i];
                dominantIndex = i;
            }
        }

        return dominantIndex;
    }

    void PlacePrefabs(Biome biome, int x, int z, float height)
    {
        Vector3 position = new Vector3(x, height * terrain.terrainData.size.y, z);

        if (biome.environmentObjects.Count > 0)
        {
            GameObject prefab = biome.environmentObjects[Random.Range(0, biome.environmentObjects.Count)];
            Instantiate(prefab, position, Quaternion.identity);
        }
    }
}
