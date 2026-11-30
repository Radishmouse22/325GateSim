using UnityEngine;

public class OrGate : Gate
{
    protected override bool DetermineOutput()
    {
        return a.Status || b.Status;
    }
}
