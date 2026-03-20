using UnityEngine;
using System.Collections;

public class DestroyEffect : MonoBehaviour {

	void Update ()
	{

        //if(Input.GetKeyDown(KeyCode.Z) || Input.GetKeyDown(KeyCode.X) || Input.GetKeyDown(KeyCode.C))
        // Destroy(transform.gameObject);
        for (int i = 0; i < 10; i++)
        {
            Invoke("new_func", 0.5f);
        }
            

    }
	void new_func()
	{
       
        Instantiate(transform.gameObject, transform.parent.position, Quaternion.identity, transform);
        Destroy(transform.gameObject);
       
    }
}
