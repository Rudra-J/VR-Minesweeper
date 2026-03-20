using Meta.WitAi;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Grid : MonoBehaviour
{
    // Start is called before the first frame update
    private readonly Cell[,] cells;
    public gen genr;
    public Cell GetCell(int x, int y)
    {
        if (InBounds(x, y))
        {
            return cells[x, y];
        }
        else
        {
            return null;
        }
    }

    public bool TryGetCell(int x, int y, out Cell cell)
    {
        cell = GetCell(x, y);
        return cell != null;
    }
    public bool InBounds(int x, int y)
    {
        return x >= 0 && x < genr.gridSizeX && y >= 0 && y < genr.gridSizeY;
    }

}
