using Meta.WitAi;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Recursive : MonoBehaviour
{
    // Start is called before the first frame update
    public gen genr;
    public int x, y;
    int[,] tmpGrid;
    /* 
    private void Reveal(Cell cell)
    {
        if (cell.revealed) return;
        if (cell.flagged) return;

        switch (cell.type)
        {
            case Cell.Type.Mine:
                //Explode(cell);
                break;

            case Cell.Type.Empty:
                StartCoroutine(Flood(cell));
                //CheckWinCondition();
                break;

            default:
                cell.revealed = true;
               // CheckWinCondition();
                break;
        }

       // board.Draw(grid);
    }

    private IEnumerator Flood(Cell cell)
    {
       // if (gameover) yield break;
        if (cell.revealed) yield break;
        if (cell.type == Cell.Type.Mine) yield break;

        cell.revealed = true;
        //board.Draw(grid);

        yield return null;

        if (cell.type == Cell.Type.Empty)
        {
            if (grid.TryGetCell(cell.position.x - 1, cell.position.y, out Cell left))
            {
                StartCoroutine(Flood(left));
            }
            if (grid.TryGetCell(cell.position.x + 1, cell.position.y, out Cell right))
            {
                StartCoroutine(Flood(right));
            }
            if (grid.TryGetCell(cell.position.x, cell.position.y - 1, out Cell down))
            {
                StartCoroutine(Flood(down));
            }
            if (grid.TryGetCell(cell.position.x, cell.position.y + 1, out Cell up))
            {
                StartCoroutine(Flood(up));
            }
        }
    }*/
   
    public void Func(int x, int y)
    {
        Debug.Log(String.Format("Default[{0}][{1}]", x, y));
        id cell = GameObject.Find(String.Format("Default[{0}][{1}]", x, y)).GetComponent<id>();
        Debug.Log(x + " " + y);
        Debug.Log(cell.minecount+"See me bitch");
        if (cell.Revel == true || cell.flag)
            return;
        if (cell.minecount != 0)
        {
            cell.text.GetComponent<TextMeshPro>().text = cell.minecount.ToString();
            cell.Revel = true;
            cell.text.SetActive(true);
            genr.num_revel += 1;
            // return;
        }
        else
        {
            cell.Revel = true;
            genr.num_revel += 1;
            // Define moves
            Vector2Int[] moves = { new Vector2Int(0, 1), new Vector2Int(0, -1), new Vector2Int(1, 0), new Vector2Int(-1, 0), new Vector2Int(1, 1), new Vector2Int(1, -1), new Vector2Int(-1, -1), new Vector2Int(-1, 1) };

            for (int i = 0; i < moves.Length; i++) 
            {
                Debug.Log(moves[i].x + " " + moves[i].y+"Idhar Dhyan De Do");
                Vector2Int newPos = new Vector2Int(x + moves[i].x, y + moves[i].y);

                // Check if new position is inside the grid
                if (InBounds(newPos.x, newPos.y))
                {
                    cell.text.SetActive(true);
                   
                    if(cell.type!=id.Type.Mine)
                     Func(newPos.x, newPos.y);
                }
            }
        }
        Debug.Log("num_revel: "+genr.num_revel);
    }
   /*bool mineUtil(int x, int y)
    {
        id cell = GameObject.Find(String.Format("Default[{0}][{1}]", x, y)).GetComponent<id>();

        if (cell.minecount != 0)
        {
            cell.text.SetActive(true);
            return (false);
        }
        if(cell.type==id.Type.Mine) 
        {
            //gameOver
        }
        else
        {
            Vector2Int[] moves = { new Vector2Int(0, 1), new Vector2Int(0, -1), new Vector2Int(1, 0), new Vector2Int(-1, 0) };

            foreach (Vector2Int move in moves)
            {
                Vector2Int newPos = new Vector2Int(x + move.x, y + move.y);

                // Check if new position is inside the grid
                if (InBounds(newPos.x, newPos.y))
                {
                    cell.text.SetActive(true);
                    cell.text.GetComponent<TMP_Text>().text = cell.minecount.ToString();
                    mineUtil(newPos.x, newPos.y);
                }
            }
        }
        return false;
    }*/
    public bool InBounds(int x, int y)
    {
        return x >= 0 && x < genr.gridSizeX && y >= 0 && y < genr.gridSizeY;
    }
    public void runscpt()
    {
        Func(x, y);
    }
}
