using System.Collections;
using UnityEngine;

public class DebugController : MonoBehaviour
{
    GameModel model;

    IEnumerator NextMove()
    {
        yield return null;
        model.Place(Symbol.X, 1, 0);
        yield return null;
        model.Place(Symbol.O, 0, 1);
        yield return null;
        model.Place(Symbol.X, 1, 0);
        yield return null;
        model.Place(Symbol.O, 1, 1);
        yield return null;
        model.Place(Symbol.X, 2, 0);
        yield return null;
        model.Place(Symbol.O, 2, 1);
    }

    IEnumerator currentMove;

    void Start()
    {
        model = FindFirstObjectByType<GameModelProxy>().model;
        currentMove = NextMove();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            currentMove.MoveNext();
        }
    }
}
