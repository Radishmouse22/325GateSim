using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class Connector : MonoBehaviour
{
    bool _status;
    public Vector3 connectingEnd;
    public OutNode start;
    public InNode end;

    public LineRenderer lineRenderer;
    static Color highColor = Color.blue, lowColor = Color.gray;
    GradientAlphaKey[] alphaKeys;

    void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        Gradient gradient = new Gradient();

        // Set the same color at the start (0f) and end (1f)
        GradientColorKey[] colorKeys = new GradientColorKey[2];
        colorKeys[0] = new GradientColorKey(lowColor, 0f);
        colorKeys[1] = new GradientColorKey(lowColor, 1f);

        // Set the alpha (transparency) at the start and end
        alphaKeys = new GradientAlphaKey[2];
        alphaKeys[0] = new GradientAlphaKey(1f, 0f);
        alphaKeys[1] = new GradientAlphaKey(1f, 1f);

        gradient.SetKeys(colorKeys, alphaKeys);
        lineRenderer.colorGradient = gradient;
    }

    void Update()
    {
        Vector3 startPosition = start.transform.position;
        Vector3 endPosition = (end == null) ? connectingEnd : end.transform.position;

        Vector3[] positions = SCurves.CreateSCurve(startPosition, endPosition).ToArray();
        lineRenderer.positionCount = positions.Length;
        lineRenderer.SetPositions(positions);

        Status = start.Status;
    }

    public bool Status
    {
        get => _status;
        set
        {
            _status = value;

            Gradient gradient = new();
            GradientColorKey[] colorKeys = new GradientColorKey[2];
            Color c = _status ? highColor : lowColor;
            colorKeys[0] = new GradientColorKey(c, 0f);
            colorKeys[1] = new GradientColorKey(c, 1f);
            gradient.SetKeys(colorKeys, alphaKeys);
            lineRenderer.colorGradient = gradient;

            if (end != null)
                end.Status = value;
        }
    }
}
