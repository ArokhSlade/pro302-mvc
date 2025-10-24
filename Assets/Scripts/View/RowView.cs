using UnityEngine;

public class RowView : MonoBehaviour
{
    public int RowIndex
    {
        set
        {
            int index = 0;
            foreach (var field in GetComponentsInChildren<FieldView>())
            {
                field.SetGridPosition(value, index);
                index++;
            }
        }
    }

    public void SetData(BoardData data)
    {
        foreach(var field in GetComponentsInChildren<FieldView>())
        {
            field.SetData(data);
        }
    }
}
