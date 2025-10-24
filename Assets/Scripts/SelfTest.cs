using UnityEngine;

public class SelfTest : MonoBehaviour
{
    void Start()
    {
        //var model = FindFirstObjectByType<GameModelProxy>().model;
        var model = new GameModel();

        model.Reset();
        //should not work, wrong player
        model.Place(Symbol.O, 1, 1);
        Debug.Assert(model.Data.currentPlayer == Symbol.X, "Start Player Check failed!");

        model.Reset();
        model.Place(Symbol.X, 1, 1);
        Debug.Assert(model.Data.currentPlayer == Symbol.O, "Place Token Check failed!");

        model.Reset();
        model.Place(Symbol.X, 0, 0);
        model.Place(Symbol.O, 1, 0);
        model.Place(Symbol.X, 0, 1);
        model.Place(Symbol.O, 1, 1);
        model.Place(Symbol.X, 0, 2);
        model.Place(Symbol.O, 2, 1);
        Debug.Assert(model.Data.isGameOver == true, "Game should be over!");
        Debug.Assert(model.Data.winner == Symbol.X, "Winner Check failed!");

        model.Reset();
    }
}
