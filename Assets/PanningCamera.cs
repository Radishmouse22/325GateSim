using UnityEngine;

[ExecuteAlways]
public class PanningCamera : MonoBehaviour
{
    public float relativeZoomSensitivity;
    public Vector2 zoomRange;
    public float panSensitivity;
    public GameObject connectorPrefab;
    public Camera cam;

    void Update()
    {
        Zoom();
        if (Input.GetMouseButtonDown(0))
            MouseDown();

        MouseMove();

        if (Input.GetMouseButtonUp(0))
            MouseUp();
    }

    void Zoom()
    {
        float scroll = Input.mouseScrollDelta.y;
        if (scroll == 0) return;

        cam.orthographicSize = Mathf.Clamp(cam.orthographicSize - scroll * relativeZoomSensitivity * cam.orthographicSize, zoomRange.x, zoomRange.y);
    }

    Vector3 MousePosition => cam.ScreenToWorldPoint(Input.mousePosition);
    bool panning = false;

    bool connecting = false;
    Connector connector;

    bool dragging = false;
    Vector3 dragStart;
    GameObject gateToDrag;

    RaycastHit2D[] hits = new RaycastHit2D[5];

    void MouseDown()
    {
        Vector3 rayOrigin = MousePosition;
        rayOrigin.z = cam.transform.position.z;

        for (int i = 0; i < Physics2D.RaycastNonAlloc(rayOrigin, Vector3.forward, hits, Mathf.Abs(cam.transform.position.z*2)); i++)
        {
            RaycastHit2D hit = hits[i];
            
            if (hit.transform.TryGetComponent(out Gate gate))
            {
                dragging = true;
                gateToDrag = gate.gameObject;
                return;
            }
            if (hit.transform.TryGetComponent(out InNode inNode))
            {
                DeleteConnection(inNode);
                return;
            }
            if (hit.transform.TryGetComponent(out OutNode outNode))
            {
                connecting = true;
                connector = Instantiate(connectorPrefab, new Vector3(MousePosition.x, MousePosition.y, 0), Quaternion.identity, null).GetComponent<Connector>();
                connector.start = outNode;
                return;
            }
        }

        // start pan
        panning = true;
        return;
    }

    void DeleteConnection(InNode inNode)
    {
        if (inNode.connector == null)
            return;

        Destroy(inNode.connector.gameObject);
        inNode.connector = null;
    }

    void MouseMove()
    {
        Vector3 levelMousePosition = MousePosition;
        levelMousePosition.z = 0;

        if (dragging)
        {
            gateToDrag.transform.position = levelMousePosition;
        }
        if (connecting)
        {
            connector.connectingEnd = levelMousePosition;
        }
        if (panning)
        {
            cam.transform.position -= cam.orthographicSize * panSensitivity * Input.mousePositionDelta;
            return;
        }
    }

    void MouseUp()
    {
        panning = false;
        dragging = false;
        if (connecting)
        {
            connecting = false;
            Vector3 rayOrigin = MousePosition;
            rayOrigin.z = cam.transform.position.z;

            InNode inNode = null;

            for (int i = 0; i < Physics2D.RaycastNonAlloc(rayOrigin, Vector3.forward, hits, Mathf.Abs(cam.transform.position.z*2)); i++)
            {
                if (hits[i].transform.TryGetComponent(out inNode))
                    break;
            }

            if (inNode == null)
            {
                Destroy(connector.gameObject);
            }
            else
            {
                connector.end = inNode;
                if (inNode.connector != null)
                    Destroy(inNode.connector.gameObject);
                inNode.connector = connector;
                connector.connectingEnd = Vector3.zero;
            }
        }
    }
}