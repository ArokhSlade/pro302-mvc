using UnityEngine;

public class Field : MonoBehaviour
{
    public void SetGridPosition(int x, int y)
    {
        SendMessage("SetGridPositionInternal", (x, y), SendMessageOptions.RequireReceiver);
    }
}
