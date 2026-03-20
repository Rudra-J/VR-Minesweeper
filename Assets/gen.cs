using UnityEngine;
using System.Collections.Generic;
using System;

public class gen : MonoBehaviour
{
    public GameObject tilePrefab; // Reference to the tile prefab
    public GameObject diggedprefab;
    public GameObject minePrefab; // Reference to the mine prefab
    public int gridSizeX = 10; // Grid size in X direction
    public int gridSizeY = 10; // Grid size in Y direction
    public float tileSize = 1f; // Size of each tile
    public int numberOfMines; // Number of mines to spawn
    public float gap = 0.1f; // Gap between tiles
    public int Flag_count;
    public int num_revel;
    public int correct_flag;
    private bool gridGenerated = false;
    //public Vector3 pos_des;
    public HashSet<Vector2Int> Mined_cells;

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
                GameObject newobj = Instantiate(tilePrefab, tilePosition, Quaternion.identity, transform);
                newobj.name = String.Format("Default[{0}][{1}]", x, y);
                id id = newobj.GetComponent<id>();
                id.x = x; id.y = y;
            }
        }
    }

    public void ChangeTextOnTile(string tileName)
    {
        // Find the GameObject with the specified unique name
        GameObject tileObject = GameObject.Find(tileName);

        if (tileObject != null)
        {
            id cell = tileObject.GetComponent<id>();
            int x = tileObject.GetComponent<id>().x;
            int y = tileObject.GetComponent<id>().y;
            cell.minecount= cell.minecount+1;
            // textMeshPro.text = MC.ToString();
            Debug.Log(x.ToString() + " " + y.ToString()+ " " + tileObject.GetComponent<id>().minecount.ToString()+"Check Me");
            int currentNumber = cell.minecount;
            // mineNumberGrrid[x,y]= tileObject.GetComponent<id>().minecount;
            // Convert the current text to an integer, add one, and update the text
            int updatedNumber = currentNumber + 1;
            tileObject.GetComponent <id>().type = id.Type.Number;
            Debug.Log(tileObject.GetComponent<id>().type);
        }
        else
        {
            Debug.LogWarning("Tile GameObject not found: " + tileName);
        }
    }

    public static List<Vector2Int> GetAdjacentCells(int size, int row, int col)
    {
        List<Vector2Int> adjacentCells = new List<Vector2Int>();

        for (int i = Math.Max(0, row - 1); i <= Math.Min(size - 1, row + 1); i++)
        {
            for (int j = Math.Max(0, col - 1); j <= Math.Min(size - 1, col + 1); j++)
            {
                if (i != row || j != col)
                {
                    adjacentCells.Add(new Vector2Int(i, j));
                }
            }
        }
        return adjacentCells;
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
            int randomIndex = UnityEngine.Random.Range(0, gridPositions.Count);
            Vector2Int position = gridPositions[randomIndex];

            // Check if position is already occupied by another mine
            while (occupiedPositions.Contains(position))
            {
                randomIndex = UnityEngine.Random.Range(0, gridPositions.Count);
                position = gridPositions[randomIndex];
            }

            // Add position to occupied positions
            occupiedPositions.Add(position);

            gridPositions.RemoveAt(randomIndex);

            // Calculate mine position with gap adjustment
            Vector3 minePosition = new Vector3((position.x + gap * position.x) * tileSize, 0, (position.y + gap * position.y) * tileSize);
            //pos_des = minePosition;
            Instantiate(minePrefab, minePosition, Quaternion.identity);
                id cell = GameObject.Find(String.Format("Default[{0}][{1}]", position.x, position.y)).GetComponent<id>();
                cell.mined = true;
            }
        Mined_cells = occupiedPositions;
        
        foreach (Vector2Int cell in Mined_cells)
        {
            Debug.Log("Mined Cell: " + cell);
            List<Vector2Int> adj = GetAdjacentCells(gridSizeY, cell[0], cell[1]);

            foreach (Vector2Int cell2 in adj)
            {
                Debug.Log("mine_adj Cell: " + cell2);
                ChangeTextOnTile(String.Format("Default[{0}][{1}]", cell2[0], cell2[1]));
            }
        }
    }
}
