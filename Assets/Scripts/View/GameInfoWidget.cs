using TMPro;
using UnityEngine;

public class GameInfoWidget : MonoBehaviour
{
    TextMeshProUGUI label;

    private void Awake()
    {
        label = GetComponentInChildren<TextMeshProUGUI>();
    }

    public void ShowCurrentPlayer(Symbol s)
    {
        label.text = $"Your turn, player {s}";
    }

    public void ShowGameOver(Symbol? winner)
    {
        if (winner.HasValue)
        {
            label.text = $"{winner} has won!";
        }
        else
        {
            label.text = "It's a draw!";
        }
    }
}
