using UnityEngine;

public class BoardView : MonoBehaviour
{
    void Start()
    {
        int index = 0;
        foreach(var row in GetComponentsInChildren<RowView>())
        {
            row.RowIndex = index;
            index++;
        }
    }
}
