using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class id : MonoBehaviour
{
    // Start is called before the first frame update
    public int x, y, minecount;
    [SerializeField]
    public enum Type
    {
        Empty,
        Mine,
        Number,
        zero
    }
    public Type type;   
    public GameObject text; 
    public bool Revel;
    public bool flag=false;
    public GameObject flag_GO;
    public bool mined=false;


}
