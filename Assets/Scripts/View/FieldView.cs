using TMPro;
using UnityEngine;

public class FieldView : MonoBehaviour
{
    internal int RowIndex;
    internal int ColIndex;

    TextMeshProUGUI label;

    private void Awake()
    {
        label = GetComponentInChildren<TextMeshProUGUI>();
    }

    public void ClearSymbol()
    {
        label.text = "";
    }

    public void SetSymbol(Symbol s)
    {
        switch(s)
        {
            case Symbol.X:
                label.text = "X";
                break;
            case Symbol.O:
                label.text = "O";
                break;
            default:
                break;
        }
    }

    public void SetData(BoardData data)
    {
        if (data.fields.TryGetValue((RowIndex, ColIndex), out Symbol symbol))
        {
            SetSymbol(symbol);
        }
        else
        {
            ClearSymbol();
        }
    }

    public void SetGridPositionInternal((int rowIdx, int colIdx) pos)
    {
        RowIndex = pos.rowIdx;
        ColIndex = pos.colIdx;
    }
}
