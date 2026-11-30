using UnityEngine;

public class GateSpawner : MonoBehaviour
{
    public GameObject gatePrefab;
    public Camera cam;

    public void OnClick()
    {
        Vector3 newGatePosition = cam.transform.position;
        newGatePosition.z = 0;

        Instantiate(gatePrefab, newGatePosition, Quaternion.identity, null);
    }
}
