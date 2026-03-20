using UnityEngine;

public class ToolSwitch : MonoBehaviour
{
    public GameObject flagModel;
    public GameObject shovelModel;
    public Transform handTransform; // Hardcoded hand transform
    public GameObject plane; // Hardcoded plane GameObject

    private GameObject currentTool;

    void Start()
    {
        flagModel.SetActive(false);
        shovelModel.SetActive(false);
    }

    void Update()
    {
        if (OVRInput.Get(OVRInput.Button.PrimaryIndexTrigger))
        {
            SwitchTool(flagModel);
        }
        else if (OVRInput.Get(OVRInput.Button.SecondaryIndexTrigger))
        {
            SwitchTool(shovelModel);
        }

        if (OVRInput.GetDown(OVRInput.Button.PrimaryHandTrigger))
        {
            PlaceTool();
        }
    }

    void SwitchTool(GameObject tool)
    {
        if (currentTool != null)
        {
            currentTool.SetActive(false);
        }

        currentTool = tool;
        currentTool.SetActive(true);
        currentTool.transform.position = handTransform.position;
        currentTool.transform.rotation = handTransform.rotation;
    }

    void PlaceTool()
    {
        if (currentTool != null)
        {
            RaycastHit hit;
            if (Physics.Raycast(handTransform.position, handTransform.forward, out hit))
            {
                if (hit.collider.gameObject == plane)
                {
                    currentTool.transform.position = hit.point;
                    // Add logic to place the tool on the plane below
                }
            }
        }
    }
}