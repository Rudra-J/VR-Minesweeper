using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class changetext : MonoBehaviour
{
    // Start is called before the first frame update
    TextMeshPro textMeshPro;
    public Collider shovel;
    void Start()
    {
        textMeshPro = GetComponent<TextMeshPro>();
    }

    // Update is called once per frame
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Tile"))
        {
            if (Input.GetKeyUp(KeyCode.H))
            {
                other.gameObject.GetComponent<TileInteraction>().OnTriggerEnter(shovel);
            }
        }
    }
}
