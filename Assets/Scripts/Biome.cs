using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewBiome", menuName = "Terrain/Biome")]
public class Biome : ScriptableObject
{
    public string biomeName;
    public float generationChance = 0.2f; // How likely this biome is to appear
    public float jaggedness = 1f; // Higher = more rugged terrain
    public float height = 20f; // Maximum height of the terrain in this biome
    public List<GameObject> structures; // Prefabs for structures
    public List<GameObject> pickableObjects; // Prefabs for items to pick
    public List<GameObject> environmentObjects; // Rocks, shrubs, etc.
}
