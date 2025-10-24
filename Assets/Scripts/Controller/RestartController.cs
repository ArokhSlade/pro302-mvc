using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class RestartController : MonoBehaviour
{
    [Inject]
    IResettable model;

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
