using UnityEngine;

public class OutNode : MonoBehaviour
{
    public bool _status;
    public Connector connector = null;

    public bool Status
    {
        get => _status;
        set
        {
            _status = value;
            if (connector != null)
                connector.Status = value;
        }
    }
}
