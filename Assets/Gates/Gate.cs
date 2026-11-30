using UnityEngine;

public abstract class Gate : MonoBehaviour
{
    public InNode a, b;
    public OutNode output;

    void Update()
    {
        if (output != null)
            output.Status = DetermineOutput();
    }

    protected abstract bool DetermineOutput();
}
