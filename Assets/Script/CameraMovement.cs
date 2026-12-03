using UnityEngine;
using UnityEngine.UI;

// I usually attach this to my main camera, but in theory you can attach it to any object in scene, since it uses cam instead of "this".
public class CameraMovement : MonoBehaviour
{
    private Vector3 MouseDownPosition = Vector3.zero;
    public Camera cam;
    public Text Dx;
    public Text Dy;

    public float dragSensitivity = 1.0f;
    void Update()
    {
        // ZOOM con rotellina
        if (Input.mouseScrollDelta.y != 0)
        {
            var preZoomPosition = getWorldPoint(Input.mousePosition);

            cam.orthographicSize = Mathf.Clamp(
                cam.orthographicSize + Input.mouseScrollDelta.y,
                5,
                80
            );

            var delta = getWorldPoint(Input.mousePosition) - preZoomPosition;

            var rot = cam.transform.localEulerAngles;
            cam.transform.localEulerAngles = new Vector3(90, rot.y, rot.z);

            cam.transform.Translate(delta.x, delta.z, 0);

            cam.transform.localEulerAngles = rot;
        }

        // INIZIO trascinamento
        if (Input.GetMouseButtonDown(0))
        {
            MouseDownPosition = Input.mousePosition;
        }

        // TRASCINAMENTO
        if (Input.GetMouseButton(0))
        {
            Vector3 delta = Input.mousePosition - MouseDownPosition;

            Dx.text = delta.x.ToString();
            Dy.text = delta.y.ToString();
            /*
                        // Spostamento immediato della camera
                        cam.transform.Translate(
                            -delta.x * dragSensitivity,
                            -delta.y * dragSensitivity,
                            0,
                            Space.Self
                        );
            */
            MouseDownPosition = Input.mousePosition;
        }

        // FINE trascinamento
        if (Input.GetMouseButtonUp(0))
        {
            MouseDownPosition = Vector3.zero;
            Dx.text = "0";
            Dy.text = "0";
        }
    }


    // This works by casting a ray.  For this to work well, this ray should always hit your "ground".  Setup ignore layers if you need to ignore other colliders.
    // Only tested this with a simple box collider as ground (just one flat ground).
    private Vector3 getWorldPoint(Vector2 screenPoint)
    {
        RaycastHit hit;
        Physics.Raycast(cam.ScreenPointToRay(screenPoint), out hit);
        return hit.point;
    }
}