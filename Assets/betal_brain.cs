using UnityEngine;

public class betal_brain : MonoBehaviour
{
    public Transform cameraRig;
    private CapsuleCollider capsuleCollider;
    public gen minesweeperGenerator;

    void Start()
    {
        capsuleCollider = GetComponent<CapsuleCollider>();
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Tile")) // Assuming the tiles have a tag "Tile"
        {
            Debug.Log("Collided ZERO");
            Debug.Log("ZERO Tile Number: " + other.gameObject.name); // Log the tile number
        }
    }
    void Update()
    {
        if (cameraRig != null)
        {
            // Match the position of the empty game object with the camera rig
            transform.position = new Vector3(cameraRig.position.x, 0, cameraRig.position.z);

            // Ensure the empty game object stays on the ground (y=0)
            RaycastHit hit;
            if (Physics.Raycast(transform.position, Vector3.down, out hit, Mathf.Infinity))
            {
                transform.position = new Vector3(transform.position.x, hit.point.y + capsuleCollider.height / 2, transform.position.z);
            }
            // Debug log the positions of the camera rig and the empty game object
            Debug.Log("Camera Rig Position: " + cameraRig.position);
            Debug.Log("Empty Game Object Position: " + transform.position);
        }
    }
}