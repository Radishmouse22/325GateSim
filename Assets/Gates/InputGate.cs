using UnityEngine;

public class InputGate : Gate
{
    public static bool A, B, C, D, E;
    public string inputVariable;

    protected override bool DetermineOutput()
    {
        return inputVariable.ToLower() switch
        {
            "b" => B,
            "c" => C,
            "d" => D,
            "e" => E,
            _ => A,
        };
    }
}
