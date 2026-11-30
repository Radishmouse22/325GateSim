using UnityEngine;

public class AndGate : Gate
{
    protected override bool DetermineOutput()
    {
        return a.Status && b.Status;
    }
}
