using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

// Generates a map by placing gameobjects on the scene's grid
// gameobjects are chosen based on if adjacent tiles are viable
// viability is chosen based on noise value
public class MapGenerator : MonoBehaviour
{
    [SerializeField] Grid grid;
    Vector3 gridSize;
    [SerializeField] Tilemap tilemap;

    [SerializeField] Vector2Int mapSize;
    [SerializeField] float noiseScale = 50f;

    [SerializeField] int octaves = 6;
    [Range(0,1)]
    [SerializeField] float persistence = 0.6f;
    [SerializeField] float lacunarity = 2f;

    [SerializeField] int seed;
    [SerializeField] Vector2 offset;

    public bool autoUpdate;
    [SerializeField] float viableNoiseValue = 0.7f;
    [SerializeField] List<GameObject> tiles = new List<GameObject>();
    bool[,] tileViability = new bool[255,255];

    // Start is called before the first frame update
    void Start()
    {
        if (grid != null) {gridSize = grid.cellSize;}
        InstantiateMap();
    }

    // Displays a texture mimicking what the map will look like on game start.
    public void GenerateMap()
    {
        float[,] noiseMap = Noise.GenerateNoiseMap(mapSize.x, mapSize.y, seed, noiseScale, octaves, persistence, lacunarity, offset);
    
        MapDisplay display = FindObjectOfType<MapDisplay> ();
		display.DrawNoiseMap (noiseMap);
    }

    void InstantiateMap()
    {
        float[,] noiseMap = Noise.GenerateNoiseMap(mapSize.x, mapSize.y, seed, noiseScale, octaves, persistence, lacunarity, offset);
    
        CalcViability(noiseMap);
        PlaceTiles();
    }

    void CalcViability(float[,] noiseMap)
    {
        for (int i = 0; i < mapSize.x; i++)
        {
            for (int j = 0; j < mapSize.y; j++)
            {
                if (noiseMap[i,j] >= viableNoiseValue) {
                    tileViability[i,j] = true;
                    //Debug.Log("tile " + i + ", " + j + " is viable.");
                } else {
                    //Debug.Log("tile " + i + ", " + j + " has value " + Mathf.PerlinNoise(i/mapSize.x,j/mapSize.y));
                }
            }
        }
        Debug.Log("Tile Viability calculations complete.");
    }

    void PlaceTiles()
    {
        for (int i = 0; i < mapSize.x; i++)
        {
            for (int j = 0; j < mapSize.y; j++)
            {
                if (tileViability[i,j] == true)
                {
                    bool leftok = false;
                    bool rightok = false;
                    bool topok = false;
                    bool botok = false;

                    // check the adjacent tiles for viability
                    // dont forget to check if the adjacent tiles are null
                    if (i-1 >= 0 && tileViability[i-1,j] != false) {leftok = true;}
                    if (i+1 < mapSize.x && tileViability[i+1,j] != false) {rightok = true;}
                    if (j-1 >= 0 && tileViability[i,j-1] != false) {topok = true;}
                    if (j+1 < mapSize.y && tileViability[i,j+1] != false) {botok = true;}

                    // place tile from list on grid based on adjacent tiles
                    Vector3 tileLocation = new Vector3(i*gridSize.x, 0, j*gridSize.y);
                    GameObject gameObjectToUse = tiles[Random.Range(0, tiles.Count)];
                    Object.Instantiate(gameObjectToUse, tileLocation, grid.transform.rotation);
                }
            }
        }
    }

    void OnValidate() 
    {
        if (mapSize.x < 1)
        {
            mapSize.x = 1;
        }

        if (mapSize.y < 1) 
        {
            mapSize.y = 1;
        }

        if (lacunarity < 1) 
        {
            lacunarity = 1;
        }

        if (octaves < 0)
        {
            octaves = 0;
        }
    }

    public float GetViableNoiseValue()
    {
        return viableNoiseValue;
    }

}
