using UnityEngine;

[ExecuteAlways]
public class BackgroundGridDriver: MonoBehaviour
{
    public Camera cam;
    public Transform backgroundQuad;
    public Material gridMaterial;

    void LateUpdate()
    {
        UpdateBackgroundGrid();
    }

    void UpdateBackgroundGrid()
    {
        if (!cam || !gridMaterial) return;

        float pixelsPerUnit = Screen.height / (2f * cam.orthographicSize);
        gridMaterial.SetFloat("_PixelsPerUnit", pixelsPerUnit);

        // keep the quad covering the camera view
        float height = cam.orthographicSize * 2f;
        float width = height * cam.aspect;
        backgroundQuad.position = new Vector3(cam.transform.position.x, cam.transform.position.y, backgroundQuad.position.z);
        backgroundQuad.localScale = new Vector3(width, height, 1);
    }
}