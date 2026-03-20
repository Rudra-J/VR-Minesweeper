using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class move_forward : MonoBehaviour
{
    public float speed = 1.0f; // Adjust the speed as needed
    public float rotationSpeed = 90.0f; // Adjust the rotation speed as needed
    public OVRInput.Button forwardButton = OVRInput.Button.PrimaryThumbstickUp; // Button for moving forward
    public OVRInput.Button leftButton = OVRInput.Button.PrimaryThumbstickLeft; // Button for turning left
    public OVRInput.Button rightButton = OVRInput.Button.PrimaryThumbstickRight; // Button for turning right
    public OVRInput.Button backButton = OVRInput.Button.PrimaryThumbstickDown; // Button for moving back
    

    void Update()
    {
        HandleMovementInput();
    }

    void HandleMovementInput()
    {
        Vector3 movement = Vector3.zero;

        if (OVRInput.Get(forwardButton))
        {
            movement += Camera.main.transform.forward;
        }
        if (OVRInput.Get(leftButton) )
        {
            movement += -Camera.main.transform.right;
        }
        if (OVRInput.Get(rightButton) )
        {
            movement += Camera.main.transform.right;
        }
        if (OVRInput.Get(backButton))
        {
            movement += -Camera.main.transform.forward;
        }
       


        Move(movement);
    }

    void Move(Vector3 direction)
    {
        direction.y = 0; // Keep the movement horizontal
        transform.position += direction.normalized * speed * Time.deltaTime;
    }
    void MoveLeft()
    {
        RotateCamera(-rotationSpeed);
    }

    void MoveRight()
    {
        RotateCamera(rotationSpeed);
    }


    void RotateCamera(float angle)
    {
        transform.Rotate(Vector3.up, angle * Time.deltaTime);
    }
}