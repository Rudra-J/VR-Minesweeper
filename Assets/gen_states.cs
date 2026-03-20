using UnityEngine;
using System.Collections.Generic;

public class gen_states : MonoBehaviour
{
    public GameObject default_tile; // Reference to the tile prefab
    public GameObject digged_tile;
    public GameObject flagged_tile;
    public GameObject minePrefab; // Reference to the mine prefab
    public int gridSizeX = 10; // Grid size in X direction
    public int gridSizeY = 10; // Grid size in Y direction
    public float tileSize = 1f; // Size of each tile
    public int numberOfMines; // Number of mines to spawn
    public float gap = 0.1f; // Gap between tiles

    private bool gridGenerated = false;
  
    void Start()
    {
        if (!gridGenerated)
        {
            GenerateGrid();
            PlaceMines();
            gridGenerated = true;
        }
    }

    void GenerateGrid()
    {
        for (int x = 0; x < gridSizeX; x++)
        {
            for (int y = 0; y < gridSizeY; y++)
            {
                // Calculate tile position with gap
                Vector3 tilePosition = new Vector3((x + gap * x) * tileSize, 0, (y + gap * y) * tileSize);
                Instantiate(default_tile, tilePosition, Quaternion.identity, transform);
                Instantiate(digged_tile, tilePosition, Quaternion.identity, transform);
                Instantiate(flagged_tile, tilePosition, Quaternion.identity, transform);
            }
        }
    }

    void PlaceMines()
    {
        List<Vector2Int> gridPositions = new List<Vector2Int>();

        for (int x = 0; x < gridSizeX; x++)
        {
            for (int y = 0; y < gridSizeY; y++)
            {
                gridPositions.Add(new Vector2Int(x, y));
            }
        }

        if (numberOfMines > gridSizeX * gridSizeY)
        {
            Debug.LogWarning("Trying to spawn more mines than available grid space!");
            numberOfMines = gridSizeX * gridSizeY;
        }

        HashSet<Vector2Int> occupiedPositions = new HashSet<Vector2Int>();

        for (int i = 0; i < numberOfMines; i++)
        {
            int randomIndex = Random.Range(0, gridPositions.Count);
            Vector2Int position = gridPositions[randomIndex];

            // Check if position is already occupied by another mine
            while (occupiedPositions.Contains(position))
            {
                randomIndex = Random.Range(0, gridPositions.Count);
                position = gridPositions[randomIndex];
            }

            // Add position to occupied positions
            occupiedPositions.Add(position);

            gridPositions.RemoveAt(randomIndex);

            // Calculate mine position with gap adjustment
            Vector3 minePosition = new Vector3((position.x + gap * position.x) * tileSize, 0, (position.y + gap * position.y) * tileSize);
            Instantiate(minePrefab, minePosition, Quaternion.identity);
        }
       
    }


}
