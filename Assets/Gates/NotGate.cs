using UnityEngine;

public class NotGate : Gate
{
    protected override bool DetermineOutput()
    {
        return !a.Status;
    }
}
