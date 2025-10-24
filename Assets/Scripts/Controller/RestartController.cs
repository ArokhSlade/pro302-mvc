using UnityEngine;
using UnityEngine.UI;

public class RestartController : MonoBehaviour
{
    GameModel model;

    void Awake()
    {
        model = FindFirstObjectByType<GameModelProxy>().model;
        GetComponent<Button>().onClick.AddListener(OnClick);
    }

    void OnClick()
    {
        model.Reset();
    }
}
