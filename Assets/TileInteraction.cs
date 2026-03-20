using System;
using System.Collections.Generic;
using UnityEngine;

public class TileInteraction : MonoBehaviour
{
    private bool isShovelTouching = false;
    private bool isFlagTouching = false;
    private Color originalColor;
    public Color shovelColor; // Define the color you want to change to when the shovel touches the tile
    public Color flagColor;
    public GameObject flag;
    public gen genr;
    public int x, y;
    public Recursive recur;
    public GameObject You_loose;
    public GameObject You_win;
    public GameObject destrct;
    public AudioSource explode;
    public AudioClip explode_clip;

    void Start()
    {
       explode.clip = explode_clip;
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
    public void OnTriggerEnter(Collider other)
    {
        bool betal_int = other.CompareTag("betal_tag") && Input.GetKeyDown(KeyCode.H);
        
        id id_king = gameObject.GetComponent<id>();

        if (other.CompareTag("shovel")|| betal_int)
        {
            isShovelTouching = true;
            if (id_king.flag)
            {
                if (id_king.mined)
                {
                    genr.correct_flag--;
                    genr.Flag_count--;
                }
                else
                {
                    Debug.Log(" before reducing " + genr.Flag_count);
                    genr.Flag_count--;
                    Debug.Log(" after reducing " + genr.Flag_count);
                    Debug.Log("");
                }
                Debug.Log("nikal diya flag count: " + genr.Flag_count + "\n" + "nikal diya correct flag count: " + genr.correct_flag);
                Destroy(id_king.flag_GO);
                id_king.flag = false;
                return;
            }
            else if (id_king.mined)
            {
                Debug.Log("You Lose");
                explode.Play();
                //Instantiate(destrct, genr.pos_des, Quaternion.identity, transform);
                You_loose.SetActive(true);
                return;
            }
            recur.Func(id_king.x, id_king.y);
            if (genr.correct_flag == genr.numberOfMines && genr.num_revel == (genr.gridSizeX * genr.gridSizeY) - genr.numberOfMines)
            {

                Debug.Log("You Win");
                /*GameObject winGameObject = GameObject.FindGameObjectWithTag("win");
                Renderer winRenderer = winGameObject.GetComponent<Renderer>();
                if (winRenderer != null)
                {
                    winRenderer.enabled = true;
                }
                else
                {
                    Debug.LogError("Renderer component not found on GameObject with tag 'win'!");
                }
                return;*/
                You_win.SetActive(true);
                return;
            }
        }
            
        else if (other.CompareTag("flag"))
        {

            if (id_king.Revel || id_king.flag)              return;
            else if (genr.Flag_count >= genr.numberOfMines)  Debug.Log("you dont have the capacity big flag " + genr.Flag_count);
            else
            {
                id_king.flag = true;
                genr.Flag_count++;

                if (id_king.mined)
                {
                    genr.correct_flag++;
                    //Debug.Log("flag khatam bhai " + genr.correct_flag+" "+ genr.Flag_count);
                    if (genr.correct_flag == genr.numberOfMines && genr.num_revel == (genr.gridSizeX * genr.gridSizeY) - genr.numberOfMines)
                    {
                        id_king.flag_GO = Instantiate(flag, transform.position + new Vector3(0.044921875f, 0.2f, 0.0188388824f), Quaternion.identity, transform);
                        Debug.Log("You Win");
                        You_win.SetActive(true);
                        return;
                    }

                }
                Debug.Log("ye le flag count: " + genr.Flag_count + "\n" + "correct flag count: " + genr.correct_flag);

                id_king.flag_GO = Instantiate(flag, transform.position + new Vector3(0.044921875f, 0.2f, 0.0188388824f), Quaternion.identity, transform);

                isFlagTouching = true;
                int size = genr.gridSizeX;
                Debug.Log(GetComponent<id>().x);

                List<Vector2Int> adjacentCells = GetAdjacentCells(size, GetComponent<id>().x, GetComponent<id>().y);
                Debug.Log(GetComponent<id>().y);

                string list = "";
                for (int i = 0; i < adjacentCells.Count; i++)
                {
                    list = list + adjacentCells[i].ToString() + "\n";
                }
                Debug.Log(list);
            }
        }

    }
    public void OnTriggerStay(Collider other)
    {
        if (Input.GetKeyDown(KeyCode.H))
        {

            //other.CompareTag("betal_tag")
            id id_king = gameObject.GetComponent<id>();
            Debug.Log("chappak"+ String.Format("Default[{0}][{1}]", id_king.x, id_king.y));
            isShovelTouching = true;
            if (id_king.flag)
            {
                if (id_king.mined)
                {
                    genr.correct_flag--;
                    genr.Flag_count--;
                }
                else
                {
                    Debug.Log(" before reducing " + genr.Flag_count);
                    genr.Flag_count--;
                    Debug.Log(" after reducing " + genr.Flag_count);
                    Debug.Log("");
                }
                Debug.Log("nikal diya flag count: " + genr.Flag_count + "\n" + "nikal diya correct flag count: " + genr.correct_flag);
                Destroy(id_king.flag_GO);
                id_king.flag = false;
                return;
            }
            else if (id_king.mined)
            {
                Debug.Log("You Lose");
                explode.Play();
                //Instantiate(destrct, genr.pos_des, Quaternion.identity, transform);
                You_loose.SetActive(true);
                return;
            }
            recur.Func(id_king.x, id_king.y);
            if (genr.correct_flag == genr.numberOfMines && genr.num_revel == (genr.gridSizeX * genr.gridSizeY) - genr.numberOfMines)
            {

                Debug.Log("You Win");
                You_win.SetActive(true);
                return;
            }
        }
        
    }
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("shovel") )
        {
            isShovelTouching = false;
        }
        else if (other.CompareTag("flag"))
        {
            isFlagTouching = false;
        }
    }
}