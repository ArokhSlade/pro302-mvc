using UnityEngine;

public class DebugController : MonoBehaviour
{
    GameModel model;

    void Start()
    {
        model = FindFirstObjectByType<GameModelProxy>().model;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            model.Place(Symbol.X, 1, 0);
        }
    }
}
