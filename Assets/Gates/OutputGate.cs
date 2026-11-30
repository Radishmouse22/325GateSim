using UnityEngine;

public class OutputGate : Gate
{
    public static Color highColor = Color.blue, lowColor = Color.white;
    public SpriteRenderer spriteRenderer;

    protected override bool DetermineOutput()
    {
        spriteRenderer.color = (a.Status) ?  highColor : lowColor;
        return false;
    }
}