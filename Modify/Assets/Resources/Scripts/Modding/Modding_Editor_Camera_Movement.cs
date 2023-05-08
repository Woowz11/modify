using Modify;
using UnityEngine;

public class Modding_Editor_Camera_Movement : MonoBehaviour
{
    private Camera Cam = null;
    private Vector3 dragOrigin;

    private void Awake()
    {
        Cam = this.gameObject.GetComponent<Camera>();
    }

    public void Set_Zero_Position()
    {
        Cam.transform.position = Vector2.zero;
    }

    private void Update_Camera_Position()
    {
        if (Input.GetMouseButtonDown(0))
        {
            dragOrigin = Cam.ScreenToWorldPoint(Input.mousePosition);
        }
        if (Input.GetMouseButton(0))
        {
            Vector3 dif = dragOrigin - Cam.ScreenToWorldPoint(Input.mousePosition);
            Cam.transform.position += dif;
        }
    }

    private void Update()
    {
        Update_Camera_Position();
    }
}
