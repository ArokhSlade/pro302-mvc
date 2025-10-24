using UnityEngine;
using UnityEngine.UI;

public class RestartController : MonoBehaviour
{
    GameModel model;

    void Awake()
    {
        GetComponent<Button>().onClick.AddListener(OnClick);
    }

    void Start()
    {
        model = FindFirstObjectByType<GameModelProxy>().model;
    }

    void OnClick()
    {
        model.Reset();
    }
}
