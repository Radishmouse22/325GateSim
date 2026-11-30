using UnityEngine;
using TMPro;

public class InputToggle : MonoBehaviour
{
    public static bool A, B, C, D, E;
    public string inputVariable;
    public TMP_Text text;

    void Awake()
    {
        OnClick();
        OnClick();
    }

    public void OnClick()
    {
        switch (inputVariable.ToLower())
        {
            case "b":
                InputGate.B = !InputGate.B;
                text.text = InputGate.B ? "on" : "off";
                break;
            case "c":
                InputGate.C = !InputGate.C;
                text.text = InputGate.C ? "on" : "off";
                break;
            case "d":
                InputGate.D = !InputGate.D;
                text.text = InputGate.D ? "on" : "off";
                break;
            case "e":
                InputGate.E = !InputGate.E;
                text.text = InputGate.E ? "on" : "off";
                break;
            default:
                InputGate.A = !InputGate.A;
                text.text = InputGate.A ? "on" : "off";
                break;
        }
    }
}
