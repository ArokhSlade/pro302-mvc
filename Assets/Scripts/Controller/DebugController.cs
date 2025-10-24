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
            model.Place(Symbol.O, 0, 1);
            model.Place(Symbol.X, 1, 0);
            model.Place(Symbol.O, 1, 1);
            model.Place(Symbol.X, 2, 0);
            model.Place(Symbol.O, 2, 1);
        }
    }
}
